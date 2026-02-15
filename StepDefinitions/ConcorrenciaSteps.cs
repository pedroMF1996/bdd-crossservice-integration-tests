using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Common;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class ConcorrenciaSteps
{
    private readonly ScenarioContext _ctx;

    public ConcorrenciaSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu criar duas OS pedindo (.*) unidades cada e aprovar ambas simultaneamente")]
    public async Task QuandoEuCriarDuasOSPedindoUnidadesCadaEAprovarAmbasSimultaneamente(int quantidade)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque = _ctx.GetEstoque();

        var os1 = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id)
            .ComInsumo(estoque.Id, estoque.Insumo, quantidade, estoque.Preco).Build());

        var os2 = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id)
            .ComInsumo(estoque.Id, estoque.Insumo, quantidade, estoque.Preco).Build());

        _ctx.SetOrdemServico(os1);
        _ctx.SetOrdemServico2(os2);

        var aprovacao1 = _ctx.OrdensApi().AprovarOrcamentoAsync(os1.Id, true);
        var aprovacao2 = _ctx.OrdensApi().AprovarOrcamentoAsync(os2.Id, true);
        await Task.WhenAll(aprovacao1, aprovacao2);
    }

    [Then(@"ambas as sagas devem terminar")]
    public async Task EntaoAmbasAsSagasDevemTerminar()
    {
        var os1 = _ctx.GetOrdemServico();
        var os2 = _ctx.GetOrdemServico2();

        var ambosTerminaram = await AsyncHelper.WaitForConditionAsync(
            async () =>
            {
                var o1 = await _ctx.OrdensApi().ObterPorIdAsync(os1.Id);
                var o2 = await _ctx.OrdensApi().ObterPorIdAsync(os2.Id);
                var s1Final = o1?.SagaStatus is SagaStatus.Completa or SagaStatus.Falhou or SagaStatus.Compensada;
                var s2Final = o2?.SagaStatus is SagaStatus.Completa or SagaStatus.Falhou or SagaStatus.Compensada;
                return s1Final && s2Final;
            },
            timeout: TimeSpan.FromSeconds(30));

        ambosTerminaram.Should().BeTrue("Ambas as sagas devem terminar em até 30s");
    }

    [Then(@"pelo menos uma OS deve completar a saga")]
    public async Task EntaoPeloMenosUmaOSDeveCompletarASaga()
    {
        var os1 = _ctx.GetOrdemServico();
        var os2 = _ctx.GetOrdemServico2();

        var os1Final = await _ctx.OrdensApi().ObterPorIdAsync(os1.Id);
        var os2Final = await _ctx.OrdensApi().ObterPorIdAsync(os2.Id);

        var statusList = new[] { os1Final!.SagaStatus, os2Final!.SagaStatus };
        statusList.Should().Contain(SagaStatus.Completa, "Pelo menos uma OS deve completar a saga");

        Console.WriteLine($"  OS1 SagaStatus={os1Final.SagaStatus}");
        Console.WriteLine($"  OS2 SagaStatus={os2Final.SagaStatus}");
    }

    [When(@"eu criar (.*) OS em paralelo sem insumos")]
    public async Task QuandoEuCriarOSEmParaleloSemInsumos(int quantidade)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var tarefas = Enumerable.Range(0, quantidade).Select(_ =>
            _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
                .ParaCliente(cliente.Id)
                .ParaVeiculo(veiculo.Id)
                .ComServico(servico.Id)
                .ComDescricao($"OS Paralela {Guid.NewGuid():N}"[..15])
                .SemInsumos()
                .Build())).ToList();

        var resultados = await Task.WhenAll(tarefas);
        _ctx.Set(resultados.ToList(), "OSParalelas");
    }

    [Then(@"as (.*) OS devem ter IDs únicos")]
    public void EntaoAsOSDevemTerIDsUnicos(int quantidade)
    {
        var resultados = _ctx.Get<List<OrdemServicoDto>>("OSParalelas");
        resultados.Should().HaveCount(quantidade);
        var ids = resultados.Select(r => r.Id).ToList();
        ids.Should().OnlyHaveUniqueItems("Cada OS deve ter ID único mesmo criadas em paralelo");
    }

    [Then(@"todas devem pertencer ao mesmo cliente")]
    public void EntaoTodasDevemPertencerAoMesmoCliente()
    {
        var cliente = _ctx.GetCliente();
        var resultados = _ctx.Get<List<OrdemServicoDto>>("OSParalelas");
        foreach (var os in resultados)
        {
            os.ClienteId.Should().Be(cliente.Id);
            os.Orcamento.Should().NotBeNull("Cada OS deve ter seu próprio orçamento");
        }
    }

    [When(@"eu aprovar o orçamento novamente")]
    public async Task QuandoEuAprovarOOrcamentoNovamente()
    {
        var os = _ctx.GetOrdemServico();
        try
        {
            await _ctx.OrdensApi().AprovarOrcamentoAsync(os.Id, true);
        }
        catch (HttpRequestException)
        {
            // Esperado: sistema pode rejeitar segunda aprovação
        }
    }

    [Then(@"o estoque não deve ter reserva duplicada")]
    public async Task EntaoOEstoqueNaoDeveTerReservaDuplicada()
    {
        var estoque = _ctx.GetEstoque();
        var estoqueAntes = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        // A quantidade reservada deve permanecer a mesma (2, conforme o cenário)
        estoqueAntes!.QuantidadeReservada.Should().Be(2,
            "Segunda aprovação NÃO deve reservar estoque novamente");
    }

    [When(@"eu criar OS1 com (.*) unidades e OS2 com (.*) unidades do mesmo estoque")]
    public async Task QuandoEuCriarOS1ComUnidadesEOS2ComUnidadesDoMesmoEstoque(int qtd1, int qtd2)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque = _ctx.GetEstoque();

        var os1 = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id)
            .ComInsumo(estoque.Id, estoque.Insumo, qtd1, estoque.Preco).Build());

        var os2 = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id)
            .ComInsumo(estoque.Id, estoque.Insumo, qtd2, estoque.Preco).Build());

        _ctx.SetOrdemServico(os1);
        _ctx.SetOrdemServico2(os2);
    }

    [When(@"eu aprovar e aguardar saga de cada OS sequencialmente")]
    public async Task QuandoEuAprovarEAguardarSagaDeCadaOSSequencialmente()
    {
        var os1 = _ctx.GetOrdemServico();
        var os2 = _ctx.GetOrdemServico2();

        await _ctx.OrdensApi().AprovarOrcamentoAsync(os1.Id, true);
        var saga1Ok = await AsyncHelper.WaitForConditionAsync(
            async () => (await _ctx.OrdensApi().ObterPorIdAsync(os1.Id))?.SagaStatus == SagaStatus.Completa,
            timeout: TimeSpan.FromSeconds(30));
        saga1Ok.Should().BeTrue("Saga 1 deve completar");

        await _ctx.OrdensApi().AprovarOrcamentoAsync(os2.Id, true);
        var saga2Ok = await AsyncHelper.WaitForConditionAsync(
            async () => (await _ctx.OrdensApi().ObterPorIdAsync(os2.Id))?.SagaStatus == SagaStatus.Completa,
            timeout: TimeSpan.FromSeconds(30));
        saga2Ok.Should().BeTrue("Saga 2 deve completar");
    }

    [Then(@"o estoque deve ter (.*) unidades reservadas no total")]
    public async Task EntaoOEstoqueDeveTerUnidadesReservadasNoTotal(int totalEsperado)
    {
        var estoque = _ctx.GetEstoque();
        var estoqueFinal = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        estoqueFinal!.QuantidadeReservada.Should().Be(totalEsperado,
            $"Reserva total deve ser {totalEsperado}");
    }
}
