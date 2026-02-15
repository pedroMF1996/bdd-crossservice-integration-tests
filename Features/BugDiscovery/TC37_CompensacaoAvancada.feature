# language: pt
Funcionalidade: TC37 - Compensação avançada
  Como o sistema de ordens
  Eu preciso que compensações complexas funcionem corretamente
  Para garantir que falhas em cascata não deixem estado inconsistente

  @Critical @Integration
  Cenário: Falha de reserva em um insumo deve compensar todos os insumos já reservados
    Dado a infraestrutura base criada com serviço a R$ 300.00
    E um estoque de "Insumo Compensação Falha" com 1 unidades disponíveis a R$ 50.00
    Quando eu criar uma ordem de serviço com 5 unidades de "Insumo Compensação Falha" a R$ 50.00
    E eu aprovar o orçamento
    Então a saga deve falhar
    E o estoque não deve ter reservas

  @High @Integration
  Cenário: Cancelamento de OS deve liberar todas as reservas
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Cancelamento" com 50 unidades disponíveis a R$ 40.00
    Quando eu criar uma ordem de serviço com 5 unidades de "Insumo Cancelamento" a R$ 40.00
    E eu aguardar a saga completar
    E eu recusar o orçamento
    Então as reservas devem ser liberadas
