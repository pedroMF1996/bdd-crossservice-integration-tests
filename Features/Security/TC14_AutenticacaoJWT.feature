# language: pt
Funcionalidade: TC14 - Autenticação JWT
  Como o sistema de segurança
  Eu preciso validar tokens JWT corretamente
  Para proteger os endpoints da API

  @High @Integration
  Cenário: Endpoint sem token deve retornar 401
    Quando eu acessar o endpoint de ordens sem token
    Então o status HTTP deve ser 401

  @High @Integration
  Cenário: Endpoint com token inválido deve retornar 401
    Quando eu acessar o endpoint de ordens com token inválido "token.invalido.aqui"
    Então o status HTTP deve ser 401

  @High @Integration
  Cenário: Endpoint com token válido deve retornar sucesso
    Quando eu acessar o endpoint de ordens com token válido
    Então o status HTTP deve ser 200 ou 204

  @High @Integration
  Cenário: Login com credenciais válidas deve retornar token
    Dado um usuário registrado com email "test.jwt@example.com" e senha "Test@123"
    Quando eu fizer login com email "test.jwt@example.com" e senha "Test@123"
    Então o status HTTP deve ser 200
    E a resposta deve conter um token

  @High @Integration
  Cenário: Login com credenciais inválidas deve retornar erro
    Quando eu fizer login com email "naoexiste@example.com" e senha "SenhaErrada123"
    Então o status HTTP deve ser 401 ou 400

  @Medium @Integration
  Cenário: Token expirado deve retornar 401
    Quando eu acessar o endpoint de ordens com token expirado
    Então o status HTTP deve ser 401
