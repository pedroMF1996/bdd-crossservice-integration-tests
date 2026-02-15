# language: pt
Funcionalidade: TC08 - Orçamento expirado
  Como o sistema de ordens
  Eu preciso verificar o comportamento quando o orçamento existe mas ainda não foi respondido
  Para garantir que a OS mantém o status correto

  Contexto:
    Dado um cliente cadastrado
    E um veículo cadastrado para o cliente
    E um serviço disponível

  @High @Integration
  Cenário: Orçamento deve ser gerado e OS deve aguardar aprovação
    Quando eu criar uma ordem de serviço sem insumos
    Então o orçamento deve ser gerado automaticamente
    E o status da OS deve ser um dos: AguardandoAprovacao, OrcamentoExpirado
