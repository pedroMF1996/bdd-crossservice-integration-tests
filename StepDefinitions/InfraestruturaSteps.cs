using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class InfraestruturaSteps
{
    private readonly ScenarioContext _ctx;

    public InfraestruturaSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [Given(@"um cliente cadastrado")]
    public async Task DadoUmClienteCadastrado()
    {
        var cliente = await _ctx.CadastrosApi().CriarClienteAsync(ClienteBuilder.Padrao().Build());
        _ctx.SetCliente(cliente);
    }

    [Given(@"um cliente cadastrado com nome ""(.*)""")]
    public async Task DadoUmClienteCadastradoComNome(string nome)
    {
        var cliente = await _ctx.CadastrosApi().CriarClienteAsync(
            ClienteBuilder.Padrao().ComNome(nome).Build());
        _ctx.SetCliente(cliente);
    }

    [Given(@"um veículo cadastrado para o cliente")]
    public async Task DadoUmVeiculoCadastradoParaOCliente()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = await _ctx.CadastrosApi().AdicionarVeiculoAsync(
            cliente.Id,
            VeiculoBuilder.Padrao().ParaCliente(cliente.Id).Build());
        _ctx.SetVeiculo(veiculo);
    }

    [Given(@"um veículo cadastrado com marca ""(.*)"" e modelo ""(.*)""")]
    public async Task DadoUmVeiculoCadastradoComMarcaEModelo(string marca, string modelo)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = await _ctx.CadastrosApi().AdicionarVeiculoAsync(
            cliente.Id,
            VeiculoBuilder.Padrao().ParaCliente(cliente.Id).ComMarca(marca).ComModelo(modelo).Build());
        _ctx.SetVeiculo(veiculo);
    }

    [Given(@"um serviço disponível")]
    public async Task DadoUmServicoDisponivel()
    {
        var servico = await _ctx.CadastrosApi().CriarServicoAsync(ServicoBuilder.Padrao().Build());
        _ctx.SetServico(servico);
    }

    [Given(@"um serviço disponível com valor de R\$ (.*)")]
    public async Task DadoUmServicoDisponivelComValor(decimal valor)
    {
        var servico = await _ctx.CadastrosApi().CriarServicoAsync(
            new ServicoBuilder().ComValor(valor).Disponivel().Build());
        _ctx.SetServico(servico);
    }

    [Given(@"um serviço disponível com nome ""(.*)"" e valor de R\$ (.*)")]
    public async Task DadoUmServicoDisponivelComNomeEValor(string nome, decimal valor)
    {
        var servico = await _ctx.CadastrosApi().CriarServicoAsync(
            new ServicoBuilder().ComNome(nome).ComValor(valor).Disponivel().Build());
        _ctx.SetServico(servico);
    }

    [Given(@"um estoque de ""(.*)"" com (.*) unidades disponíveis a R\$ (.*)")]
    public async Task DadoUmEstoqueComUnidadesDisponiveisAPreco(string insumo, int quantidade, decimal preco)
    {
        var estoque = await _ctx.EstoqueApi().CriarEstoqueAsync(
            new EstoqueBuilder()
                .ComInsumo(insumo)
                .ComQuantidadeDisponivel(quantidade)
                .ComPrecoUnitario(preco)
                .Build());
        _ctx.SetEstoque(estoque);
    }

    [Given(@"um estoque de ""(.*)"" com (.*) unidades disponíveis e mínimo de (.*) a R\$ (.*)")]
    public async Task DadoUmEstoqueComUnidadesEMinimo(string insumo, int quantidade, int minimo, decimal preco)
    {
        var estoque = await _ctx.EstoqueApi().CriarEstoqueAsync(
            new EstoqueBuilder()
                .ComInsumo(insumo)
                .ComQuantidadeDisponivel(quantidade)
                .ComQuantidadeMinima(minimo)
                .ComPrecoUnitario(preco)
                .Build());
        _ctx.SetEstoque(estoque);
    }

    [Given(@"um segundo estoque de ""(.*)"" com (.*) unidades disponíveis a R\$ (.*)")]
    public async Task DadoUmSegundoEstoque(string insumo, int quantidade, decimal preco)
    {
        var estoque = await _ctx.EstoqueApi().CriarEstoqueAsync(
            new EstoqueBuilder()
                .ComInsumo(insumo)
                .ComQuantidadeDisponivel(quantidade)
                .ComPrecoUnitario(preco)
                .Build());
        _ctx.SetEstoque(estoque, "Estoque2");
    }

    [Given(@"um terceiro estoque de ""(.*)"" com (.*) unidades disponíveis a R\$ (.*)")]
    public async Task DadoUmTerceiroEstoque(string insumo, int quantidade, decimal preco)
    {
        var estoque = await _ctx.EstoqueApi().CriarEstoqueAsync(
            new EstoqueBuilder()
                .ComInsumo(insumo)
                .ComQuantidadeDisponivel(quantidade)
                .ComPrecoUnitario(preco)
                .Build());
        _ctx.SetEstoque(estoque, "Estoque3");
    }

    [Given(@"a infraestrutura base criada \(cliente, veículo, serviço\)")]
    public async Task DadoAInfraestruturaBaseCriada()
    {
        await DadoUmClienteCadastrado();
        await DadoUmVeiculoCadastradoParaOCliente();
        await DadoUmServicoDisponivel();
    }

    [Given(@"a infraestrutura base criada com serviço a R\$ (.*)")]
    public async Task DadoAInfraestruturaBaseCriadaComServicoValor(decimal valor)
    {
        await DadoUmClienteCadastrado();
        await DadoUmVeiculoCadastradoParaOCliente();
        await DadoUmServicoDisponivelComValor(valor);
    }
}
