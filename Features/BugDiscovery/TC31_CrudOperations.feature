# language: pt
Funcionalidade: TC31 - Operações CRUD
  Como o sistema distribuído
  Eu preciso que operações CRUD funcionem corretamente em todos os serviços
  Para garantir que endpoints de criação, atualização e consulta são confiáveis

  @High @Integration
  Cenário: Adicionar estoque deve incrementar quantidade disponível
    Dado um estoque de "Insumo CRUD" com 10 unidades disponíveis a R$ 25.00
    Quando eu adicionar 5 unidades ao estoque
    Então o estoque deve ter 15 unidades disponíveis

  @High @Integration
  Cenário: Atualizar cliente deve persistir dados
    Dado um cliente cadastrado com nome "Cliente CRUD Original"
    Quando eu atualizar o nome do cliente para "Cliente CRUD Atualizado"
    E eu obter o cliente por ID
    Então a inspeção E2E deve ser exibida

  @High @Integration
  Cenário: Consultar OS por cliente deve retornar resultados
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos
    Então a consulta por cliente deve incluir a OS criada

  @High @Integration
  Cenário: Criar e obter serviço deve retornar dados corretos
    Dado um serviço disponível com nome "Serviço CRUD Test" e valor de R$ 199.90
    Quando eu obter o serviço por ID
    Então o serviço deve ter valor R$ 199.90
