# language: pt
Funcionalidade: TC01 - Fluxo completo com insumos
  Como um mecânico
  Eu quero criar uma ordem de serviço com insumos
  Para que o fluxo completo (criação → saga → reserva) funcione corretamente

  Contexto:
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço disponível
    E um estoque de "Óleo 5W30" com 50 unidades disponíveis a R$ 45.00
    E um segundo estoque de "Filtro de Óleo" com 30 unidades disponíveis a R$ 35.00

  @Critical @Integration
  Cenário: Fluxo completo deve executar todas etapas com sucesso
    Quando eu criar uma ordem de serviço com 2 insumos
    Então a ordem de serviço deve ser criada com sucesso
    E a OS deve ter 2 insumos
    E o status da saga deve ser um dos: Iniciada, Validando, OSCriada, Reservando, Completa
    E a OS final deve ter clienteId, veiculoId e servicoId corretos
    E a inspeção E2E deve ser exibida
