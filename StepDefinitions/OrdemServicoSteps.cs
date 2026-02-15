using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Common;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class OrdemServicoSteps
{
    private readonly ScenarioContext _ctx;

    public OrdemServicoSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu criar uma ordem de serviço com (.*) unidades de ""(.*)"" a R\$ (.*)")]
    public async Task QuandoEuCriarUmaOrdemDeServicoComInsumos(int quantidade, string insumo, decimal preco)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque = _ctx.GetEstoque();

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .ComInsumo(estoque.Id, insumo, quantidade, preco)
            .Build());

        _ctx.SetOrdemServico(os);
    }

    [When(@"eu criar uma ordem de serviço com 2 insumos")]
    public async Task QuandoEuCriarUmaOrdemDeServicoCom2Insumos()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque1 = _ctx.GetEstoque();
        var estoque2 = _ctx.GetEstoque("Estoque2");

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .ComDescricao("Troca de óleo completa")
            .ComInsumo(estoque1.Id, estoque1.Insumo, 4, estoque1.Preco)
            .ComInsumo(estoque2.Id, estoque2.Insumo, 1, estoque2.Preco)
            .Build());

        _ctx.SetOrdemServico(os);
    }

    [When(@"eu criar uma ordem de serviço com 3 insumos")]
    public async Task QuandoEuCriarUmaOrdemDeServicoCom3Insumos()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque1 = _ctx.GetEstoque();
        var estoque2 = _ctx.GetEstoque("Estoque2");
        var estoque3 = _ctx.GetEstoque("Estoque3");

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .ComInsumo(estoque1.Id, estoque1.Insumo, 5, estoque1.Preco)
            .ComInsumo(estoque2.Id, estoque2.Insumo, 1, estoque2.Preco)
            .ComInsumo(estoque3.Id, estoque3.Insumo, 1, estoque3.Preco)
            .Build());

        _ctx.SetOrdemServico(os);
    }

    [When(@"eu criar uma ordem de serviço sem insumos")]
    public async Task QuandoEuCriarUmaOrdemDeServicoSemInsumos()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .SemInsumos()
            .Build());

        _ctx.SetOrdemServico(os);
    }

    [When(@"eu criar uma ordem de serviço sem insumos com descrição ""(.*)""")]
    public async Task QuandoEuCriarUmaOrdemDeServicoSemInsumosComDescricao(string descricao)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .ComDescricao(descricao)
            .SemInsumos()
            .Build());

        _ctx.SetOrdemServico(os);
    }

    [When(@"eu criar uma ordem de serviço com insumo de estoque inexistente")]
    public async Task QuandoEuCriarUmaOrdemDeServicoComInsumoDeEstoqueInexistente()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoqueIdFalso = Guid.NewGuid();

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .ComInsumo(estoqueIdFalso, "Insumo Fantasma", 1, 10m)
            .Build());

        _ctx.SetOrdemServico(os);
    }

    [When(@"eu criar uma ordem de serviço com insumo de quantidade (.*)")]
    public async Task QuandoEuCriarUmaOrdemDeServicoComInsumoDeQuantidade(int quantidade)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque = _ctx.GetEstoque();

        var resultado = await _ctx.OrdensApi().TentarCriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .ComInsumo(estoque.Id, estoque.Insumo, quantidade, estoque.Preco)
            .Build());

        if (resultado != null)
            _ctx.SetOrdemServico(resultado);
        _ctx.Set(resultado is null, "OSRejeitada");
    }

    [When(@"eu aprovar o orçamento")]
    public async Task QuandoEuAprovarOOrcamento()
    {
        var os = _ctx.GetOrdemServico();
        await _ctx.OrdensApi().AprovarOrcamentoAsync(os.Id, true);
    }

    [When(@"eu recusar o orçamento")]
    public async Task QuandoEuRecusarOOrcamento()
    {
        var os = _ctx.GetOrdemServico();
        await _ctx.OrdensApi().AprovarOrcamentoAsync(os.Id, false);
    }

    [When(@"eu aprovar o orçamento de uma OS inexistente")]
    public async Task QuandoEuAprovarOOrcamentoDeUmaOSInexistente()
    {
        try
        {
            await _ctx.OrdensApi().AprovarOrcamentoAsync(Guid.NewGuid(), true);
        }
        catch (Exception ex)
        {
            _ctx.SetException(ex);
        }
    }

    [When(@"eu consultar a OS por ID")]
    public async Task QuandoEuConsultarAOSPorId()
    {
        var os = _ctx.GetOrdemServico();
        var osFinal = await _ctx.OrdensApi().ObterPorIdAsync(os.Id);
        if (osFinal != null)
            _ctx.SetOSFinal(osFinal);
    }

    [When(@"eu consultar uma OS com ID inexistente")]
    public async Task QuandoEuConsultarUmaOSComIdInexistente()
    {
        try
        {
            var resultado = await _ctx.OrdensApi().ObterPorIdAsync(Guid.NewGuid());
            _ctx.Set(resultado is null, "OSInexistenteNull");
        }
        catch (Exception ex)
        {
            _ctx.SetException(ex);
        }
    }

    [When(@"eu aguardar a saga completar")]
    public async Task QuandoEuAguardarASagaCompletar()
    {
        var os = _ctx.GetOrdemServico();
        var sagaCompleta = await AsyncHelper.WaitForConditionAsync(
            async () => (await _ctx.OrdensApi().ObterPorIdAsync(os.Id))?.SagaStatus == SagaStatus.Completa,
            timeout: TimeSpan.FromSeconds(30));
        _ctx.Set(sagaCompleta, "SagaCompletou");
    }

    [When(@"eu aguardar a saga terminar")]
    public async Task QuandoEuAguardarASagaTerminar()
    {
        var os = _ctx.GetOrdemServico();
        var sagaTerminou = await AsyncHelper.WaitForConditionAsync(
            async () =>
            {
                var o = await _ctx.OrdensApi().ObterPorIdAsync(os.Id);
                return o?.SagaStatus is SagaStatus.Completa or SagaStatus.Falhou or SagaStatus.Compensada;
            },
            timeout: TimeSpan.FromSeconds(30));
        _ctx.Set(sagaTerminou, "SagaTerminou");
    }

    [Then(@"a ordem de serviço deve ser criada com sucesso")]
    public void EntaoAOrdemDeServicoDeveSerCriadaComSucesso()
    {
        var os = _ctx.GetOrdemServico();
        os.Should().NotBeNull();
        os.Id.Should().NotBeEmpty();
    }

    [Then(@"a OS deve ter (.*) insumos")]
    public void EntaoAOSDeveTerInsumos(int quantidade)
    {
        var os = _ctx.GetOrdemServico();
        os.Insumos.Should().HaveCount(quantidade);
    }

    [Then(@"a OS não deve ter insumos")]
    public void EntaoAOSNaoDeveTerInsumos()
    {
        var os = _ctx.GetOrdemServico();
        os.Insumos.Should().BeEmpty();
    }

    [Then(@"o status da saga deve ser um dos: (.*)")]
    public void EntaoOStatusDaSagaDeveSerUmDos(string statusList)
    {
        var os = _ctx.GetOrdemServico();
        var statusValues = statusList.Split(',').Select(s => Enum.Parse<SagaStatus>(s.Trim())).ToArray();
        os.SagaStatus.Should().BeOneOf(statusValues);
    }

    [Then(@"a OS final deve ter clienteId, veiculoId e servicoId corretos")]
    public async Task EntaoAOSFinalDeveTerReferenciasCorretas()
    {
        var os = _ctx.GetOrdemServico();
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var osFinal = await _ctx.OrdensApi().ObterPorIdAsync(os.Id);
        osFinal.Should().NotBeNull();
        osFinal!.ClienteId.Should().Be(cliente.Id);
        osFinal.VeiculoId.Should().Be(veiculo.Id);
        osFinal.ServicoId.Should().Be(servico.Id);
    }

    [Then(@"o orçamento deve ser gerado automaticamente")]
    public void EntaoOOrcamentoDeveSerGeradoAutomaticamente()
    {
        var os = _ctx.GetOrdemServico();
        os.Orcamento.Should().NotBeNull("Orçamento deve ser gerado automaticamente na criação");
    }

    [Then(@"o valor total do orçamento deve ser R\$ (.*)")]
    public void EntaoOValorTotalDoOrcamentoDeveSer(decimal valorEsperado)
    {
        var os = _ctx.GetOrdemServico();
        os.Orcamento!.ValorTotal.Should().Be(valorEsperado);
    }

    [Then(@"o status da OS deve ser ""(.*)""")]
    public async Task EntaoOStatusDaOSDeveSer(string status)
    {
        var os = _ctx.GetOrdemServico();
        var osFinal = await _ctx.OrdensApi().ObterPorIdAsync(os.Id);
        osFinal.Should().NotBeNull();
        var statusEsperado = Enum.Parse<StatusOrdemServico>(status);
        osFinal!.Status.Should().Be(statusEsperado);
    }

    [Then(@"a saga deve completar com sucesso")]
    public void EntaoASagaDeveCompletarComSucesso()
    {
        _ctx.Get<bool>("SagaCompletou").Should().BeTrue("Saga deveria completar com sucesso");
    }

    [Then(@"a saga deve terminar")]
    public void EntaoASagaDeveTerminar()
    {
        _ctx.Get<bool>("SagaTerminou").Should().BeTrue("Saga deveria terminar");
    }

    [Then(@"a saga deve falhar")]
    public async Task EntaoASagaDeveFalhar()
    {
        var os = _ctx.GetOrdemServico();
        var sagaFalhou = await AsyncHelper.WaitForConditionAsync(
            async () =>
            {
                var o = await _ctx.OrdensApi().ObterPorIdAsync(os.Id);
                return o?.SagaStatus == SagaStatus.Falhou || o?.SagaStatus == SagaStatus.Compensada;
            },
            timeout: TimeSpan.FromSeconds(30));
        sagaFalhou.Should().BeTrue("Saga deveria falhar");
    }

    [Then(@"deve lançar uma exceção")]
    public void EntaoDeveLancarUmaExcecao()
    {
        _ctx.GetException().Should().NotBeNull();
    }

    [Then(@"a inspeção E2E deve ser exibida")]
    public async Task EntaoAInspecaoE2EDeveSerExibida()
    {
        if (_ctx.TryGetValue<OrdemServicoDto>("OrdemServico", out var os))
        {
            var osFinal = await _ctx.OrdensApi().ObterPorIdAsync(os.Id);
            if (osFinal != null)
                Console.WriteLine($"  OS={os.Id} Status={osFinal.Status} SagaStatus={osFinal.SagaStatus}");
            else
                Console.WriteLine($"  OS={os.Id} não encontrada (possivelmente rejeitada)");
        }
        else
        {
            Console.WriteLine("  Cenário não criou OS — inspeção E2E sem OS é válida.");
        }
    }
}
