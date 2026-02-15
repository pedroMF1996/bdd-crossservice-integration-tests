# language: pt
Funcionalidade: TC04 - Veículo inválido
  Como o sistema de ordens
  Eu preciso rejeitar criação de OS com veículo inválido
  Para garantir integridade referencial

  @High @Integration
  Cenário: Criar OS com veículo inexistente deve retornar erro
    Dado um cliente cadastrado
    E um serviço disponível com nome "Serviço Teste" e valor de R$ 100.00
    Quando eu tentar criar uma OS com veículo inexistente
    Então a OS deve ser rejeitada

  @High @Integration
  Cenário: Criar OS com veículo de outro cliente deve retornar erro
    Dado um cliente cadastrado com nome "Cliente 1"
    E um segundo cliente cadastrado com nome "Cliente 2" e veículo
    E um serviço disponível com nome "Serviço Teste" e valor de R$ 100.00
    Quando eu tentar criar uma OS para cliente 1 com veículo do cliente 2
    Então a OS deve ser rejeitada
