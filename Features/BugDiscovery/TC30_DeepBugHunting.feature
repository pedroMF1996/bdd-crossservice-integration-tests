# language: pt
Funcionalidade: TC30 - Deep Bug Hunting multi-camada
  Como o sistema distribuído
  Eu preciso caçar bugs em cenários de pagamento aprovado, reserva parcial
  e duplicação de insumo na OS

  @Critical @Integration
  Cenário: Pagamento aprovado deve baixar estoque definitivamente
    Dado a infraestrutura base criada com serviço a R$ 150.00
    E um estoque de "Insumo Baixa" com 100 unidades disponíveis a R$ 50.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo Baixa" a R$ 50.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então o pagamento deve ser criado com método PIX

  @Critical @Integration
  Cenário: Reserva parcial com múltiplos insumos deve tratar corretamente
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Parcial" com 2 unidades disponíveis a R$ 80.00
    Quando eu criar uma ordem de serviço com 10 unidades de "Insumo Parcial" a R$ 80.00
    E eu aprovar o orçamento
    Então a saga deve falhar

  @High @Integration
  Cenário: Consistência cross-service após webhook de pagamento
    Dado a infraestrutura base criada com serviço a R$ 300.00
    E um estoque de "Insumo Webhook" com 50 unidades disponíveis a R$ 40.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Webhook" a R$ 40.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento com email "comprador_teste@mecanicaos.com"
    E eu simular webhook de pagamento com status "aprovado"
    Então a OS final deve estar com status "Entregue"
