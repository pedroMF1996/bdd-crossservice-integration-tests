# language: pt
Funcionalidade: TC22 - Fluxos E2E completos multi-step
  Como um mecânico
  Eu preciso que o ciclo de vida completo de uma OS funcione end-to-end
  Para garantir integridade de dados entre todos os 3 microserviços

  @Critical @Integration
  Cenário: Fluxo completo criar-aprovar-saga-pagar deve manter consistência
    Dado um cliente cadastrado com nome "Cliente FluxoE2E"
    E um veículo cadastrado com marca "Honda" e modelo "Civic"
    E um serviço disponível com nome "Revisão 30.000km" e valor de R$ 350.00
    E um estoque de "Óleo 5W30 Full" com 40 unidades disponíveis a R$ 55.00
    E um segundo estoque de "Filtro Óleo Full" com 20 unidades disponíveis a R$ 38.00
    Quando eu criar uma ordem de serviço com 2 insumos
    Então a ordem de serviço deve ser criada com sucesso
    E a OS deve ter 2 insumos
    E o orçamento deve ser gerado automaticamente
    Quando eu aprovar o orçamento
    E eu aguardar a saga completar
    Então a saga deve completar com sucesso
    E devem existir 2 reservas
    Quando eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então o pagamento deve ser criado com método PIX
    E o status da OS deve ser "Paga"
    E a OS final deve ter clienteId, veiculoId e servicoId corretos
    E a inspeção E2E deve ser exibida

  @High @Integration
  Cenário: Múltiplas OS do mesmo cliente devem reservar estoque independente
    Dado um cliente cadastrado com nome "Cliente Multi-OS"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Multi" e valor de R$ 100.00
    E um estoque de "Insumo Compartilhado" com 20 unidades disponíveis a R$ 40.00
    Quando eu criar OS1 com 3 unidades e OS2 com 5 unidades do mesmo estoque
    E eu aprovar e aguardar saga de cada OS sequencialmente
    Então o estoque deve ter 8 unidades reservadas no total

  @High @Integration
  Cenário: Consistência do orçamento - valores devem bater com serviço + insumos
    Dado a infraestrutura base criada com serviço a R$ 250.00
    E um estoque de "Peça A" com 100 unidades disponíveis a R$ 75.50
    E um segundo estoque de "Peça B" com 100 unidades disponíveis a R$ 33.25
    E um terceiro estoque de "Peça C" com 100 unidades disponíveis a R$ 12.00
    Quando eu criar uma ordem de serviço com 3 insumos customizados
    Então o orçamento deve ter valor de serviço R$ 250.00
    E o orçamento deve ter valor de insumos R$ 262.75
    E o orçamento deve ter valor total R$ 512.75
    E a OS deve ter 3 insumos

  @Medium @Integration
  Cenário: OS com insumos recusada não deve reservar estoque
    Dado a infraestrutura base criada com serviço a R$ 100.00
    E um estoque de "Insumo Reversível" com 30 unidades disponíveis a R$ 20.00
    Quando eu criar uma ordem de serviço com 5 unidades de "Insumo Reversível" a R$ 20.00
    E eu recusar o orçamento
    Então não devem existir reservas para a OS
    E o status da OS deve ser "Cancelada"
