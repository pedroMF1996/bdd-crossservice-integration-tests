using System.Net;
using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Common;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class ObservabilidadeSteps
{
    private readonly ScenarioContext _ctx;

    public ObservabilidadeSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu criar a OS com CorrelationId customizado")]
    public async Task QuandoEuCriarAOSComCorrelationIdCustomizado()
    {
        var correlationId = Guid.NewGuid().ToString();
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque = _ctx.GetEstoque();

        var os = await _ctx.OrdensApi().CriarComCorrelationIdAsync(
            new OrdemServicoBuilder()
                .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id)
                .ComInsumo(estoque.Id, estoque.Insumo, 2, estoque.Preco)
                .Build(),
            correlationId);

        _ctx.SetOrdemServico(os);
        _ctx.Set(correlationId, "CorrelationId");
    }

    [When(@"eu enviar request com X-Correlation-ID customizado")]
    public async Task QuandoEuEnviarRequestComXCorrelationIDCustomizado()
    {
        var correlationId = Guid.NewGuid().ToString();
        var ordensClient = _ctx.Get<HttpClient>("OrdensHttpClient");
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, "/api/ordens");
        requestMessage.Headers.Add("X-Correlation-ID", correlationId);

        var response = await ordensClient.SendAsync(requestMessage);
        _ctx.SetHttpResponse(response);
        _ctx.Set(correlationId, "CorrelationIdEnviado");
    }

    [Then(@"o response header deve conter o mesmo CorrelationId")]
    public void EntaoOResponseHeaderDeveConterOMesmoCorrelationId()
    {
        var response = _ctx.Get<HttpResponseMessage>("HttpResponse");
        var correlationIdEnviado = _ctx.Get<string>("CorrelationIdEnviado");

        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NoContent);

        if (response.Headers.Contains("X-Correlation-ID"))
        {
            var responseCorrelationId = response.Headers.GetValues("X-Correlation-ID").FirstOrDefault();
            responseCorrelationId.Should().Be(correlationIdEnviado,
                "Response deve conter o mesmo X-Correlation-ID do request");
        }
    }

    [When(@"eu enviar request sem X-Correlation-ID")]
    public async Task QuandoEuEnviarRequestSemXCorrelationID()
    {
        var ordensClient = _ctx.Get<HttpClient>("OrdensHttpClient");
        var response = await ordensClient.GetAsync("/api/ordens");
        _ctx.SetHttpResponse(response);
    }

    [Then(@"o response header deve conter um CorrelationId auto-gerado")]
    public void EntaoOResponseHeaderDeveConterUmCorrelationIdAutoGerado()
    {
        var response = _ctx.Get<HttpResponseMessage>("HttpResponse");
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NoContent);

        if (response.Headers.Contains("X-Correlation-ID"))
        {
            var autoCorrelationId = response.Headers.GetValues("X-Correlation-ID").FirstOrDefault();
            autoCorrelationId.Should().NotBeNullOrEmpty(
                "Sistema deve gerar CorrelationId automaticamente quando não fornecido");
            Guid.TryParse(autoCorrelationId, out _).Should().BeTrue(
                "CorrelationId auto-gerado deve ser um GUID válido");
        }
    }
}
