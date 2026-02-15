# language: pt
Funcionalidade: TC41 - Ciclo de vida completo da OS
  Como o sistema de ordens
  Eu preciso que o ciclo de vida completo da OS funcione corretamente
  Para garantir todas as transições de status

  @Critical @Integration
  Cenário: OS deve transicionar por todos os status no fluxo feliz
    Dado a infraestrutura base criada com serviço a R$ 200.00
    E um estoque de "Insumo Ciclo" com 50 unidades disponíveis a R$ 40.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Ciclo" a R$ 40.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então o pagamento deve ser criado com método PIX
    E a OS deve ter pagamento registrado

  @High @Integration
  Cenário: OS cancelada deve manter dados históricos
    Dado a infraestrutura base criada com serviço a R$ 100.00
    E um estoque de "Insumo Cancelado" com 50 unidades disponíveis a R$ 25.00
    Quando eu criar uma ordem de serviço com 3 unidades de "Insumo Cancelado" a R$ 25.00
    E eu aguardar a saga completar
    E eu recusar o orçamento
    Então o status da OS deve ser "Cancelada"
    E as reservas devem ser liberadas

  @High @Integration
  Cenário: OS sem insumos deve ter ciclo de vida simplificado
    Dado a infraestrutura base criada com serviço a R$ 80.00
    Quando eu criar uma ordem de serviço sem insumos
    E eu aprovar o orçamento
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então o pagamento deve ser criado com método PIX
