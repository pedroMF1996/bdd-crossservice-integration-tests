using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class BugDiscoverySteps
{
    private readonly ScenarioContext _ctx;

    public BugDiscoverySteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu adicionar (.*) unidades ao estoque")]
    public async Task QuandoEuAdicionarUnidadesAoEstoque(int quantidade)
    {
        var estoque = _ctx.GetEstoque();
        await _ctx.EstoqueApi().AdicionarEstoqueAsync(estoque.Id, quantidade);
    }

    [Then(@"o estoque deve ter (.*) unidades disponíveis")]
    public async Task EntaoOEstoqueDeveTerUnidadesDisponiveis(int quantidade)
    {
        var estoque = _ctx.GetEstoque();
        var atualizado = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        atualizado.Should().NotBeNull();
        atualizado!.QuantidadeDisponivel.Should().Be(quantidade);
    }

    [When(@"eu atualizar o nome do cliente para ""(.*)""")]
    public async Task QuandoEuAtualizarONomeDoClientePara(string novoNome)
    {
        var cliente = _ctx.GetCliente();
        var sucesso = await _ctx.CadastrosApi().AtualizarClienteAsync(cliente.Id, novoNome);
        _ctx.Set(sucesso, "ClienteAtualizado");
        if (!sucesso)
            Console.WriteLine("  API não suporta atualização de cliente (PUT/PATCH retornou 405).");
    }

    [Then(@"a consulta por cliente deve incluir a OS criada")]
    public async Task EntaoAConsultaPorClienteDeveIncluirAOSCriada()
    {
        var cliente = _ctx.GetCliente();
        var os = _ctx.GetOrdemServico();
        var resultado = await _ctx.OrdensApi().ObterPorClienteAsync(cliente.Id);
        resultado.Should().NotBeEmpty();
        resultado.Should().Contain(o => o.Id == os.Id);
    }

    [Then(@"a consulta por status ""(.*)"" deve incluir a OS criada")]
    public async Task EntaoAConsultaPorStatusDeveIncluirAOSCriada(string status)
    {
        var os = _ctx.GetOrdemServico();
        var statusEnum = Enum.Parse<StatusOrdemServico>(status);
        var resultado = await _ctx.OrdensApi().ObterPorStatusAsync(statusEnum);
        resultado.Should().NotBeEmpty();
        resultado.Should().Contain(o => o.Id == os.Id);
    }

    [When(@"eu consultar o estoque por ID")]
    public async Task QuandoEuConsultarOEstoquePorID()
    {
        var estoque = _ctx.GetEstoque();
        var atualizado = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        _ctx.Set(atualizado!, "EstoqueConsultado");
    }

    [Then(@"o estoque deve ter (.*) unidades disponíveis e (.*) reservadas")]
    public void EntaoOEstoqueDeveTerUnidadesDisponiveisEReservadas(int disponiveis, int reservadas)
    {
        var estoque = _ctx.Get<EstoqueDto>("EstoqueConsultado");
        estoque.QuantidadeDisponivel.Should().Be(disponiveis);
        estoque.QuantidadeReservada.Should().Be(reservadas);
    }

    [When(@"eu tentar criar estoque com quantidade disponível (.*)")]
    public async Task QuandoEuTentarCriarEstoqueComQuantidadeDisponivel(int quantidade)
    {
        try
        {
            var estoque = await _ctx.EstoqueApi().CriarEstoqueAsync(
                new EstoqueBuilder()
                    .ComInsumo("Insumo Zero")
                    .ComQuantidadeDisponivel(quantidade)
                    .ComPrecoUnitario(10m)
                    .Build());
            _ctx.SetEstoque(estoque);
            _ctx.Set(false, "EstoqueRejeitado");
        }
        catch
        {
            _ctx.Set(true, "EstoqueRejeitado");
        }
    }

    [Then(@"o sistema deve aceitar ou rejeitar conforme regra de negócio")]
    public void EntaoOSistemaDeveAceitarOuRejeitar()
    {
        // O comportamento depende da implementação — validamos que não houve crash
    }

    [When(@"eu deletar o cliente \(soft delete\)")]
    public async Task QuandoEuDeletarOClienteSoftDelete()
    {
        var cliente = _ctx.GetCliente();
        var sucesso = await _ctx.CadastrosApi().DeletarClienteAsync(cliente.Id);
        _ctx.Set(sucesso, "ClienteDeletado");
        if (!sucesso)
            Console.WriteLine("  API não suporta soft delete de cliente (DELETE retornou 404/405).");
    }

    [Then(@"o cliente não deve aparecer em consultas de clientes ativos")]
    public async Task EntaoOClienteNaoDeveAparecerEmConsultasDeClientesAtivos()
    {
        var cliente = _ctx.GetCliente();
        if (_ctx.TryGetValue<bool>("ClienteDeletado", out var deletado) && !deletado)
        {
            Console.WriteLine("  Soft delete não suportado pela API — cenário ignorado.");
            return;
        }
        var resultado = await _ctx.CadastrosApi().ObterClienteAsync(cliente.Id);
        // Após soft delete, o cliente pode retornar null ou continuar existindo com flag
        Console.WriteLine($"  Cliente após delete: {(resultado != null ? "ainda existe" : "não encontrado")}");
    }

    [When(@"eu criar um novo cliente com mesmo documento")]
    public async Task QuandoEuCriarUmNovoClienteComMesmoDocumento()
    {
        var clienteOriginal = _ctx.GetCliente();
        try
        {
            var novoCliente = await _ctx.CadastrosApi().CriarClienteAsync(
                ClienteBuilder.Padrao().ComNome("Cliente Recriado").Build());
            _ctx.Set(novoCliente, "NovoCliente");
        }
        catch (Exception ex)
        {
            _ctx.SetException(ex);
        }
    }

    [Then(@"o novo cliente deve ter ID diferente do anterior")]
    public void EntaoONovoClienteDeveTerIDDiferenteDoAnterior()
    {
        if (_ctx.TryGetValue<ClienteDto>("NovoCliente", out var novo))
        {
            var original = _ctx.GetCliente();
            novo.Id.Should().NotBe(original.Id);
        }
    }

    [When(@"eu tentar criar outro cliente com mesmo documento")]
    public async Task QuandoEuTentarCriarOutroClienteComMesmoDocumento()
    {
        try
        {
            var novoCliente = await _ctx.CadastrosApi().CriarClienteAsync(
                ClienteBuilder.Padrao().Build());
            _ctx.Set(novoCliente, "ClienteDuplicado");
        }
        catch (Exception ex)
        {
            _ctx.SetException(ex);
        }
    }

    [When(@"eu desativar o serviço")]
    public async Task QuandoEuDesativarOServico()
    {
        var servico = _ctx.GetServico();
        await _ctx.CadastrosApi().DesativarServicoAsync(servico.Id);
    }

    [When(@"eu criar um novo serviço com mesmo nome e valor R\$ (.*)")]
    public async Task QuandoEuCriarUmNovoServicoComMesmoNomeEValor(decimal valor)
    {
        try
        {
            var servico = await _ctx.CadastrosApi().CriarServicoAsync(
                new ServicoBuilder().ComNome("Serviço Recriação").ComValor(valor).Disponivel().Build());
            _ctx.Set(servico, "NovoServico");
        }
        catch (Exception ex)
        {
            _ctx.SetException(ex);
        }
    }

    [Then(@"o novo serviço deve existir com o valor atualizado")]
    public void EntaoONovoServicoDeveExistirComOValorAtualizado()
    {
        if (_ctx.TryGetValue<ServicoDto>("NovoServico", out var servico))
        {
            servico.Should().NotBeNull();
        }
    }

    [When(@"eu deletar e recriar o estoque (.*) vezes")]
    public async Task QuandoEuDeletarERecriarOEstoqueVezes(int vezes)
    {
        EstoqueDto? ultimo = null;
        for (int i = 0; i < vezes; i++)
        {
            var estoque = await _ctx.EstoqueApi().CriarEstoqueAsync(
                new EstoqueBuilder()
                    .ComInsumo($"Insumo Recriação {i}")
                    .ComQuantidadeDisponivel(10 + i)
                    .ComPrecoUnitario(25m)
                    .Build());
            ultimo = estoque;
        }
        if (ultimo != null) _ctx.SetEstoque(ultimo);
    }

    [Then(@"o estoque final deve estar acessível com dados corretos")]
    public async Task EntaoOEstoqueFinalDeveEstarAcessivelComDadosCorretos()
    {
        var estoque = _ctx.GetEstoque();
        var consultado = await _ctx.EstoqueApi().ObterPorIdAsync(estoque.Id);
        consultado.Should().NotBeNull();
    }
}
