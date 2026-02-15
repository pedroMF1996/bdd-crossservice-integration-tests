# language: pt
Funcionalidade: TC13 - Outbox Pattern
  Como o sistema de ordens
  Eu preciso que o padrão Outbox funcione corretamente
  Para garantir entrega confiável de eventos entre microserviços

  @Critical @Integration
  Cenário: Criar OS com insumos deve salvar mensagem no outbox
    Dado um cliente cadastrado com nome "Cliente Outbox"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Outbox" e valor de R$ 200.00
    E um estoque de "Insumo Outbox Test" com 100 unidades disponíveis a R$ 50.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Outbox Test" a R$ 50.00
    E eu aprovar o orçamento
    Então deve existir uma mensagem no outbox para a OS
    E a mensagem do outbox deve conter o tipo "OrdemServicoCriadaEvent"
    E a mensagem do outbox não deve ter sido processada

  @Critical @Integration
  Cenário: Criar OS sem insumos não deve criar mensagem no outbox
    Dado um cliente cadastrado com nome "Cliente Sem Insumo"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Simples" e valor de R$ 150.00
    Quando eu criar uma ordem de serviço sem insumos
    Então não deve existir mensagem no outbox para a OS

  @High @Integration
  Cenário: OutboxProcessor deve publicar mensagens pendentes
    Dado um cliente cadastrado com nome "Cliente Processamento"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Processamento" e valor de R$ 300.00
    E um estoque de "Insumo Processamento" com 50 unidades disponíveis a R$ 75.00
    Quando eu criar uma ordem de serviço com 1 unidades de "Insumo Processamento" a R$ 75.00
    E eu aprovar o orçamento
    Então o outbox processor deve processar a mensagem

  @High @Integration
  Cenário: Mensagem outbox deve conter CorrelationId
    Dado um cliente cadastrado com nome "Cliente CorrelationId"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço CorrelationId" e valor de R$ 250.00
    E um estoque de "Insumo CorrelationId" com 30 unidades disponíveis a R$ 80.00
    Quando eu criar a OS com CorrelationId "test-correlation-id-123"
    E eu aprovar o orçamento com CorrelationId
    Então a mensagem do outbox deve conter o CorrelationId

  @Critical @Integration
  Cenário: Atomicidade outbox - saga completa deve reservar estoque
    Dado um cliente cadastrado com nome "Cliente Atomicidade"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Atomicidade" e valor de R$ 180.00
    E um estoque de "Insumo Atomicidade" com 20 unidades disponíveis a R$ 45.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo Atomicidade" a R$ 45.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E o estoque deve ter 3 unidades reservadas
