# language: pt
Funcionalidade: TC39 - Integridade referencial
  Como o sistema distribuído
  Eu preciso que referências entre microserviços sejam sempre válidas
  Para prevenir dados órfãos e inconsistências

  @Critical @Integration
  Cenário: OS deve referenciar cliente, veículo e serviço existentes
    Dado a infraestrutura base criada com serviço a R$ 150.00
    Quando eu criar uma ordem de serviço sem insumos
    Então a OS final deve ter clienteId, veiculoId e servicoId corretos

  @High @Integration
  Cenário: Reserva deve referenciar estoque e OS existentes
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Referência" com 50 unidades disponíveis a R$ 30.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Referência" a R$ 30.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então as reservas devem ser criadas para a OS
    E o estoque deve ter 2 unidades reservadas

  @High @Integration
  Cenário: Criar OS com referências inválidas deve ser rejeitado
    Quando eu tentar criar uma OS com cliente inexistente
    Então deve lançar uma exceção
