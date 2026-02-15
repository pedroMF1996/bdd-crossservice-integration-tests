# language: pt
Funcionalidade: TC02 - Fluxo sem insumos
  Como um mecânico
  Eu quero criar uma ordem de serviço sem insumos
  Para completar o fluxo de diagnóstico sem reserva de estoque

  Contexto:
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço disponível com valor de R$ 80.00

  @Critical @Integration
  Cenário: Fluxo sem insumos deve completar sem reserva
    Quando eu criar uma ordem de serviço sem insumos com descrição "Diagnóstico computadorizado"
    Então a ordem de serviço deve ser criada com sucesso
    E a OS não deve ter insumos
    E o orçamento deve ser gerado automaticamente
    E o valor total do orçamento deve ser R$ 80.00
    Quando eu aprovar o orçamento
    Então o status da OS deve ser "Aprovada"
    Quando eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então o pagamento deve ser criado com método PIX
    E o status da OS deve ser "Paga"
    E a OS deve ter pagamento registrado
    E a inspeção E2E deve ser exibida
