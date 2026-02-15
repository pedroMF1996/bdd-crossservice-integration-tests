using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BddCrossService.IntegrationTests.Common;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class SecuritySteps
{
    private readonly ScenarioContext _ctx;

    public SecuritySteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu acessar o endpoint de ordens sem token")]
    public async Task QuandoEuAcessarOEndpointDeOrdensSemToken()
    {
        var ordensClient = _ctx.Get<HttpClient>("OrdensHttpClient");
        var clientSemToken = new HttpClient { BaseAddress = ordensClient.BaseAddress };
        var response = await clientSemToken.GetAsync("/api/ordens");
        _ctx.SetHttpResponse(response);
    }

    [When(@"eu acessar o endpoint de ordens com token inválido ""(.*)""")]
    public async Task QuandoEuAcessarOEndpointDeOrdensComTokenInvalido(string token)
    {
        var ordensClient = _ctx.Get<HttpClient>("OrdensHttpClient");
        var client = new HttpClient { BaseAddress = ordensClient.BaseAddress };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.GetAsync("/api/ordens");
        _ctx.SetHttpResponse(response);
    }

    [When(@"eu acessar o endpoint de ordens com token válido")]
    public async Task QuandoEuAcessarOEndpointDeOrdensComTokenValido()
    {
        var ordensClient = _ctx.Get<HttpClient>("OrdensHttpClient");
        var response = await ordensClient.GetAsync("/api/ordens");
        _ctx.SetHttpResponse(response);
    }

    [When(@"eu acessar o endpoint de ordens com token expirado")]
    public async Task QuandoEuAcessarOEndpointDeOrdensComTokenExpirado()
    {
        var ordensClient = _ctx.Get<HttpClient>("OrdensHttpClient");
        var tokenExpirado = JwtTokenGenerator.GerarTokenExpirado();
        var client = new HttpClient { BaseAddress = ordensClient.BaseAddress };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenExpirado);
        var response = await client.GetAsync("/api/ordens");
        _ctx.SetHttpResponse(response);
    }

    [When(@"eu acessar o endpoint de ordens com role ""(.*)""")]
    public async Task QuandoEuAcessarOEndpointDeOrdensComRole(string role)
    {
        var ordensClient = _ctx.Get<HttpClient>("OrdensHttpClient");
        var token = JwtTokenGenerator.GerarToken(
            email: $"{role.ToLower()}@test.com",
            nome: $"Usuário {role}",
            role: role);
        var client = new HttpClient { BaseAddress = ordensClient.BaseAddress };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.GetAsync("/api/ordens");
        _ctx.SetHttpResponse(response);
    }

    [Given(@"um usuário registrado com email ""(.*)"" e senha ""(.*)""")]
    public async Task DadoUmUsuarioRegistradoComEmailESenha(string email, string senha)
    {
        var cadastrosClient = _ctx.Get<HttpClient>("CadastrosHttpClient");
        await cadastrosClient.PostAsJsonAsync("/api/auth/registrar", new
        {
            Nome = "Test JWT User",
            Email = email,
            Senha = senha,
            Tipo = "Admin"
        });
    }

    [When(@"eu fizer login com email ""(.*)"" e senha ""(.*)""")]
    public async Task QuandoEuFizerLoginComEmailESenha(string email, string senha)
    {
        var cadastrosClient = _ctx.Get<HttpClient>("CadastrosHttpClient");
        var response = await cadastrosClient.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Senha = senha
        });
        _ctx.SetHttpResponse(response);
    }

    [When(@"eu criar um cliente via API com role Admin")]
    public async Task QuandoEuCriarUmClienteViaAPIComRoleAdmin()
    {
        var cadastrosClient = _ctx.Get<HttpClient>("CadastrosHttpClient");
        var response = await cadastrosClient.PostAsJsonAsync("/api/clientes", new
        {
            Nome = "Cliente Autorização",
            Documento = "11122233344",
            Email = "auth.test@example.com",
            Telefone = "11999999999"
        });
        _ctx.SetHttpResponse(response);
    }

    [Then(@"o status HTTP deve ser (.*)")]
    public void EntaoOStatusHTTPDeveSer(int statusCode)
    {
        var response = _ctx.Get<HttpResponseMessage>("HttpResponse");
        response.StatusCode.Should().Be((HttpStatusCode)statusCode);
    }

    [Then(@"o status HTTP deve ser (.*) ou (.*)")]
    public void EntaoOStatusHTTPDeveSerOu(int status1, int status2)
    {
        var response = _ctx.Get<HttpResponseMessage>("HttpResponse");
        response.StatusCode.Should().BeOneOf((HttpStatusCode)status1, (HttpStatusCode)status2);
    }

    [Then(@"o status HTTP deve ser (.*), (.*) ou (.*)")]
    public void EntaoOStatusHTTPDeveSerOuOu(int status1, int status2, int status3)
    {
        var response = _ctx.Get<HttpResponseMessage>("HttpResponse");
        response.StatusCode.Should().BeOneOf(
            (HttpStatusCode)status1, (HttpStatusCode)status2, (HttpStatusCode)status3);
    }

    [Then(@"a resposta deve conter um token")]
    public async Task EntaoARespostaDeveConterUmToken()
    {
        var response = _ctx.Get<HttpResponseMessage>("HttpResponse");
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("token");
    }
}
