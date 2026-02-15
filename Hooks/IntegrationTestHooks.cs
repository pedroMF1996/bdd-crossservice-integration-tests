using System.Net.Http.Headers;
using BddCrossService.IntegrationTests.Clients;
using BddCrossService.IntegrationTests.Common;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Reqnroll;

namespace BddCrossService.IntegrationTests.Hooks;

[Binding]
public class IntegrationTestHooks
{
    private static IConfiguration? _configuration;
    private static IBusControl? _bus;

    private static string CadastrosBaseUrl => _configuration?["Services:MsCadastros:BaseUrl"] ?? "http://localhost:5001";
    private static string OrdensBaseUrl => _configuration?["Services:MsOrdens:BaseUrl"] ?? "http://localhost:5002";
    private static string EstoqueBaseUrl => _configuration?["Services:MsEstoque:BaseUrl"] ?? "http://localhost:5003";
    private static string RabbitMqHost => _configuration?["RabbitMQ:Host"] ?? "localhost";
    private static int RabbitMqPort => int.Parse(_configuration?["RabbitMQ:Port"] ?? "5672");

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Test.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
    }

    [BeforeScenario]
    public static async Task BeforeScenario(ScenarioContext scenarioContext)
    {
        var token = JwtTokenGenerator.GenerateToken();

        var cadastrosClient = CreateHttpClient(CadastrosBaseUrl, token);
        var ordensClient = CreateHttpClient(OrdensBaseUrl, token);
        var estoqueClient = CreateHttpClient(EstoqueBaseUrl, token);

        var cadastrosApi = new CadastrosApiClient(cadastrosClient);
        var ordensApi = new OrdensApiClient(ordensClient);
        var estoqueApi = new EstoqueApiClient(estoqueClient);

        scenarioContext.Set(cadastrosClient, "CadastrosHttpClient");
        scenarioContext.Set(ordensClient, "OrdensHttpClient");
        scenarioContext.Set(estoqueClient, "EstoqueHttpClient");
        scenarioContext.Set(cadastrosApi, "CadastrosApi");
        scenarioContext.Set(ordensApi, "OrdensApi");
        scenarioContext.Set(estoqueApi, "EstoqueApi");
        scenarioContext.Set(_configuration!, "Configuration");

        await WaitForServicesAsync(cadastrosClient, ordensClient, estoqueClient);
    }

    [AfterScenario]
    public static void AfterScenario(ScenarioContext scenarioContext)
    {
        if (scenarioContext.TryGetValue<HttpClient>("CadastrosHttpClient", out var c1)) c1.Dispose();
        if (scenarioContext.TryGetValue<HttpClient>("OrdensHttpClient", out var c2)) c2.Dispose();
        if (scenarioContext.TryGetValue<HttpClient>("EstoqueHttpClient", out var c3)) c3.Dispose();
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        _bus?.Stop();
    }

    public static async Task<IBusControl> GetBusAsync()
    {
        if (_bus != null) return _bus;

        _bus = Bus.Factory.CreateUsingRabbitMq(cfg =>
        {
            cfg.Host(RabbitMqHost, (ushort)RabbitMqPort, "/", h =>
            {
                h.Username(_configuration?["RabbitMQ:User"] ?? "guest");
                h.Password(_configuration?["RabbitMQ:Password"] ?? "guest");
            });
        });

        await _bus.StartAsync();
        return _bus;
    }

    private static HttpClient CreateHttpClient(string baseUrl, string token)
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client.Timeout = TimeSpan.FromSeconds(30);
        return client;
    }

    private static async Task WaitForServicesAsync(params HttpClient[] clients)
    {
        var timeout = TimeSpan.FromSeconds(60);
        var interval = TimeSpan.FromSeconds(2);
        var startTime = DateTime.UtcNow;

        while (DateTime.UtcNow - startTime < timeout)
        {
            try
            {
                var allOk = true;
                foreach (var client in clients)
                {
                    if (!await CheckServiceHealthAsync(client))
                    {
                        allOk = false;
                        break;
                    }
                }
                if (allOk) return;
            }
            catch { }
            await Task.Delay(interval);
        }

        throw new InvalidOperationException(
            $"Serviços não ficaram disponíveis em {timeout.TotalSeconds}s. " +
            "Verifique se os containers estão rodando (docker-compose up).");
    }

    private static async Task<bool> CheckServiceHealthAsync(HttpClient client)
    {
        var endpoints = new[] { "/health", "/swagger/index.html", "/" };
        foreach (var endpoint in endpoints)
        {
            try
            {
                var response = await client.GetAsync(endpoint);
                if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    return true;
            }
            catch { }
        }
        return false;
    }
}
