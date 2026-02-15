# language: pt
Funcionalidade: TC33 - Fluxo E2E completo com webhook
  Como o sistema de ordens
  Eu preciso que o fluxo E2E funcione completamente incluindo webhook
  Para garantir que o ciclo completo de vida da OS funcione

  @Critical @Integration
  Cenário: Fluxo completo com pagamento via webhook aprovado
    Dado a infraestrutura base criada com serviço a R$ 250.00
    E um estoque de "Insumo E2E Webhook" com 50 unidades disponíveis a R$ 45.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo E2E Webhook" a R$ 45.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento com email "comprador_teste@mecanicaos.com"
    E eu simular webhook de pagamento com status "aprovado"
    Então a OS final deve estar com status "Entregue"
    E o pagamento deve estar com status "Aprovado"

  @High @Integration
  Cenário: Fluxo completo com pagamento via webhook rejeitado
    Dado a infraestrutura base criada com serviço a R$ 250.00
    E um estoque de "Insumo E2E Rejeição" com 50 unidades disponíveis a R$ 45.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo E2E Rejeição" a R$ 45.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento com email "comprador_teste@mecanicaos.com"
    E eu simular webhook de pagamento com status "rejeitado"
    Então o pagamento deve estar com status "Recusado"
