# language: pt
Funcionalidade: TC20 - Checklist de inspeção
  Como um inspetor
  Eu preciso criar checklists de inspeção para veículos
  Para registrar o estado de cada item inspecionado

  @High @Integration
  Cenário: Criar checklist com categorias e itens deve calcular resultado corretamente
    Dado um cliente cadastrado com nome "Cliente Checklist"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Revisão Completa" e valor de R$ 350.00
    Quando eu criar uma OS e um checklist com itens variados
    Então o checklist deve ter 5 itens no total
    E o checklist deve ter 2 itens OK, 2 atenção e 1 crítico
    E o status geral deve ser "Reprovado"

  @High @Integration
  Cenário: Buscar checklist por veículo deve retornar histórico ordenado
    Dado um cliente cadastrado com nome "Cliente Histórico"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Manutenção" e valor de R$ 200.00
    Quando eu criar 3 checklists em sequência para o veículo
    Então o histórico deve conter 3 registros ordenados por data decrescente

  @Medium @Integration
  Cenário: Obter problemas frequentes deve agregar por marca e modelo
    Quando eu criar múltiplos checklists com problemas recorrentes para "Volkswagen" "Gol"
    Então os problemas frequentes devem estar ordenados por frequência

  @Medium @Integration
  Cenário: Obter estatísticas deve contabilizar por status
    Quando eu criar checklists com diferentes resultados
    Então as estatísticas devem refletir a contagem correta por status
