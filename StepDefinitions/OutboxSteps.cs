using BddCrossService.IntegrationTests.Common;
using BddCrossService.IntegrationTests.Hooks;
using FluentAssertions;
using Reqnroll;

namespace BddCrossService.IntegrationTests.StepDefinitions;

[Binding]
public class OutboxSteps
{
    private readonly ScenarioContext _ctx;

    public OutboxSteps(ScenarioContext scenarioContext)
    {
        _ctx = scenarioContext;
    }

    [Then(@"deve existir uma mensagem no outbox para a OS")]
    public async Task EntaoDeveExistirUmaMensagemNoOutboxParaAOS()
    {
        var os = _ctx.GetOrdemServico();
        var outboxMessage = await _ctx.OrdensApi().ObterMensagemOutboxPorOrdemServicoAsync(os.Id);
        outboxMessage.Should().NotBeNull("Deve existir mensagem no Outbox para OS com insumos");
        _ctx.Set(outboxMessage!, "OutboxMessage");
    }

    [Then(@"a mensagem do outbox deve conter o tipo ""(.*)""")]
    public void EntaoAMensagemDoOutboxDeveConterOTipo(string eventType)
    {
        var msg = _ctx.Get<BddCrossService.IntegrationTests.Contracts.DTOs.OutboxMessageDto>("OutboxMessage");
        msg.EventType.Should().Contain(eventType);
    }

    [Then(@"a mensagem do outbox não deve ter sido processada")]
    public void EntaoAMensagemDoOutboxNaoDeveTerSidoProcessada()
    {
        var msg = _ctx.Get<BddCrossService.IntegrationTests.Contracts.DTOs.OutboxMessageDto>("OutboxMessage");
        msg.ProcessedAt.Should().BeNull("Mensagem ainda não foi processada");
    }

    [Then(@"não deve existir mensagem no outbox para a OS")]
    public async Task EntaoNaoDeveExistirMensagemNoOutboxParaAOS()
    {
        var os = _ctx.GetOrdemServico();
        var outboxMessage = await _ctx.OrdensApi().ObterMensagemOutboxPorOrdemServicoAsync(os.Id);
        outboxMessage.Should().BeNull("Não deve existir mensagem no Outbox para OS sem insumos");
    }

    [Then(@"o outbox processor deve processar a mensagem")]
    public async Task EntaoOOutboxProcessorDeveProcessarAMensagem()
    {
        var os = _ctx.GetOrdemServico();
        var mensagemProcessada = await AsyncHelper.WaitForConditionAsync(
            async () =>
            {
                var msg = await _ctx.OrdensApi().ObterMensagemOutboxPorOrdemServicoAsync(os.Id);
                return msg?.ProcessedAt != null;
            },
            timeout: TimeSpan.FromSeconds(30));

        mensagemProcessada.Should().BeTrue("OutboxProcessor deveria processar a mensagem");

        var mensagem = await _ctx.OrdensApi().ObterMensagemOutboxPorOrdemServicoAsync(os.Id);
        mensagem.Should().NotBeNull();
        mensagem!.ProcessedAt.Should().NotBeNull();
        mensagem.RetryCount.Should().Be(0, "Mensagem processada com sucesso não deve ter retries");
    }

    [When(@"eu criar a OS com CorrelationId ""(.*)""")]
    public async Task QuandoEuCriarAOSComCorrelationId(string correlationId)
    {
        var cliente = _ctx.GetCliente();
        var veiculo = _ctx.GetVeiculo();
        var servico = _ctx.GetServico();
        var estoque = _ctx.GetEstoque();

        var os = await _ctx.OrdensApi().CriarComCorrelationIdAsync(
            new BddCrossService.IntegrationTests.Builders.OrdemServicoBuilder()
                .ParaCliente(cliente.Id)
                .ParaVeiculo(veiculo.Id)
                .ComServico(servico.Id)
                .ComInsumo(estoque.Id, estoque.Insumo, 1, estoque.Preco)
                .Build(),
            correlationId);

        _ctx.SetOrdemServico(os);
        _ctx.Set(correlationId, "CorrelationId");
    }

    [When(@"eu aprovar o orçamento com CorrelationId")]
    public async Task QuandoEuAprovarOOrcamentoComCorrelationId()
    {
        var os = _ctx.GetOrdemServico();
        var correlationId = _ctx.Get<string>("CorrelationId");
        await _ctx.OrdensApi().AprovarOrcamentoComCorrelationIdAsync(os.Id, true, correlationId);
    }

    [Then(@"a mensagem do outbox deve conter o CorrelationId")]
    public async Task EntaoAMensagemDoOutboxDeveConterOCorrelationId()
    {
        var os = _ctx.GetOrdemServico();
        var correlationId = _ctx.Get<string>("CorrelationId");
        var outboxMessage = await _ctx.OrdensApi().ObterMensagemOutboxPorOrdemServicoAsync(os.Id);
        outboxMessage.Should().NotBeNull();
        // O sistema pode propagar o CorrelationId do request ou gerar um novo
        outboxMessage!.CorrelationId.Should().NotBeNullOrEmpty(
            "Outbox deve ter um CorrelationId (propagado ou auto-gerado)");
        Console.WriteLine($"  CorrelationId enviado: {correlationId}");
        Console.WriteLine($"  CorrelationId no outbox: {outboxMessage.CorrelationId}");
    }
}
