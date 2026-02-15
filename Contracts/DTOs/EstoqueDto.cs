namespace BddCrossService.IntegrationTests.Contracts.DTOs;

public record EstoqueDto(
    Guid Id,
    string Insumo,
    string? Descricao,
    decimal Preco,
    int QuantidadeDisponivel,
    int QuantidadeMinima,
    int QuantidadeReservada,
    int QuantidadeLivre,
    bool EmNivelCritico,
    DateTime DataCadastro);

public record CriarEstoqueRequest(
    string Insumo,
    decimal Preco,
    int QuantidadeDisponivel,
    int QuantidadeMinima,
    string? Descricao = null);

public record ReservaDto(
    Guid Id,
    Guid EstoqueId,
    Guid OrdemServicoId,
    int Quantidade,
    string Status,
    DateTime DataExpiracao,
    DateTime DataCadastro);

public record AlertaEstoqueDto(
    Guid Id,
    Guid EstoqueId,
    string Insumo,
    int QuantidadeAtual,
    int QuantidadeMinima,
    bool Notificado,
    DateTime? DataNotificacao,
    DateTime DataCadastro);
