# language: pt
Funcionalidade: TC05 - Serviço indisponível
  Como o sistema de ordens
  Eu preciso rejeitar criação de OS com serviço indisponível ou inexistente
  Para garantir que apenas serviços disponíveis sejam utilizados

  @High @Integration
  Cenário: Criar OS com serviço indisponível deve retornar erro
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço indisponível com nome "Serviço Indisponível" e valor de R$ 200.00
    Quando eu tentar criar a OS com o serviço indisponível
    Então a OS deve ser rejeitada

  @High @Integration
  Cenário: Criar OS com serviço inexistente deve retornar erro
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    Quando eu tentar criar uma OS com serviço inexistente
    Então a OS deve ser rejeitada
