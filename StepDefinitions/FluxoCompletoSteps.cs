using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Common;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class FluxoCompletoSteps
{
    private readonly ScenarioContext _ctx;

    public FluxoCompletoSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu criar uma segunda ordem de serviço sem insumos")]
    public async Task QuandoEuCriarUmaSegundaOrdemDeServicoSemInsumos()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var os2 = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .SemInsumos()
            .Build());

        _ctx.SetOrdemServico2(os2);
    }

    [Then(@"as duas ordens devem ter IDs diferentes")]
    public void EntaoAsDuasOrdensDevemTerIDsDiferentes()
    {
        var os1 = _ctx.GetOrdemServico();
        var os2 = _ctx.GetOrdemServico2();
        os2.Should().NotBeNull();
        os2.Id.Should().NotBe(os1.Id, "Cada chamada deve criar uma nova OS");
    }

    [When(@"eu criar uma ordem de serviço com 3 insumos customizados")]
    public async Task QuandoEuCriarUmaOrdemDeServicoCom3InsumosCustomizados()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque1 = _ctx.GetEstoque();
        var estoque2 = _ctx.GetEstoque("Estoque2");
        var estoque3 = _ctx.GetEstoque("Estoque3");

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id)
            .ComInsumo(estoque1.Id, estoque1.Insumo, 2, estoque1.Preco)
            .ComInsumo(estoque2.Id, estoque2.Insumo, 3, estoque2.Preco)
            .ComInsumo(estoque3.Id, estoque3.Insumo, 1, estoque3.Preco)
            .Build());

        _ctx.SetOrdemServico(os);
    }

    [Then(@"o orçamento deve ter valor de serviço R\$ (.*)")]
    public void EntaoOOrcamentoDeveTerValorDeServico(decimal valor)
    {
        var os = _ctx.GetOrdemServico();
        os.Orcamento.Should().NotBeNull();
        os.Orcamento!.ValorServico.Should().Be(valor);
    }

    [Then(@"o orçamento deve ter valor de insumos R\$ (.*)")]
    public void EntaoOOrcamentoDeveTerValorDeInsumos(decimal valor)
    {
        var os = _ctx.GetOrdemServico();
        os.Orcamento!.ValorInsumos.Should().Be(valor);
    }

    [Then(@"o orçamento deve ter valor total R\$ (.*)")]
    public void EntaoOOrcamentoDeveTerValorTotal(decimal valor)
    {
        var os = _ctx.GetOrdemServico();
        os.Orcamento!.ValorTotal.Should().Be(valor);
    }

    [When(@"eu criar uma segunda OS e pagar")]
    public async Task QuandoEuCriarUmaSegundaOSEPagar()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var osPaga = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id)
            .SemInsumos().Build());
        await _ctx.OrdensApi().AprovarOrcamentoAsync(osPaga.Id, true);
        await _ctx.OrdensApi().IniciarPagamentoPIXAsync(osPaga.Id, "comprador_teste@mecanicaos.com");

        _ctx.SetOrdemServico2(osPaga);
    }

    [Then(@"as OS pagas devem ser retornadas no filtro por status")]
    public async Task EntaoAsOSPagasDevemSerRetornadasNoFiltroPorStatus()
    {
        var osCriada = _ctx.GetOrdemServico();
        var osPaga = _ctx.GetOrdemServico2();

        var osPagas = await _ctx.OrdensApi().ObterPorStatusAsync(StatusOrdemServico.Paga);
        osPagas.Should().NotBeEmpty("Deve haver pelo menos 1 OS paga");
        osPagas.Should().Contain(o => o.Id == osPaga.Id);
        osPagas.Should().NotContain(o => o.Id == osCriada.Id);
    }
}
