# language: pt
Funcionalidade: TC10 - PIX processamento
  Como o sistema de pagamento
  Eu preciso processar pagamentos PIX corretamente
  Para que o status da OS reflita o estado real do pagamento

  @Medium @Integration
  Cenário: PIX deve processar pagamento corretamente
    Dado um cliente cadastrado com nome "Cliente PIX"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço PIX" e valor de R$ 300.00
    E um estoque de "Insumo PIX" com 30 unidades disponíveis a R$ 50.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo PIX" a R$ 50.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com" e método "PIX"
    Então o status da OS deve ser um dos: AguardandoPagamento, Paga, Cancelada
    E a OS deve ter pagamento registrado

  @Medium @Integration
  Cenário: PIX deve ter pagamento registrado
    Dado um cliente cadastrado com nome "Cliente PIX Reg"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço PIX Reg" e valor de R$ 300.00
    E um estoque de "Insumo PIX Reg" com 30 unidades disponíveis a R$ 50.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo PIX Reg" a R$ 50.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com" e método "PIX"
    Então a OS deve ter pagamento registrado
    E o status da OS deve ser um dos: AguardandoPagamento, Paga
