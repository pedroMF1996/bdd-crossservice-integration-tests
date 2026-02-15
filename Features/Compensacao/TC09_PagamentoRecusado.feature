# language: pt
Funcionalidade: TC09 - Pagamento recusado
  Como o sistema de ordens
  Eu preciso tratar pagamentos rejeitados via webhook
  Para que a OS reflita o status correto do pagamento

  @High @Integration
  Cenário: Pagamento rejeitado deve marcar pagamento como recusado
    Dado um cliente cadastrado com nome "Cliente Pagamento Recusado"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Pagamento" e valor de R$ 500.00
    E um estoque de "Insumo Pagamento" com 50 unidades disponíveis a R$ 100.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Pagamento" a R$ 100.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento com email "comprador_teste@mecanicaos.com"
    E eu simular webhook de pagamento com status "rejeitado"
    Então o pagamento deve estar com status "Recusado"

  @Medium @Integration
  Cenário: Pagamento aprovado deve marcar OS como entregue
    Dado um cliente cadastrado com nome "Cliente Pagamento Aprovado"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Pagamento" e valor de R$ 500.00
    E um estoque de "Insumo Pagamento" com 50 unidades disponíveis a R$ 100.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Pagamento" a R$ 100.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento com email "comprador_teste@mecanicaos.com"
    E eu simular webhook de pagamento com status "aprovado"
    Então a OS final deve estar com status "Entregue"
    E o pagamento deve estar com status "Aprovado"
