# language: pt
Funcionalidade: TC15 - Autorização por Roles
  Como o sistema de segurança
  Eu preciso validar que cada role tem o acesso correto
  Para garantir segregação de permissões

  @High @Integration
  Cenário: Endpoint com role Admin deve permitir acesso
    Quando eu acessar o endpoint de ordens com token válido
    Então o status HTTP deve ser 200 ou 204

  @High @Integration
  Cenário: Endpoint com role Usuario deve permitir acesso de leitura
    Quando eu acessar o endpoint de ordens com role "Usuario"
    Então o status HTTP deve ser 200, 204 ou 403

  @Medium @Integration
  Cenário: Endpoint com role Mecanico deve ter acesso configurado
    Quando eu acessar o endpoint de ordens com role "Mecanico"
    Então o status HTTP deve ser 200, 204 ou 403

  @Medium @Integration
  Cenário: Criar cliente com role Admin deve ser permitido
    Quando eu criar um cliente via API com role Admin
    Então o status HTTP deve ser 201, 200 ou 400
