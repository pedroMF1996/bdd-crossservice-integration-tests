# language: pt
Funcionalidade: TC32 - Consistência eventual e concorrência
  Como o sistema distribuído
  Eu preciso que a consistência eventual funcione sob carga concorrente
  Para garantir integridade dos dados em cenários reais

  @Critical @Integration
  Cenário: Múltiplas aprovações simultâneas devem manter consistência
    Dado a infraestrutura base criada com serviço a R$ 100.00
    E um estoque de "Insumo Concorrente" com 50 unidades disponíveis a R$ 20.00
    Quando eu criar duas OS pedindo 4 unidades cada e aprovar ambas simultaneamente
    Então ambas as sagas devem terminar
    E a quantidade reservada não deve exceder 50

  @High @Integration
  Cenário: Criar OS em paralelo deve gerar IDs únicos
    Dado um cliente cadastrado com nome "Cliente Paralelo"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço Paralelo" e valor de R$ 50.00
    Quando eu criar 3 OS em paralelo sem insumos
    Então as 3 OS devem ter IDs únicos
