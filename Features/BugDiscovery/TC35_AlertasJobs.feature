# language: pt
Funcionalidade: TC35 - Alertas e Jobs
  Como o sistema de estoque
  Eu preciso que alertas e jobs funcionem corretamente
  Para manter a equipe informada sobre estoque crítico

  @Medium @Integration
  Cenário: Alerta de estoque crítico deve ser criado quando abaixo do mínimo
    Dado um estoque de "Insumo Alerta" com 3 unidades disponíveis e mínimo de 10 a R$ 50.00
    Então um alerta de estoque crítico pode ter sido criado

  @Medium @Integration
  Cenário: Consultar OS por status deve funcionar como filtro
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos
    E eu aprovar o orçamento
    E eu iniciar o pagamento PIX com email "comprador_teste@mecanicaos.com"
    Então a consulta por status "Paga" deve incluir a OS criada
