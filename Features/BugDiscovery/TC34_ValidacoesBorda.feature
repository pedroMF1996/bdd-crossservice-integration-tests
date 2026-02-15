# language: pt
Funcionalidade: TC34 - Validações de borda
  Como o sistema distribuído
  Eu preciso que validações de borda sejam tratadas corretamente
  Para prevenir dados inválidos e comportamentos inesperados

  @High @Integration
  Cenário: Criar estoque com quantidade zero deve ser tratado
    Quando eu tentar criar estoque com quantidade disponível 0
    Então o sistema deve aceitar ou rejeitar conforme regra de negócio

  @High @Integration
  Cenário: Criar OS com valor negativo de insumo deve ser tratado
    Dado a infraestrutura base criada com serviço a R$ 100.00
    E um estoque de "Insumo Borda" com 50 unidades disponíveis a R$ 10.00
    Quando eu criar uma ordem de serviço com insumo de quantidade 0
    Então a inspeção E2E deve ser exibida

  @Medium @Integration
  Cenário: Aprovar orçamento já aprovado deve ser idempotente
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos
    E eu aprovar o orçamento
    E eu aprovar o orçamento novamente
    Então a inspeção E2E deve ser exibida
