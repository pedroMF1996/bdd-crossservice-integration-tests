# language: pt
Funcionalidade: TC03 - Cliente inexistente
  Como o sistema de ordens
  Eu preciso rejeitar criação de OS com cliente inexistente
  Para garantir integridade referencial

  @High @Integration
  Cenário: Criar OS com cliente inexistente deve retornar erro
    Quando eu tentar criar uma OS com cliente inexistente
    Então deve lançar uma exceção
