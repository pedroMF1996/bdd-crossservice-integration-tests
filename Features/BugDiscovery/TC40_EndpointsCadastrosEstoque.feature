# language: pt
Funcionalidade: TC40 - Endpoints de cadastros e estoque
  Como um operador do sistema
  Eu preciso que todos os endpoints REST funcionem corretamente
  Para garantir operações CRUD confiáveis

  @High @Integration
  Cenário: Criar e obter cliente deve retornar dados corretos
    Dado um cliente cadastrado com nome "Cliente Endpoint"
    Quando eu obter o cliente por ID
    Então o cliente deve ter nome "Cliente Endpoint"

  @High @Integration
  Cenário: Criar e obter serviço deve retornar dados corretos
    Dado um serviço disponível com nome "Serviço Endpoint" e valor de R$ 299.90
    Quando eu obter o serviço por ID
    Então o serviço deve ter valor R$ 299.90

  @High @Integration
  Cenário: Criar e obter estoque deve retornar dados corretos
    Dado um estoque de "Insumo Endpoint" com 40 unidades disponíveis a R$ 55.00
    Quando eu consultar o estoque por ID
    Então o estoque deve ter 40 unidades disponíveis e 0 reservadas

  @Medium @Integration
  Cenário: Validar cliente e veículo deve funcionar via REST
    Dado um cliente cadastrado com nome "Cliente Validação Endpoint"
    E um veículo cadastrado para o cliente
    Quando eu validar cliente e veículo via API
    Então a validação deve retornar verdadeiro
