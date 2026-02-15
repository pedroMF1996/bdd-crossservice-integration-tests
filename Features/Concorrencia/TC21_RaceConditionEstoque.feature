# language: pt
Funcionalidade: TC21 - Race Condition em Estoque
  Como o sistema de estoque
  Eu preciso prevenir overselling quando múltiplas OS disputam o mesmo estoque
  Para garantir atomicidade das reservas

  @Critical @Integration
  Cenário: Disputa de estoque entre duas OS simultâneas deve prevenir overselling
    Dado um cliente cadastrado com nome "Cliente Concorrência 1"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Concorrência" e valor de R$ 100.00
    E um estoque de "Insumo Disputa" com 5 unidades disponíveis e mínimo de 1 a R$ 30.00
    Quando eu criar duas OS pedindo 4 unidades cada e aprovar ambas simultaneamente
    Então ambas as sagas devem terminar
    E a quantidade reservada não deve exceder 5
    E pelo menos uma OS deve completar a saga

  @High @Integration
  Cenário: Criação concorrente de 3 OS deve isolar cada uma
    Dado um cliente cadastrado com nome "Cliente Paralelo"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Paralelo" e valor de R$ 200.00
    Quando eu criar 3 OS em paralelo sem insumos
    Então as 3 OS devem ter IDs únicos
    E todas devem pertencer ao mesmo cliente

  @High @Integration
  Cenário: Dupla aprovação de orçamento deve ser idempotente
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Dupla Aprovação" e valor de R$ 100.00
    E um estoque de "Insumo Dupla Aprovação" com 50 unidades disponíveis a R$ 25.00
    Quando eu criar uma ordem de serviço com 2 unidades de "Insumo Dupla Aprovação" a R$ 25.00
    E eu aprovar o orçamento
    E eu aguardar a saga completar
    E eu aprovar o orçamento novamente
    Então o estoque não deve ter reserva duplicada
