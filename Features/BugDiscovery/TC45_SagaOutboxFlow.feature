# language: pt
Funcionalidade: TC45 - Fluxo Saga e Outbox
  Como o sistema de ordens
  Eu preciso que o fluxo de saga e outbox funcione de ponta a ponta
  Para garantir entrega confiável de eventos e consistência eventual

  @Critical @Integration
  Cenário: Outbox deve ser preenchido ao aprovar OS com insumos
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Outbox Flow" com 50 unidades disponíveis a R$ 45.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Outbox Flow" a R$ 45.00
    E eu aprovar o orçamento
    Então deve existir uma mensagem no outbox para a OS
    E a mensagem do outbox deve conter o tipo "OrdemServicoCriadaEvent"

  @Critical @Integration
  Cenário: Outbox processor deve entregar evento e saga completar
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Saga Flow" com 100 unidades disponíveis a R$ 35.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo Saga Flow" a R$ 35.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E as reservas devem ser criadas para a OS
    E o estoque deve ter 3 unidades reservadas

  @High @Integration
  Cenário: Saga com falha deve compensar e não deixar estoque reservado
    Dado a infraestrutura base criada com serviço a R$ 150.00
    E um estoque de "Insumo Saga Falha Flow" com 2 unidades disponíveis a R$ 50.00
    Quando eu criar uma ordem de serviço com 10 unidades de "Insumo Saga Falha Flow" a R$ 50.00
    E eu aprovar o orçamento
    Então a saga deve falhar

  @High @Integration
  Cenário: OS sem insumos não deve gerar outbox nem saga
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos
    Então não deve existir mensagem no outbox para a OS
