# language: pt
Funcionalidade: TC29 - Bugs de produção multi-camada
  Como o sistema distribuído
  Eu preciso que cenários complexos de produção funcionem sem bugs
  Para garantir confiabilidade do sistema em ambiente real

  @Critical @Integration
  Cenário: OS com insumos deve gerar orçamento com valores corretos
    Dado a infraestrutura base criada com serviço a R$ 150.00
    E um estoque de "Insumo E2E" com 100 unidades disponíveis a R$ 50.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo E2E" a R$ 50.00
    Então a ordem de serviço deve ser criada com sucesso
    E o orçamento deve ser gerado automaticamente

  @Critical @Integration
  Cenário: Saga completa deve manter consistência estoque-ordens
    Dado a infraestrutura base criada com serviço a R$ 150.00
    E um estoque de "Insumo Saga E2E" com 100 unidades disponíveis a R$ 50.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo Saga E2E" a R$ 50.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E o estoque deve ter 3 unidades reservadas

  @Critical @Integration
  Cenário: Fluxo completo criar-aprovar-pagar deve funcionar sem erros
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Fluxo" com 50 unidades disponíveis a R$ 60.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Fluxo" a R$ 60.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então o pagamento deve ser criado com método PIX
    E a OS deve ter pagamento registrado
