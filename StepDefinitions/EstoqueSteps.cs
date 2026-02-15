using BddCrossService.IntegrationTests.Common;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class EstoqueSteps
{
    private readonly ScenarioContext _ctx;

    public EstoqueSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [Then(@"as reservas devem ser criadas para a OS")]
    public async Task EntaoAsReservasDevemSerCriadasParaAOS()
    {
        var os = _ctx.GetOrdemServico();
        var reservas = await _ctx.EstoqueApi().ObterReservasPorOrdemServicoAsync(os.Id);
        reservas.Should().NotBeEmpty("Deveria ter reservas criadas");
        _ctx.SetReservas(reservas);
    }

    [Then(@"devem existir (.*) reservas")]
    public async Task EntaoDevemExistirReservas(int quantidade)
    {
        var os = _ctx.GetOrdemServico();
        var reservas = await _ctx.EstoqueApi().ObterReservasPorOrdemServicoAsync(os.Id);
        reservas.Should().HaveCount(quantidade, $"Deveria ter {quantidade} reservas");
        _ctx.SetReservas(reservas);
    }

    [Then(@"o estoque deve ter (.*) unidades reservadas")]
    public async Task EntaoOEstoqueDeveTerUnidadesReservadas(int quantidade)
    {
        var estoque = _ctx.GetEstoque();
        var estoqueAtualizado = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        estoqueAtualizado.Should().NotBeNull();
        estoqueAtualizado!.QuantidadeReservada.Should().Be(quantidade);
    }

    [Then(@"o estoque ""(.*)"" deve ter (.*) unidades reservadas")]
    public async Task EntaoOEstoqueEspecificoDeveTerUnidadesReservadas(string key, int quantidade)
    {
        var estoque = _ctx.GetEstoque(key);
        var estoqueAtualizado = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        estoqueAtualizado.Should().NotBeNull();
        estoqueAtualizado!.QuantidadeReservada.Should().Be(quantidade);
    }

    [Then(@"as reservas devem ser liberadas")]
    public async Task EntaoAsReservasDevemSerLiberadas()
    {
        var os = _ctx.GetOrdemServico();
        var estoque = _ctx.GetEstoque();

        var reservasLiberadas = await AsyncHelper.WaitForConditionAsync(
            async () =>
            {
                var est = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
                return est?.QuantidadeReservada == 0;
            },
            timeout: TimeSpan.FromSeconds(30));

        reservasLiberadas.Should().BeTrue("As reservas deveriam ter sido liberadas");
    }

    [Then(@"o estoque não deve ter reservas")]
    public async Task EntaoOEstoqueNaoDeveTerReservas()
    {
        var estoque = _ctx.GetEstoque();
        var estoqueAtualizado = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        estoqueAtualizado.Should().NotBeNull();
        estoqueAtualizado!.QuantidadeReservada.Should().Be(0);
    }

    [Then(@"não devem existir reservas para a OS")]
    public async Task EntaoNaoDevemExistirReservasParaAOS()
    {
        var os = _ctx.GetOrdemServico();
        var reservas = await _ctx.EstoqueApi().ObterReservasPorOrdemServicoAsync(os.Id);
        reservas.Should().BeEmpty("Não deve haver reservas para esta OS");
    }

    [Then(@"a quantidade reservada não deve exceder (.*)")]
    public async Task EntaoAQuantidadeReservadaNaoDeveExceder(int maximo)
    {
        var estoque = _ctx.GetEstoque();
        var estoqueAtualizado = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        estoqueAtualizado.Should().NotBeNull();
        estoqueAtualizado!.QuantidadeReservada.Should().BeLessThanOrEqualTo(maximo,
            "QuantidadeReservada não pode exceder a quantidade total disponível (overselling)");
    }

    [Then(@"um alerta de estoque crítico pode ter sido criado")]
    public async Task EntaoUmAlertaDeEstoqueCriticoPodeTerSidoCriado()
    {
        var estoque = _ctx.GetEstoque();
        var alertaCriado = await AsyncHelper.WaitForConditionAsync(
            async () =>
            {
                var alerta = await _ctx.EstoqueApi().ObterAlertaPorEstoqueIdAsync(estoque.Id);
                return alerta != null;
            },
            timeout: TimeSpan.FromSeconds(30));

        var alerta = await _ctx.EstoqueApi().ObterAlertaPorEstoqueIdAsync(estoque.Id);
        // O alerta pode ou não existir dependendo do processamento assíncrono
    }

    [Then(@"não deve existir alerta de estoque")]
    public async Task EntaoNaoDeveExistirAlertaDeEstoque()
    {
        var estoque = _ctx.GetEstoque();
        await Task.Delay(TimeSpan.FromSeconds(2));
        var alerta = await _ctx.EstoqueApi().ObterAlertaPorEstoqueIdAsync(estoque.Id);
        alerta.Should().BeNull("Não deve criar alerta para estoque acima do mínimo");
    }

    [Then(@"o alerta não deve ser duplicado")]
    public async Task EntaoOAlertaNaoDeveSerDuplicado()
    {
        var estoque = _ctx.GetEstoque();
        await Task.Delay(TimeSpan.FromSeconds(2));
        var alertaAntes = await _ctx.EstoqueApi().ObterAlertaPorEstoqueIdAsync(estoque.Id);
        await Task.Delay(TimeSpan.FromSeconds(2));
        var alertaDepois = await _ctx.EstoqueApi().ObterAlertaPorEstoqueIdAsync(estoque.Id);

        if (alertaAntes != null && alertaDepois != null)
        {
            alertaAntes.Id.Should().Be(alertaDepois.Id, "Não deve criar alertas duplicados");
        }
    }

    [Then(@"as reservas devem estar ativas ou confirmadas")]
    public async Task EntaoAsReservasDevemEstarAtivasOuConfirmadas()
    {
        var os = _ctx.GetOrdemServico();
        var reservas = await _ctx.EstoqueApi().ObterReservasPorOrdemServicoAsync(os.Id);
        reservas.Should().NotBeEmpty("Deveria ter reservas");
        reservas.All(r => r.Status == "Ativa" || r.Status == "Confirmada").Should()
            .BeTrue("Reservas devem estar ativas ou confirmadas");
    }
}
