# language: pt
Funcionalidade: TC38 - Consultas e filtros
  Como um operador do sistema
  Eu preciso que consultas e filtros funcionem corretamente
  Para encontrar OS, clientes e estoques rapidamente

  @High @Integration
  Cenário: Consultar OS por cliente deve retornar resultados corretos
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos
    Então a consulta por cliente deve incluir a OS criada

  @High @Integration
  Cenário: Consultar estoque por ID deve retornar dados atualizados
    Dado um estoque de "Insumo Consulta" com 25 unidades disponíveis a R$ 35.00
    Quando eu consultar o estoque por ID
    Então o estoque deve ter 25 unidades disponíveis e 0 reservadas

  @Medium @Integration
  Cenário: Consultar OS por status filtrado deve excluir outros status
    Dado a infraestrutura base criada com serviço a R$ 100.00
    Quando eu criar uma ordem de serviço sem insumos
    E eu criar uma segunda OS e pagar
    Então as OS pagas devem ser retornadas no filtro por status
