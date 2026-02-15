using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class ValidacoesSteps
{
    private readonly ScenarioContext _ctx;

    public ValidacoesSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu tentar criar uma OS com cliente inexistente")]
    public async Task QuandoEuTentarCriarUmaOSComClienteInexistente()
    {
        try
        {
            await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
                .ParaCliente(Guid.NewGuid())
                .ParaVeiculo(Guid.NewGuid())
                .ComServico(Guid.NewGuid())
                .SemInsumos()
                .Build());
        }
        catch (Exception ex)
        {
            _ctx.SetException(ex);
        }
    }

    [When(@"eu tentar criar uma OS com veículo inexistente")]
    public async Task QuandoEuTentarCriarUmaOSComVeiculoInexistente()
    {
        var cliente = _ctx.GetCliente();
        var servico = _ctx.GetServico();

        var resultado = await _ctx.OrdensApi().TentarCriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(Guid.NewGuid())
            .ComServico(servico.Id)
            .ComDescricao("Teste com veículo inválido")
            .Build());

        _ctx.Set(resultado is null, "OSRejeitada");
    }

    [Given(@"um segundo cliente cadastrado com nome ""(.*)"" e veículo")]
    public async Task DadoUmSegundoClienteCadastradoComNomeEVeiculo(string nome)
    {
        var cliente2 = await _ctx.CadastrosApi().CriarClienteAsync(
            ClienteBuilder.Padrao().ComNome(nome).Build());
        var veiculo2 = await _ctx.CadastrosApi().AdicionarVeiculoAsync(
            cliente2.Id,
            VeiculoBuilder.Padrao().ParaCliente(cliente2.Id).Build());
        _ctx.Set(cliente2, "Cliente2");
        _ctx.Set(veiculo2, "Veiculo2");
    }

    [When(@"eu tentar criar uma OS para cliente 1 com veículo do cliente 2")]
    public async Task QuandoEuTentarCriarUmaOSParaCliente1ComVeiculoDoCliente2()
    {
        var cliente1 = _ctx.GetCliente();
        var veiculo2 = _ctx.Get<VeiculoDto>("Veiculo2");
        var servico = _ctx.GetServico();

        var resultado = await _ctx.OrdensApi().TentarCriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente1.Id)
            .ParaVeiculo(veiculo2.Id)
            .ComServico(servico.Id)
            .ComDescricao("Teste com veículo de outro cliente")
            .Build());

        _ctx.Set(resultado is null, "OSRejeitada");
    }

    [Then(@"a OS deve ser rejeitada")]
    public void EntaoAOSDeveSerRejeitada()
    {
        _ctx.Get<bool>("OSRejeitada").Should().BeTrue("A criação deveria ter sido rejeitada");
    }

    [Given(@"um serviço indisponível com nome ""(.*)"" e valor de R\$ (.*)")]
    public async Task DadoUmServicoIndisponivelComNomeEValor(string nome, decimal valor)
    {
        var servico = await _ctx.CadastrosApi().CriarServicoAsync(
            new ServicoBuilder().ComNome(nome).ComValor(valor).Indisponivel().Build());
        _ctx.SetServico(servico);
    }

    [When(@"eu tentar criar a OS com o serviço indisponível")]
    public async Task QuandoEuTentarCriarAOSComOServicoIndisponivel()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var resultado = await _ctx.OrdensApi().TentarCriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(servico.Id)
            .ComDescricao("Teste com serviço indisponível")
            .Build());

        _ctx.Set(resultado is null, "OSRejeitada");
    }

    [When(@"eu tentar criar uma OS com serviço inexistente")]
    public async Task QuandoEuTentarCriarUmaOSComServicoInexistente()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();

        var resultado = await _ctx.OrdensApi().TentarCriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id)
            .ParaVeiculo(veiculo.Id)
            .ComServico(Guid.NewGuid())
            .ComDescricao("Teste com serviço inexistente")
            .Build());

        _ctx.Set(resultado is null, "OSRejeitada");
    }

    [When(@"eu validar cliente e veículo via API")]
    public async Task QuandoEuValidarClienteEVeiculoViaAPI()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var resultado = await _ctx.CadastrosApi().ValidarClienteVeiculoAsync(cliente.Id, veiculo.Id);
        _ctx.Set(resultado, "ValidacaoResultado");
    }

    [When(@"eu validar cliente e veículo com IDs inexistentes")]
    public async Task QuandoEuValidarClienteEVeiculoComIDsInexistentes()
    {
        var resultado = await _ctx.CadastrosApi().ValidarClienteVeiculoAsync(Guid.NewGuid(), Guid.NewGuid());
        _ctx.Set(resultado, "ValidacaoResultado");
    }

    [Then(@"a validação deve retornar verdadeiro")]
    public void EntaoAValidacaoDeveRetornarVerdadeiro()
    {
        _ctx.Get<bool>("ValidacaoResultado").Should().BeTrue();
    }

    [Then(@"a validação deve retornar falso")]
    public void EntaoAValidacaoDeveRetornarFalso()
    {
        _ctx.Get<bool>("ValidacaoResultado").Should().BeFalse();
    }

    [When(@"eu obter o serviço por ID")]
    public async Task QuandoEuObterOServicoPorID()
    {
        var servico = _ctx.GetServico();
        var resultado = await _ctx.CadastrosApi().ObterServicoAsync(servico.Id);
        _ctx.Set(resultado, "ServicoObtido");
    }

    [Then(@"o serviço deve ter valor R\$ (.*)")]
    public void EntaoOServicoDeveTerValor(decimal valor)
    {
        var servico = _ctx.Get<ServicoDto?>("ServicoObtido");
        servico.Should().NotBeNull();
        servico!.Valor.Should().Be(valor);
    }

    [When(@"eu obter o cliente por ID")]
    public async Task QuandoEuObterOClientePorID()
    {
        var cliente = _ctx.GetCliente();
        var resultado = await _ctx.CadastrosApi().ObterClienteAsync(cliente.Id);
        _ctx.Set(resultado, "ClienteObtido");
    }

    [Then(@"o cliente deve ter nome ""(.*)""")]
    public void EntaoOClienteDeveTerNome(string nome)
    {
        var cliente = _ctx.Get<ClienteDto?>("ClienteObtido");
        cliente.Should().NotBeNull();
        cliente!.Nome.Should().Be(nome);
    }
}
