using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class PagamentoSteps
{
    private readonly ScenarioContext _ctx;

    public PagamentoSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu iniciar o pagamento PIX com email ""([^""]*)""$")]
    public async Task QuandoEuIniciarOPagamentoPIXComEmail(string email)
    {
        var os = _ctx.GetOrdemServico();
        var pagamento = await _ctx.OrdensApi().IniciarPagamentoPIXAsync(os.Id, email);
        if (pagamento != null)
            _ctx.SetPagamento(pagamento);
    }

    [When(@"eu iniciar o pagamento com email ""([^""]*)""$")]
    public async Task QuandoEuIniciarOPagamentoComEmail(string email)
    {
        var os = _ctx.GetOrdemServico();
        var pagamento = await _ctx.OrdensApi().IniciarPagamentoAsync(os.Id, emailPagador: email);
        if (pagamento != null)
            _ctx.SetPagamento(pagamento);
    }

    [When(@"eu iniciar o pagamento PIX com email ""([^""]*)"" e método ""([^""]*)""")]
    public async Task QuandoEuIniciarOPagamentoPIXComEmailEMetodo(string email, string metodo)
    {
        var os = _ctx.GetOrdemServico();
        await _ctx.OrdensApi().IniciarPagamentoAsync(os.Id, metodoPagamento: metodo, emailPagador: email);
    }

    [When(@"eu tentar iniciar o pagamento sem aprovar o orçamento")]
    public async Task QuandoEuTentarIniciarOPagamentoSemAprovarOOrcamento()
    {
        var os = _ctx.GetOrdemServico();
        var pagamento = await _ctx.OrdensApi().IniciarPagamentoAsync(os.Id,
            emailPagador: "comprador_teste@mecanicaos.com");
        _ctx.Set(pagamento is null, "PagamentoRejeitado");
        if (pagamento != null)
            _ctx.SetPagamento(pagamento);
    }

    [When(@"eu simular webhook de pagamento com status ""(.*)""")]
    public async Task QuandoEuSimularWebhookDePagamentoComStatus(string status)
    {
        var os = _ctx.GetOrdemServico();
        var osAtualizada = await _ctx.OrdensApi().SimularWebhookPagamentoAsync(os.Id, status: status);
        if (osAtualizada != null)
            _ctx.SetOSFinal(osAtualizada);
    }

    [When(@"eu iniciar um segundo pagamento PIX")]
    public async Task QuandoEuIniciarUmSegundoPagamentoPIX()
    {
        var os = _ctx.GetOrdemServico();
        var pag2 = await _ctx.OrdensApi().IniciarPagamentoAsync(os.Id,
            emailPagador: "comprador_teste@mecanicaos.com");
        _ctx.Set(pag2, "Pagamento2");
    }

    [Then(@"o pagamento deve ser criado com método PIX")]
    public void EntaoOPagamentoDeveSerCriadoComMetodoPIX()
    {
        var pagamento = _ctx.GetPagamento();
        pagamento.Should().NotBeNull();
        pagamento.MetodoPagamento.Should().Be(MetodoPagamento.Pix);
    }

    [Then(@"a OS deve ter pagamento registrado")]
    public async Task EntaoAOSDeveTerPagamentoRegistrado()
    {
        var os = _ctx.GetOrdemServico();
        var osFinal = await _ctx.OrdensApi().ObterPorIdAsync(os.Id);
        osFinal.Should().NotBeNull();
        osFinal!.Pagamento.Should().NotBeNull();
    }

    [Then(@"o pagamento deve estar com status ""(.*)""")]
    public void EntaoOPagamentoDeveEstarComStatus(string status)
    {
        var osFinal = _ctx.GetOSFinal();
        osFinal.Pagamento.Should().NotBeNull();
        var statusEsperado = Enum.Parse<StatusPagamento>(status);
        osFinal.Pagamento!.Status.Should().Be(statusEsperado);
    }

    [Then(@"a OS final deve estar com status ""(.*)""")]
    public void EntaoAOSFinalDeveEstarComStatus(string status)
    {
        var osFinal = _ctx.GetOSFinal();
        osFinal.Should().NotBeNull();
        var statusEsperado = Enum.Parse<StatusOrdemServico>(status);
        osFinal.Status.Should().Be(statusEsperado);
    }

    [Then(@"o status da OS deve ser um dos: (.*)")]
    public async Task EntaoOStatusDaOSDeveSerUmDos(string statusList)
    {
        var os = _ctx.GetOrdemServico();
        var osFinal = await _ctx.OrdensApi().ObterPorIdAsync(os.Id);
        osFinal.Should().NotBeNull();
        var statusValues = statusList.Split(',').Select(s => Enum.Parse<StatusOrdemServico>(s.Trim())).ToArray();
        osFinal!.Status.Should().BeOneOf(statusValues);
    }
}
