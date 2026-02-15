# language: pt
Funcionalidade: TC24 - Resiliência e edge cases
  Como o sistema de ordens
  Eu preciso tratar corretamente situações de borda e operações fora de ordem
  Para que o sistema seja resiliente e previsível

  @Critical @Integration
  Cenário: Iniciar pagamento em OS não aprovada deve ser tratado
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos
    E eu tentar iniciar o pagamento sem aprovar o orçamento
    Então a inspeção E2E deve ser exibida

  @High @Integration
  Cenário: Obter OS com ID inexistente deve retornar null ou exceção
    Quando eu consultar uma OS com ID inexistente
    Então a inspeção E2E deve ser exibida

  @High @Integration
  Cenário: Aprovar orçamento de OS inexistente deve retornar erro
    Quando eu aprovar o orçamento de uma OS inexistente
    Então deve lançar uma exceção

  @High @Integration
  Cenário: Criar OS com insumo de estoque inexistente deve reagir corretamente
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço com insumo de estoque inexistente
    Então a ordem de serviço deve ser criada com sucesso
    Quando eu aprovar o orçamento
    E eu aguardar a saga terminar
    Então a saga deve terminar
    E a inspeção E2E deve ser exibida

  @High @Integration
  Cenário: Pagamento duplo na mesma OS deve ser idempotente
    Dado a infraestrutura base criada com serviço a R$ 80.00
    Quando eu criar uma ordem de serviço sem insumos
    E eu aprovar o orçamento
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    E eu iniciar um segundo pagamento PIX
    Então a OS deve ter pagamento registrado

  @Medium @Integration
  Cenário: Criar OS com quantidade zero de insumo deve reagir corretamente
    Dado a infraestrutura base criada com serviço a R$ 50.00
    E um estoque de "Insumo Zero" com 100 unidades disponíveis a R$ 10.00
    Quando eu criar uma ordem de serviço com insumo de quantidade 0
    Então a inspeção E2E deve ser exibida

  @Medium @Integration
  Cenário: Consulta OS por status deve retornar apenas filtradas
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos
    E eu criar uma segunda OS e pagar
    Então as OS pagas devem ser retornadas no filtro por status
