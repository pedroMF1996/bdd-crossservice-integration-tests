# language: pt
Funcionalidade: TC25 - Integridade cross-service
  Como o sistema distribuído
  Eu preciso que os dados sejam consistentes entre todos os microserviços
  Para garantir que referências cruzadas estejam sempre válidas

  @Critical @Integration
  Cenário: OS criada deve ter referências válidas em ms-cadastros
    Dado a infraestrutura base criada com serviço a R$ 150.00
    Quando eu criar uma ordem de serviço sem insumos
    Então a OS final deve ter clienteId, veiculoId e servicoId corretos

  @High @Integration
  Cenário: Reservas no ms-estoque devem corresponder aos insumos da OS
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Integridade" com 50 unidades disponíveis a R$ 30.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo Integridade" a R$ 30.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E as reservas devem ser criadas para a OS
    E o estoque deve ter 3 unidades reservadas
