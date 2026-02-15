# language: pt
Funcionalidade: TC44 - Unique Index com Soft Delete e recriação
  Como o sistema distribuído
  Eu preciso que índices únicos funcionem corretamente com soft delete
  Para permitir recriação de registros após exclusão lógica

  @High @Integration
  Cenário: Recriar cliente após soft delete com mesmo documento deve funcionar
    Dado um cliente cadastrado com nome "Cliente Recriação"
    Quando eu deletar o cliente (soft delete)
    E eu criar um novo cliente com mesmo documento
    Então o novo cliente deve ter ID diferente do anterior

  @High @Integration
  Cenário: Recriar serviço após soft delete com mesmo nome deve funcionar
    Dado um serviço disponível com nome "Serviço Recriação" e valor de R$ 100.00
    Quando eu desativar o serviço
    E eu criar um novo serviço com mesmo nome e valor R$ 120.00
    Então o novo serviço deve existir com o valor atualizado

  @Medium @Integration
  Cenário: Múltiplas exclusões e recriações devem manter integridade
    Dado um estoque de "Insumo Recriação" com 10 unidades disponíveis a R$ 25.00
    Quando eu deletar e recriar o estoque 3 vezes
    Então o estoque final deve estar acessível com dados corretos
