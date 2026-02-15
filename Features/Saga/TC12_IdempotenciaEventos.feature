# language: pt
Funcionalidade: TC12 - Idempotência de eventos
  Como o sistema de ordens
  Eu preciso que cada chamada de criação gere uma nova OS
  Para garantir que não haja deduplicação indevida

  Contexto:
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço disponível

  @High @Integration
  Cenário: Duas criações de OS devem gerar IDs diferentes
    Quando eu criar uma ordem de serviço sem insumos
    Então a ordem de serviço deve ser criada com sucesso
    Quando eu criar uma segunda ordem de serviço sem insumos
    Então as duas ordens devem ter IDs diferentes
