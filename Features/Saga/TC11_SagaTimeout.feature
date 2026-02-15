# language: pt
Funcionalidade: TC11 - Saga timeout e processamento
  Como o sistema de ordens
  Eu preciso que a saga processe reservas corretamente
  Para garantir a consistência entre ms-ordens e ms-estoque

  @Medium @Integration
  Cenário: Saga completa deve processar reservas corretamente
    Dado um cliente cadastrado com nome "Cliente Saga"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Saga" e valor de R$ 250.00
    E um estoque de "Insumo Saga" com 50 unidades disponíveis a R$ 75.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Saga" a R$ 75.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E as reservas devem ser criadas para a OS
    E a inspeção E2E deve ser exibida

  @Medium @Integration
  Cenário: Saga deve falhar e compensar quando estoque é insuficiente
    Dado um cliente cadastrado com nome "Cliente Saga Falha"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Saga Falha" e valor de R$ 180.00
    E um estoque de "Insumo Saga Falha" com 2 unidades disponíveis a R$ 100.00
    Quando eu criar uma ordem de serviço com 10 unidades de "Insumo Saga Falha" a R$ 100.00
    E eu aprovar o orçamento
    Então a saga deve falhar
    E a inspeção E2E deve ser exibida
