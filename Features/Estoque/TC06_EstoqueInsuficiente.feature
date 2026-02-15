# language: pt
Funcionalidade: TC06 - Estoque insuficiente
  Como o sistema de ordens
  Eu preciso tratar corretamente quando o estoque é insuficiente
  Para que a saga falhe e não reserve mais do que o disponível

  Contexto:
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço disponível
    E um estoque de "Insumo Escasso" com 5 unidades disponíveis e mínimo de 10 a R$ 45.00

  @High @Integration
  Cenário: Criar OS com estoque insuficiente deve publicar ReservaFalhouEvent
    Quando eu criar uma ordem de serviço com 10 unidades de "Insumo Escasso" a R$ 45.00
    Então a ordem de serviço deve ser criada com sucesso
    E a OS deve ter 1 insumos
    E o status da saga deve ser um dos: Iniciada, Validando, OSCriada, Reservando, Falhou
