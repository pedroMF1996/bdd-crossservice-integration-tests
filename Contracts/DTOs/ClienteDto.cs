namespace BddCrossService.IntegrationTests.Contracts.DTOs;

public record ClienteDto(
    Guid Id,
    string Nome,
    string Documento,
    TipoCliente TipoCliente,
    Sexo? Sexo,
    DateTime? DataNascimento);

public record CriarClienteRequest(
    string Nome,
    string Documento,
    TipoCliente TipoCliente,
    Sexo? Sexo,
    DateTime? DataNascimento);

public enum TipoCliente
{
    Fisica = 0,
    Juridica = 1
}

public enum Sexo
{
    NaoInformado = 0,
    Masculino = 1,
    Feminino = 2
}
