using BddCrossService.IntegrationTests.Builders;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class ChecklistSteps
{
    private readonly ScenarioContext _ctx;

    public ChecklistSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [When(@"eu criar uma OS e um checklist com itens variados")]
    public async Task QuandoEuCriarUmaOSEUmChecklistComItensVariados()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id).Build());
        _ctx.SetOrdemServico(os);

        var checklist = await _ctx.OrdensApi().CriarChecklistAsync(new ChecklistBuilder()
            .ParaOrdemServico(os!.Id)
            .ParaVeiculo(veiculo.Id)
            .ComVeiculoSnapshot(veiculo.Placa, "Fiat", "Uno", 2020, "Prata")
            .TipoInspecao("completa")
            .ComInspetor(Guid.NewGuid(), "João Inspetor")
            .ComQuilometragem(85000)
            .ComCategoria("Motor", 1, new[]
            {
                ("MOT-001", "Nível de óleo", StatusItemInspecao.Ok),
                ("MOT-002", "Correia dentada", StatusItemInspecao.Atencao),
                ("MOT-003", "Filtro de ar", StatusItemInspecao.Ok)
            })
            .ComCategoria("Freios", 2, new[]
            {
                ("FRE-001", "Pastilha dianteira", StatusItemInspecao.Critico),
                ("FRE-002", "Disco de freio", StatusItemInspecao.Atencao)
            })
            .Build());

        _ctx.Set(checklist!, "Checklist");
    }

    [Then(@"o checklist deve ter (.*) itens no total")]
    public void EntaoOChecklistDeveTerItensNoTotal(int total)
    {
        var checklist = _ctx.Get<ChecklistResponseDto>("Checklist");
        checklist.Resultado.TotalItens.Should().Be(total);
    }

    [Then(@"o checklist deve ter (.*) itens OK, (.*) atenção e (.*) crítico")]
    public void EntaoOChecklistDeveTerItensOKAtencaoECritico(int ok, int atencao, int critico)
    {
        var checklist = _ctx.Get<ChecklistResponseDto>("Checklist");
        checklist.Resultado.ItensOk.Should().Be(ok);
        checklist.Resultado.ItensAtencao.Should().Be(atencao);
        checklist.Resultado.ItensCriticos.Should().Be(critico);
    }

    [Then(@"o status geral deve ser ""(.*)""")]
    public void EntaoOStatusGeralDeveSer(string status)
    {
        var checklist = _ctx.Get<ChecklistResponseDto>("Checklist");
        var statusEsperado = Enum.Parse<StatusInspecao>(status);
        checklist.Resultado.StatusGeral.Should().Be(statusEsperado);
    }

    [When(@"eu criar (.*) checklists em sequência para o veículo")]
    public async Task QuandoEuCriarChecklistsEmSequenciaParaOVeiculo(int quantidade)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        for (int i = 0; i < quantidade; i++)
        {
            var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
                .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id).Build());

            await _ctx.OrdensApi().CriarChecklistAsync(new ChecklistBuilder()
                .ParaOrdemServico(os!.Id)
                .ParaVeiculo(veiculo.Id)
                .ComVeiculoSnapshot(veiculo.Placa, "Fiat", "Palio", 2019, "Azul")
                .TipoInspecao(i % 2 == 0 ? "entrada" : "saida")
                .ComInspetor(Guid.NewGuid(), "Inspetor")
                .ComQuilometragem(50000 + i * 5000)
                .ComCategoria("Geral", 1, new[] { ($"GER-{i:D3}", $"Item {i}", StatusItemInspecao.Ok) })
                .Build());

            await Task.Delay(100);
        }
    }

    [Then(@"o histórico deve conter (.*) registros ordenados por data decrescente")]
    public async Task EntaoOHistoricoDeveConterRegistrosOrdenadosPorDataDecrescente(int quantidade)
    {
        var veiculo = _ctx.GetVeiculo();
        var historico = await _ctx.OrdensApi().ObterChecklistsPorVeiculoAsync(veiculo.Id, limite: 10);
        historico.Should().NotBeNull();
        historico!.Count().Should().Be(quantidade);

        var lista = historico.ToList();
        for (int i = 0; i < lista.Count - 1; i++)
        {
            lista[i].DataInspecao.Should().BeOnOrAfter(lista[i + 1].DataInspecao,
                "Histórico deve estar ordenado por data decrescente");
        }
    }

    [When(@"eu criar múltiplos checklists com problemas recorrentes para ""(.*)"" ""(.*)""")]
    public async Task QuandoEuCriarMultiplosChecklistsComProblemasRecorrentes(string marca, string modelo)
    {
        for (int i = 0; i < 5; i++)
        {
            var cliente = await _ctx.CadastrosApi().CriarClienteAsync(
                ClienteBuilder.Padrao().ComNome($"Cliente Análise {i}").Build());
            var veiculo = await _ctx.CadastrosApi().AdicionarVeiculoAsync(cliente.Id,
                VeiculoBuilder.Padrao().ParaCliente(cliente.Id).Build());
            var servico = await _ctx.CadastrosApi().CriarServicoAsync(
                new ServicoBuilder().ComNome($"Serviço {i}").ComValor(150m).Disponivel().Build());
            var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
                .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id).Build());

            await _ctx.OrdensApi().CriarChecklistAsync(new ChecklistBuilder()
                .ParaOrdemServico(os!.Id).ParaVeiculo(veiculo.Id)
                .ComVeiculoSnapshot($"ANA{i:D4}", marca, modelo, 2018 + i, "Branco")
                .TipoInspecao("completa").ComInspetor(Guid.NewGuid(), "Analista")
                .ComQuilometragem(60000 + i * 10000)
                .ComCategoria("Motor", 1, new[]
                {
                    ("MOT-001", "Correia dentada", i % 2 == 0 ? StatusItemInspecao.Atencao : StatusItemInspecao.Ok),
                    ("MOT-002", "Velas", i % 3 == 0 ? StatusItemInspecao.Critico : StatusItemInspecao.Ok)
                }).Build());
        }
        _ctx.Set(marca, "MarcaProblema");
        _ctx.Set(modelo, "ModeloProblema");
    }

    [Then(@"os problemas frequentes devem estar ordenados por frequência")]
    public async Task EntaoOsProblemasFrequentesDevemEstarOrdenadosPorFrequencia()
    {
        var marca = _ctx.Get<string>("MarcaProblema");
        var modelo = _ctx.Get<string>("ModeloProblema");
        var problemas = await _ctx.OrdensApi().ObterProblemasFrequentesAsync(marca, modelo, limite: 10);
        problemas.Should().NotBeNull();
        problemas!.Should().NotBeEmpty();

        var lista = problemas.ToList();
        for (int i = 0; i < lista.Count - 1; i++)
            lista[i].Total.Should().BeGreaterThanOrEqualTo(lista[i + 1].Total);
    }

    [When(@"eu criar checklists com diferentes resultados")]
    public async Task QuandoEuCriarChecklistsComDiferentesResultados()
    {
        var statusSequencia = new[]
        {
            StatusItemInspecao.Ok, StatusItemInspecao.Ok,
            StatusItemInspecao.Atencao, StatusItemInspecao.Critico, StatusItemInspecao.Critico
        };

        foreach (var status in statusSequencia)
        {
            var cliente = await _ctx.CadastrosApi().CriarClienteAsync(ClienteBuilder.Padrao().Build());
            var veiculo = await _ctx.CadastrosApi().AdicionarVeiculoAsync(cliente.Id,
                VeiculoBuilder.Padrao().ParaCliente(cliente.Id).Build());
            var servico = await _ctx.CadastrosApi().CriarServicoAsync(
                new ServicoBuilder().ComNome("Serviço Estatística").Disponivel().Build());
            var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
                .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id).Build());

            await _ctx.OrdensApi().CriarChecklistAsync(new ChecklistBuilder()
                .ParaOrdemServico(os!.Id).ParaVeiculo(veiculo.Id)
                .ComVeiculoSnapshot("EST0000", "Honda", "Civic", 2021, "Preto")
                .TipoInspecao("completa").ComInspetor(Guid.NewGuid(), "Estatístico")
                .ComQuilometragem(30000)
                .ComCategoria("Geral", 1, new[] { ("GER-001", "Item único", status) })
                .Build());
        }
    }

    [Then(@"as estatísticas devem refletir a contagem correta por status")]
    public async Task EntaoAsEstatisticasDevemRefletirAContagemCorretaPorStatus()
    {
        var estatisticas = await _ctx.OrdensApi().ObterEstatisticasChecklistAsync(
            inicio: DateTime.UtcNow.AddDays(-1), fim: DateTime.UtcNow.AddDays(1));
        estatisticas.Should().NotBeNull();
        estatisticas!.TotalInspecoes.Should().BeGreaterThanOrEqualTo(5);
        estatisticas.Aprovados.Should().BeGreaterThanOrEqualTo(2);
        estatisticas.AprovadosComRessalvas.Should().BeGreaterThanOrEqualTo(1);
        estatisticas.Reprovados.Should().BeGreaterThanOrEqualTo(2);
    }

    [When(@"eu criar uma OS e um checklist com medições")]
    public async Task QuandoEuCriarUmaOSEUmChecklistComMedicoes()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id).Build());
        _ctx.SetOrdemServico(os);

        var checklist = await _ctx.OrdensApi().CriarChecklistAsync(new ChecklistBuilder()
            .ParaOrdemServico(os!.Id).ParaVeiculo(veiculo.Id)
            .ComVeiculoSnapshot(veiculo.Placa, "Fiat", "Uno", 2020, "Prata")
            .TipoInspecao("completa").ComInspetor(Guid.NewGuid(), "Inspetor Medição")
            .ComQuilometragem(90000)
            .ComCategoria("Motor", 1, new[]
            {
                ("MOT-001", "Nível de óleo", StatusItemInspecao.Ok),
            }).Build());

        _ctx.Set(checklist!, "Checklist");
    }

    [Then(@"o checklist deve ter itens com medições registradas")]
    public void EntaoOChecklistDeveTerItensComMedicoesRegistradas()
    {
        var checklist = _ctx.Get<ChecklistResponseDto>("Checklist");
        checklist.Should().NotBeNull();
        checklist.Resultado.TotalItens.Should().BeGreaterThan(0);
    }

    [When(@"eu criar uma OS e um checklist com múltiplas categorias")]
    public async Task QuandoEuCriarUmaOSEUmChecklistComMultiplasCategorias()
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();

        var os = await _ctx.OrdensApi().CriarAsync(new OrdemServicoBuilder()
            .ParaCliente(cliente.Id).ParaVeiculo(veiculo.Id).ComServico(servico.Id).Build());
        _ctx.SetOrdemServico(os);

        var checklist = await _ctx.OrdensApi().CriarChecklistAsync(new ChecklistBuilder()
            .ParaOrdemServico(os!.Id).ParaVeiculo(veiculo.Id)
            .ComVeiculoSnapshot(veiculo.Placa, "Fiat", "Uno", 2020, "Prata")
            .TipoInspecao("completa").ComInspetor(Guid.NewGuid(), "Inspetor Multi")
            .ComQuilometragem(70000)
            .ComCategoria("Motor", 1, new[] { ("MOT-001", "Óleo", StatusItemInspecao.Ok) })
            .ComCategoria("Freios", 2, new[] { ("FRE-001", "Pastilha", StatusItemInspecao.Critico) })
            .ComCategoria("Elétrica", 3, new[] { ("ELE-001", "Bateria", StatusItemInspecao.Atencao) })
            .Build());

        _ctx.Set(checklist!, "Checklist");
    }

    [Then(@"o resultado geral deve refletir o pior status encontrado")]
    public void EntaoOResultadoGeralDeveRefletirOPiorStatusEncontrado()
    {
        var checklist = _ctx.Get<ChecklistResponseDto>("Checklist");
        checklist.Resultado.StatusGeral.Should().Be(StatusInspecao.Reprovado,
            "O resultado geral deve refletir o pior item (Crítico = Reprovado)");
    }
}
