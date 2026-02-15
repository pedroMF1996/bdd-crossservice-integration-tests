# language: pt
Funcionalidade: TC18 - Webhook Mercado Pago
  Como o sistema de pagamento
  Eu preciso processar webhooks do Mercado Pago
  Para que o pagamento PIX seja criado via API real do sandbox

  Contexto:
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço disponível

  @High @Integration
  Cenário: Webhook pagamento deve criar pagamento PIX
    Quando eu criar uma ordem de serviço sem insumos
    E eu aprovar o orçamento
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então o pagamento deve ser criado com método PIX
    E a OS deve ter pagamento registrado
    E o status da OS deve ser "Paga"
