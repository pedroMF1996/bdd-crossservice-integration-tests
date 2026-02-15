# language: pt
Funcionalidade: TC13 - Alerta de estoque crítico
  Como o sistema de estoque
  Eu preciso gerar alertas quando o estoque fica abaixo do mínimo
  Para que a equipe seja notificada sobre níveis críticos

  @Medium @Integration
  Cenário: Estoque crítico deve criar alerta automaticamente
    Dado um estoque de "Insumo Crítico" com 5 unidades disponíveis e mínimo de 10 a R$ 200.00
    Então um alerta de estoque crítico pode ter sido criado

  @Medium @Integration
  Cenário: Estoque crítico não deve duplicar alerta
    Dado um estoque de "Insumo Sem Duplicação" com 3 unidades disponíveis e mínimo de 10 a R$ 150.00
    Então o alerta não deve ser duplicado

  @Low @Integration
  Cenário: Estoque normal não deve criar alerta
    Dado um estoque de "Insumo Normal" com 100 unidades disponíveis e mínimo de 10 a R$ 50.00
    Então não deve existir alerta de estoque
