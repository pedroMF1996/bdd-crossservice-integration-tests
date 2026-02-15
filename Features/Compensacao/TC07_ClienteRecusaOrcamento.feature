# language: pt
Funcionalidade: TC07 - Cliente recusa orçamento
  Como o sistema de compensação
  Eu preciso liberar as reservas de estoque quando o orçamento é recusado
  Para que o estoque volte a ficar disponível

  @High @Integration
  Cenário: Recusar orçamento deve liberar reservas de estoque
    Dado um cliente cadastrado com nome "Cliente Compensação"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Compensação" e valor de R$ 150.00
    E um estoque de "Insumo Compensação" com 100 unidades disponíveis a R$ 45.00
    Quando eu criar uma ordem de serviço com 5 unidades de "Insumo Compensação" a R$ 45.00
    E eu aguardar a saga completar
    E eu recusar o orçamento
    Então as reservas devem ser liberadas
    E o status da OS deve ser "Cancelada"
    E o estoque não deve ter reservas

  @High @Integration
  Cenário: Recusar orçamento deve publicar OrcamentoCanceladoEvent
    Dado um cliente cadastrado com nome "Cliente Compensação"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Compensação" e valor de R$ 150.00
    E um estoque de "Insumo Compensação" com 100 unidades disponíveis a R$ 45.00
    Quando eu criar uma ordem de serviço com 5 unidades de "Insumo Compensação" a R$ 45.00
    E eu aguardar a saga completar
    E eu recusar o orçamento
    Então o status da OS deve ser "Cancelada"
