using System.Net.Http.Json;
using BddCrossService.IntegrationTests.Common;
using BddCrossService.IntegrationTests.Contracts.DTOs;

namespace BddCrossService.IntegrationTests.Clients;

public class CadastrosApiClient
{
    private readonly HttpClient _httpClient;

    public CadastrosApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ClienteDto> CriarClienteAsync(CriarClienteRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/clientes", request, JsonSerializerHelper.CamelCaseOptions);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ClienteDto>(JsonSerializerHelper.CamelCaseOptions))!;
    }

    public async Task<ClienteDto?> ObterClientePorIdAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"/api/clientes/{id}");
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadFromJsonAsync<ClienteDto>(JsonSerializerHelper.CamelCaseOptions);
    }

    public async Task<VeiculoDto> AdicionarVeiculoAsync(Guid clienteId, CriarVeiculoRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/clientes/{clienteId}/veiculos", request, JsonSerializerHelper.CamelCaseOptions);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Erro ao adicionar veículo: {response.StatusCode} - {errorContent}");
        }
        
        return (await response.Content.ReadFromJsonAsync<VeiculoDto>(JsonSerializerHelper.CamelCaseOptions))!;
    }

    public async Task<ServicoDto> CriarServicoAsync(CriarServicoRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/servicos", request, JsonSerializerHelper.CamelCaseOptions);
        
        // Se já existe, tenta criar com nome único
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            var uniqueRequest = request with { Nome = $"{request.Nome}_{Guid.NewGuid():N}" };
            response = await _httpClient.PostAsJsonAsync("/api/servicos", uniqueRequest, JsonSerializerHelper.CamelCaseOptions);
        }
        
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ServicoDto>(JsonSerializerHelper.CamelCaseOptions))!;
    }

    public async Task<ServicoDto?> ObterServicoPorIdAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/servicos/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<ServicoDto>(JsonSerializerHelper.CamelCaseOptions);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> ValidarClienteVeiculoAsync(Guid clienteId, Guid veiculoId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/clientes/{clienteId}/veiculos/{veiculoId}/validar");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<ServicoDto?> ObterServicoAsync(Guid servicoId)
    {
        return await ObterServicoPorIdAsync(servicoId);
    }

    public async Task<ClienteDto?> ObterClienteAsync(Guid clienteId)
    {
        return await ObterClientePorIdAsync(clienteId);
    }

    public async Task<VeiculoDto?> ObterVeiculoPorIdAsync(Guid veiculoId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<VeiculoDto>(
                $"/api/veiculos/{veiculoId}", JsonSerializerHelper.CamelCaseOptions);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> AtualizarClienteAsync(Guid clienteId, string novoNome)
    {
        var clienteAtual = await ObterClientePorIdAsync(clienteId);
        var payload = new
        {
            Nome = novoNome,
            Documento = clienteAtual?.Documento ?? "",
            TipoCliente = clienteAtual?.TipoCliente ?? TipoCliente.Fisica
        };
        var response = await _httpClient.PutAsJsonAsync(
            $"/api/clientes/{clienteId}",
            payload,
            JsonSerializerHelper.CamelCaseOptions);
        if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed)
            return false; // API não suporta update
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeletarClienteAsync(Guid clienteId)
    {
        var response = await _httpClient.DeleteAsync($"/api/clientes/{clienteId}");
        if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed
            || response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return false; // API não suporta delete
        return response.IsSuccessStatusCode;
    }

    public async Task DesativarServicoAsync(Guid servicoId)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"/api/servicos/{servicoId}/desativar",
            new { },
            JsonSerializerHelper.CamelCaseOptions);
        // Pode retornar 200, 204 ou 404
    }
}
