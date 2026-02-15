# language: pt
Funcionalidade: TC42 - Soft Delete e consistência
  Como o sistema distribuído
  Eu preciso que soft delete funcione sem quebrar referências
  Para manter integridade histórica dos dados

  @High @Integration
  Cenário: Cliente soft-deleted não deve ser retornado em consultas ativas
    Dado um cliente cadastrado com nome "Cliente Soft Delete"
    Quando eu deletar o cliente (soft delete)
    Então o cliente não deve aparecer em consultas de clientes ativos

  @High @Integration
  Cenário: Serviço desativado não deve permitir criação de OS
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço indisponível com nome "Serviço Desativado" e valor de R$ 100.00
    Quando eu tentar criar a OS com o serviço indisponível
    Então a OS deve ser rejeitada

  @Medium @Integration
  Cenário: Estoque soft-deleted deve manter reservas existentes
    Dado a infraestrutura base criada com serviço a R$ 150.00
    E um estoque de "Insumo Soft Delete" com 50 unidades disponíveis a R$ 30.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Soft Delete" a R$ 30.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então as reservas devem ser criadas para a OS
