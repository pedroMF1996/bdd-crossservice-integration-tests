using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Clients;
using BddCrossService.IntegrationTests.Contracts.DTOs;

namespace BddCrossService.IntegrationTests.Common;

/// <summary>
/// Helper para criação de cenários reutilizáveis nos testes E2E.
/// Encapsula fluxos comuns como criação de cliente+veículo+serviço+estoque,
/// aprovação de orçamento, aguardar saga, etc.
/// </summary>
public class ScenarioHelper
{
    private readonly CadastrosApiClient _cadastrosApi;
    private readonly OrdensApiClient _ordensApi;
    private readonly EstoqueApiClient _estoqueApi;

    public ScenarioHelper(CadastrosApiClient cadastrosApi, OrdensApiClient ordensApi, EstoqueApiClient estoqueApi)
    {
        _cadastrosApi = cadastrosApi;
        _ordensApi = ordensApi;
        _estoqueApi = estoqueApi;
    }

    /// <summary>
    /// Cria infraestrutura base: cliente + veículo + serviço.
    /// </summary>
    public async Task<(ClienteDto Cliente, VeiculoDto Veiculo, ServicoDto Servico)> CriarInfraestruturaBaseAsync(
        string? nomeCliente = null,
        decimal valorServico = 150.00m,
        string? nomeServico = null)
    {
        var cliente = await _cadastrosApi.CriarClienteAsync(ClienteBuilder.Padrao()
            .ComNome(nomeCliente ?? $"Cliente E2E {Guid.NewGuid():N}"[..20])
            .Build());

        var veiculo = await _cadastrosApi.AdicionarVeiculoAsync(cliente.Id,
            VeiculoBuilder.Padrao().ParaCliente(cliente.Id).Build());

        var servico = await _cadastrosApi.CriarServicoAsync(new ServicoBuilder()
            .ComNome(nomeServico ?? $"Serviço E2E {Guid.NewGuid():N}"[..20])
            .ComValor(valorServico)
            .Disponivel()
            .Build());

        return (cliente, veiculo, servico);
    }

    /// <summary>
    /// Cria item de estoque.
    /// </summary>
    public async Task<EstoqueDto> CriarEstoqueAsync(
        string? nome = null,
        int quantidadeDisponivel = 100,
        int quantidadeMinima = 10,
        decimal precoUnitario = 50.00m)
    {
        return await _estoqueApi.CriarEstoqueAsync(new EstoqueBuilder()
            .ComInsumo(nome ?? $"Insumo E2E {Guid.NewGuid():N}"[..20])
            .ComQuantidadeDisponivel(quantidadeDisponivel)
            .ComQuantidadeMinima(quantidadeMinima)
            .ComPrecoUnitario(precoUnitario)
            .Build());
    }

    /// <summary>
    /// Cria OS com insumos e retorna a OS criada.
    /// </summary>
    public async Task<OrdemServicoDto> CriarOSComInsumosAsync(
        Guid clienteId, Guid veiculoId, Guid servicoId,
        params (Guid estoqueId, string nome, int quantidade, decimal preco)[] insumos)
    {
        var builder = new OrdemServicoBuilder()
            .ParaCliente(clienteId)
            .ParaVeiculo(veiculoId)
            .ComServico(servicoId);

        foreach (var (estoqueId, nome, quantidade, preco) in insumos)
            builder.ComInsumo(estoqueId, nome, quantidade, preco);

        return await _ordensApi.CriarAsync(builder.Build());
    }

    /// <summary>
    /// Cria OS sem insumos.
    /// </summary>
    public async Task<OrdemServicoDto> CriarOSSemInsumosAsync(
        Guid clienteId, Guid veiculoId, Guid servicoId, string? descricao = null)
    {
        return await _ordensApi.CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(clienteId)
            .ParaVeiculo(veiculoId)
            .ComServico(servicoId)
            .ComDescricao(descricao ?? "OS sem insumos E2E")
            .SemInsumos()
            .Build());
    }

    /// <summary>
    /// Aprova orçamento e aguarda saga completar.
    /// Retorna (sagaCompletou, osFinal).
    /// </summary>
    public async Task<(bool SagaCompletou, OrdemServicoDto? OsFinal)> AprovarEAguardarSagaAsync(
        Guid ordemServicoId,
        TimeSpan? timeout = null)
    {
        await _ordensApi.AprovarOrcamentoAsync(ordemServicoId, true);

        var sagaCompleta = await AsyncHelper.WaitForConditionAsync(
            async () => (await _ordensApi.ObterPorIdAsync(ordemServicoId))?.SagaStatus == SagaStatus.Completa,
            timeout: timeout ?? TimeSpan.FromSeconds(30));

        var osFinal = await _ordensApi.ObterPorIdAsync(ordemServicoId);
        return (sagaCompleta, osFinal);
    }

    /// <summary>
    /// Fluxo completo: infraestrutura + estoque + OS + aprovar + saga.
    /// Retorna todos os artefatos criados.
    /// </summary>
    public async Task<ScenarioResult> CriarFluxoCompletoComSagaAsync(
        int quantidadeInsumo = 3,
        int estoqueDisponivel = 100,
        decimal precoInsumo = 50.00m,
        decimal valorServico = 200.00m)
    {
        var (cliente, veiculo, servico) = await CriarInfraestruturaBaseAsync(valorServico: valorServico);
        var nomeInsumo = $"Insumo E2E {Guid.NewGuid():N}"[..20];
        var estoque = await CriarEstoqueAsync(nome: nomeInsumo, quantidadeDisponivel: estoqueDisponivel, precoUnitario: precoInsumo);

        var os = await CriarOSComInsumosAsync(
            cliente.Id, veiculo.Id, servico.Id,
            (estoque.Id, nomeInsumo, quantidadeInsumo, precoInsumo));

        var (sagaCompletou, osFinal) = await AprovarEAguardarSagaAsync(os.Id);

        return new ScenarioResult(cliente, veiculo, servico, new[] { estoque }, osFinal ?? os, sagaCompletou);
    }
}

public record ScenarioResult(
    ClienteDto Cliente,
    VeiculoDto Veiculo,
    ServicoDto Servico,
    EstoqueDto[] Estoques,
    OrdemServicoDto OrdemServico,
    bool SagaCompletou);
