# language: pt
Funcionalidade: TC16 - Reserva de múltiplos insumos
  Como o sistema de ordens
  Eu preciso reservar múltiplos insumos de uma OS
  Para que todos os insumos sejam reservados corretamente pela saga

  Contexto:
    Dado um cliente cadastrado com nome "Cliente Múltiplos Insumos"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Revisão Completa" e valor de R$ 500.00

  @Medium @Integration
  Cenário: Criar OS com múltiplos insumos deve reservar todos
    Dado um estoque de "Óleo 5W30" com 50 unidades disponíveis a R$ 45.00
    E um segundo estoque de "Filtro de Óleo" com 30 unidades disponíveis a R$ 35.00
    E um terceiro estoque de "Filtro de Ar" com 25 unidades disponíveis a R$ 55.00
    Quando eu criar uma ordem de serviço com 3 insumos
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E devem existir 3 reservas

  @Medium @Integration
  Cenário: Criar OS com um insumo insuficiente deve falhar toda reserva
    Dado um estoque de "Insumo Insuficiente" com 2 unidades disponíveis a R$ 80.00
    Quando eu criar uma ordem de serviço com 10 unidades de "Insumo Insuficiente" a R$ 80.00
    E eu aprovar o orçamento
    Então a saga deve falhar
    E o estoque não deve ter reservas
