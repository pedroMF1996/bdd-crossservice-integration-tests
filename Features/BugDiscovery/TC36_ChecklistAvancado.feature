# language: pt
Funcionalidade: TC36 - Checklist avançado
  Como um inspetor
  Eu preciso que checklists avançados funcionem corretamente
  Para registrar inspeções detalhadas com medições e fotos

  @High @Integration
  Cenário: Checklist com medições deve persistir valores corretamente
    Dado um cliente cadastrado com nome "Cliente Checklist Avançado"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Inspeção Detalhada" e valor de R$ 400.00
    Quando eu criar uma OS e um checklist com medições
    Então o checklist deve ter itens com medições registradas

  @Medium @Integration
  Cenário: Checklist com múltiplas categorias deve calcular resultado geral
    Dado um cliente cadastrado com nome "Cliente Multi-Categoria"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Revisão Completa" e valor de R$ 500.00
    Quando eu criar uma OS e um checklist com múltiplas categorias
    Então o resultado geral deve refletir o pior status encontrado
