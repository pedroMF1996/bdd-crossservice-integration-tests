using BddCrossService.IntegrationTests.Clients;
using BddCrossService.IntegrationTests.Contracts.DTOs;
using Reqnroll;

namespace BddCrossService.IntegrationTests.Hooks;

public static class ScenarioContextExtensions
{
    public static CadastrosApiClient CadastrosApi(this ScenarioContext ctx) => ctx.Get<CadastrosApiClient>("CadastrosApi");
    public static OrdensApiClient OrdensApi(this ScenarioContext ctx) => ctx.Get<OrdensApiClient>("OrdensApi");
    public static EstoqueApiClient EstoqueApi(this ScenarioContext ctx) => ctx.Get<EstoqueApiClient>("EstoqueApi");

    public static void SetCliente(this ScenarioContext ctx, ClienteDto cliente) => ctx.Set(cliente, "Cliente");
    public static ClienteDto GetCliente(this ScenarioContext ctx) => ctx.Get<ClienteDto>("Cliente");

    public static void SetVeiculo(this ScenarioContext ctx, VeiculoDto veiculo) => ctx.Set(veiculo, "Veiculo");
    public static VeiculoDto GetVeiculo(this ScenarioContext ctx) => ctx.Get<VeiculoDto>("Veiculo");

    public static void SetServico(this ScenarioContext ctx, ServicoDto servico) => ctx.Set(servico, "Servico");
    public static ServicoDto GetServico(this ScenarioContext ctx) => ctx.Get<ServicoDto>("Servico");

    public static void SetEstoque(this ScenarioContext ctx, EstoqueDto estoque, string key = "Estoque")
        => ctx.Set(estoque, key);
    public static EstoqueDto GetEstoque(this ScenarioContext ctx, string key = "Estoque")
        => ctx.Get<EstoqueDto>(key);

    public static void SetOrdemServico(this ScenarioContext ctx, OrdemServicoDto os) => ctx.Set(os, "OrdemServico");
    public static OrdemServicoDto GetOrdemServico(this ScenarioContext ctx) => ctx.Get<OrdemServicoDto>("OrdemServico");

    public static void SetOrdemServico2(this ScenarioContext ctx, OrdemServicoDto os) => ctx.Set(os, "OrdemServico2");
    public static OrdemServicoDto GetOrdemServico2(this ScenarioContext ctx) => ctx.Get<OrdemServicoDto>("OrdemServico2");

    public static void SetPagamento(this ScenarioContext ctx, PagamentoDto pagamento) => ctx.Set(pagamento, "Pagamento");
    public static PagamentoDto GetPagamento(this ScenarioContext ctx) => ctx.Get<PagamentoDto>("Pagamento");

    public static void SetOSFinal(this ScenarioContext ctx, OrdemServicoDto os) => ctx.Set(os, "OSFinal");
    public static OrdemServicoDto GetOSFinal(this ScenarioContext ctx) => ctx.Get<OrdemServicoDto>("OSFinal");

    public static void SetEstoqueList(this ScenarioContext ctx, List<EstoqueDto> estoques)
        => ctx.Set(estoques, "EstoqueList");
    public static List<EstoqueDto> GetEstoqueList(this ScenarioContext ctx)
        => ctx.Get<List<EstoqueDto>>("EstoqueList");

    public static void SetReservas(this ScenarioContext ctx, IEnumerable<ReservaDto> reservas)
        => ctx.Set(reservas, "Reservas");
    public static IEnumerable<ReservaDto> GetReservas(this ScenarioContext ctx)
        => ctx.Get<IEnumerable<ReservaDto>>("Reservas");

    public static void SetException(this ScenarioContext ctx, Exception ex) => ctx.Set(ex, "Exception");
    public static Exception? GetException(this ScenarioContext ctx)
        => ctx.TryGetValue<Exception>("Exception", out var ex) ? ex : null;

    public static void SetHttpResponse(this ScenarioContext ctx, HttpResponseMessage response)
        => ctx.Set(response, "HttpResponse");
}
