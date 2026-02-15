# language: pt
Funcionalidade: TC17 - Expiração de reserva
  Como o sistema de estoque
  Eu preciso que as reservas existam após a saga completar
  Para garantir integridade do estoque reservado

  Contexto:
    Dado um cliente cadastrado com nome "Cliente Reserva"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Reserva" e valor de R$ 200.00
    E um estoque de "Insumo Reserva" com 20 unidades disponíveis a R$ 60.00

  @Low @Integration
  Cenário: Reserva ativa deve existir após saga completar
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo Reserva" a R$ 60.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E as reservas devem ser criadas para a OS
    E o estoque deve ter 3 unidades reservadas

  @Low @Integration
  Cenário: Reserva ativa deve manter status correto
    Quando eu criar uma ordem de serviço com 4 unidades de "Insumo Reserva" a R$ 60.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então as reservas devem estar ativas ou confirmadas
