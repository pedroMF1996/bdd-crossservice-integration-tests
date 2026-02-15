# language: pt
Funcionalidade: TC28 - Comunicação assíncrona entre microserviços
  Como o sistema de ordens
  Eu preciso que a comunicação via RabbitMQ funcione corretamente
  Para garantir entrega de eventos entre ms-ordens e ms-estoque

  @High @Integration
  Cenário: Criar OS com insumos deve disparar evento via outbox e RabbitMQ
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Messaging" com 50 unidades disponíveis a R$ 40.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo Messaging" a R$ 40.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E as reservas devem ser criadas para a OS

  @High @Integration
  Cenário: Saga com falha deve propagar evento de compensação
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Messaging Falha" com 2 unidades disponíveis a R$ 40.00
    Quando eu criar uma ordem de serviço com 10 unidades de "Insumo Messaging Falha" a R$ 40.00
    E eu aprovar o orçamento
    Então a saga deve falhar
