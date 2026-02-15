# language: pt
Funcionalidade: TC19 - Validações síncronas REST
  Como o sistema de cadastros
  Eu preciso que as validações síncronas via REST funcionem corretamente
  Para garantir integridade dos dados antes da criação de OS

  @High @Integration
  Cenário: Validar cliente e veículo com dados válidos deve retornar sucesso
    Dado um cliente cadastrado com nome "Cliente Validação"
    E um veículo cadastrado para o cliente
    Quando eu validar cliente e veículo via API
    Então a validação deve retornar verdadeiro

  @High @Integration
  Cenário: Validar cliente e veículo com cliente inexistente deve retornar falso
    Quando eu validar cliente e veículo com IDs inexistentes
    Então a validação deve retornar falso

  @High @Integration
  Cenário: Obter serviço existente deve retornar dados corretos
    Dado um serviço disponível com nome "Serviço REST Test" e valor de R$ 350.00
    Quando eu obter o serviço por ID
    Então o serviço deve ter valor R$ 350.00

  @Medium @Integration
  Cenário: Obter cliente existente deve retornar dados corretos
    Dado um cliente cadastrado com nome "Cliente REST Test"
    Quando eu obter o cliente por ID
    Então o cliente deve ter nome "Cliente REST Test"
