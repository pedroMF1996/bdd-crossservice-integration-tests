# language: pt
Funcionalidade: TC20 - Job de pagamentos pendentes
  Como o sistema de ordens
  Eu preciso consultar OS por status de pagamento
  Para que jobs de processamento identifiquem pagamentos pendentes

  Contexto:
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço disponível

  @Medium @Integration
  Cenário: Consultar OS por status Paga deve retornar OS pagas
    Quando eu criar uma ordem de serviço sem insumos
    E eu aprovar o orçamento
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então a consulta por status "Paga" deve incluir a OS criada
