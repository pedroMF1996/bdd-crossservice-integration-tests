# language: pt
Funcionalidade: TC43 - Validações de domínio e edge cases
  Como o sistema de ordens
  Eu preciso que validações de domínio sejam aplicadas corretamente
  Para prevenir estados inválidos no banco de dados

  @High @Integration
  Cenário: OS com valores calculados deve ter orçamento consistente
    Dado a infraestrutura base criada com serviço a R$ 250.00
    E um estoque de "Peça Validação" com 100 unidades disponíveis a R$ 75.50
    Quando eu criar uma ordem de serviço com 2 unidades de "Peça Validação" a R$ 75.50
    Então o orçamento deve ser gerado automaticamente
    E a OS deve ter 1 insumos

  @Medium @Integration
  Cenário: Criar OS com descrição muito longa deve ser tratado
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos com descrição "Descrição muito longa para teste de validação de borda que verifica se o sistema trata corretamente strings grandes"
    Então a ordem de serviço deve ser criada com sucesso

  @Medium @Integration
  Cenário: Criar cliente com documento duplicado deve ser tratado
    Dado um cliente cadastrado
    Quando eu tentar criar outro cliente com mesmo documento
    Então a inspeção E2E deve ser exibida
