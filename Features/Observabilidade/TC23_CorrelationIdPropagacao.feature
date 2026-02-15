# language: pt
Funcionalidade: TC23 - Propagação de CorrelationId
  Como o sistema de observabilidade
  Eu preciso que o X-Correlation-ID seja propagado em toda a cadeia
  Para permitir rastreamento de transações distribuídas

  @Critical @Integration
  Cenário: CorrelationId deve propagar do request até o outbox
    Dado um cliente cadastrado com nome "Cliente CorrelationId E2E"
    E um veículo cadastrado para o cliente
    E um serviço disponível com nome "Serviço CorrelationId" e valor de R$ 100.00
    E um estoque de "Insumo CorrelationId E2E" com 50 unidades disponíveis a R$ 30.00
    Quando eu criar a OS com CorrelationId customizado
    E eu aprovar o orçamento com CorrelationId
    Então a mensagem do outbox deve conter o CorrelationId

  @High @Integration
  Cenário: Response header deve conter o mesmo CorrelationId do request
    Quando eu enviar request com X-Correlation-ID customizado
    Então o response header deve conter o mesmo CorrelationId

  @High @Integration
  Cenário: Sem CorrelationId o sistema deve gerar automaticamente
    Quando eu enviar request sem X-Correlation-ID
    Então o response header deve conter um CorrelationId auto-gerado

  @Medium @Integration
  Cenário: Outbox processado deve conter timestamp e zero retries
    Dado a infraestrutura base criada com serviço a R$ 100.00
    E um estoque de "Insumo Outbox Health" com 50 unidades disponíveis a R$ 20.00
    Quando eu criar uma ordem de serviço com 1 unidades de "Insumo Outbox Health" a R$ 20.00
    E eu aprovar o orçamento
    Então o outbox processor deve processar a mensagem
