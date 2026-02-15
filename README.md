# BDD CrossService - Testes de Integração

Projeto de testes BDD (Behavior-Driven Development) para validar a integração entre os microserviços do sistema MecânicaOS usando Reqnroll e Gherkin em português.

> **Nota:** O projeto foi renomeado de `BffCrossService` para `BddCrossService` para refletir corretamente sua natureza de testes BDD.

## 📋 Pré-requisitos

- **.NET 9.0 SDK** ou superior
- **Docker Desktop** (para rodar os microserviços e infraestrutura)
- **Git**
- **Windows** (PowerShell) — os comandos estão otimizados para Windows

## 🗂️ Estrutura de Repositórios

O projeto BDD CrossService depende de 3 microserviços que devem estar clonados **no mesmo nível** de diretório:

```
c:\Users\user\source\repos\
├── BDD CrossService\          # Este projeto (testes BDD)
├── ms-cadastros\              # Microserviço de Cadastros
├── ms-ordens\                 # Microserviço de Ordens
└── ms-estoque\                # Microserviço de Estoque
```

## 🚀 Setup Inicial

### 1. Clonar os repositórios

```powershell
# Navegar para o diretório base
cd c:\Users\user\source\repos

# Clonar o projeto de testes BDD
git clone <url-do-repo-bdd-crossservice> "BDD CrossService"

# Clonar os microserviços (ajuste as URLs conforme seu repositório)
git clone <url-do-repo-ms-cadastros> ms-cadastros
git clone <url-do-repo-ms-ordens> ms-ordens
git clone <url-do-repo-ms-estoque> ms-estoque
```

### 2. Verificar estrutura

```powershell
# Verificar que todos os repos estão no lugar certo
Get-ChildItem -Directory | Select-Object Name
```

Você deve ver: `BDD CrossService`, `ms-cadastros`, `ms-ordens`, `ms-estoque`

### 3. Build do projeto de testes

```powershell
cd "BDD CrossService"
dotnet restore
dotnet build
```

## 🐳 Executar os Testes de Integração

### Passo 1: Subir a infraestrutura com Docker Compose

O `docker-compose.integration.yml` sobe todos os serviços necessários:
- PostgreSQL (cadastros_db, ordens_db, estoque_db)
- MongoDB (ordens, estoque)
- RabbitMQ (mensageria)
- ms-cadastros-api (porta 5001)
- ms-ordens-api (porta 5002)
- ms-estoque-api (porta 5003)

```powershell
# Subir todos os containers
docker-compose -f docker-compose.integration.yml up -d --build
```

**Aguarde ~30 segundos** para os serviços inicializarem completamente.

### Passo 2: Executar os testes

```powershell
# Rodar todos os 121 testes BDD
dotnet test --logger "console;verbosity=normal"
```

**Tempo de execução:** ~1 minuto

### Passo 3: Derrubar a infraestrutura

```powershell
# Parar e remover todos os containers
docker-compose -f docker-compose.integration.yml down
```

## 📊 Estrutura do Projeto

```
BDD CrossService/
├── Features/                    # Arquivos .feature em Gherkin (pt-BR)
│   ├── BugDiscovery/           # Cenários de descoberta de bugs
│   ├── Checklist/              # Cenários de checklist de inspeção
│   ├── EdgeCases/              # Casos de borda e resiliência
│   ├── Estoque/                # Cenários de gestão de estoque
│   ├── Integridade/            # Cenários de integridade referencial
│   ├── Mensageria/             # Cenários de RabbitMQ e eventos
│   ├── Observabilidade/        # Cenários de CorrelationId
│   ├── Pagamento/              # Cenários de pagamento PIX
│   ├── Saga/                   # Cenários de Saga e Outbox Pattern
│   ├── Security/               # Cenários de autenticação JWT
│   └── Validacoes/             # Cenários de validações de negócio
├── StepDefinitions/            # Implementação dos steps em C#
├── Clients/                    # Clientes HTTP para os microserviços
├── Hooks/                      # Hooks do Reqnroll (setup/teardown)
├── Builders/                   # Builders para DTOs de teste
├── Common/                     # Utilitários (JWT, AsyncHelper)
├── Contracts/                  # DTOs compartilhados
├── reqnroll.json              # Configuração do Reqnroll (pt-BR)
└── docker-compose.integration.yml
```

## 🧪 Cenários de Teste

O projeto contém **121 cenários BDD** organizados em:

- **43 feature files** cobrindo:
  - Fluxo completo de ordens de serviço (criação → aprovação → pagamento)
  - Reserva de estoque e saga distribuída
  - Outbox Pattern e mensageria RabbitMQ
  - Autenticação JWT e autorização por roles
  - Validações de negócio e edge cases
  - Compensação de sagas em caso de falha
  - Soft delete e recriação de entidades
  - Alertas de estoque crítico
  - CorrelationId e observabilidade

## 🔧 Comandos Úteis

### Listar todos os testes sem executar

```powershell
dotnet test --list-tests
```

### Executar apenas testes de uma categoria

```powershell
# Executar apenas testes críticos
dotnet test --filter "Category=Critical"

# Executar apenas testes de segurança
dotnet test --filter "FullyQualifiedName~Security"
```

### Ver logs detalhados

```powershell
dotnet test --logger "console;verbosity=detailed"
```

### Build com verbosidade detalhada

```powershell
dotnet build -v d
```

## 🐛 Troubleshooting

### Erro: "Serviços não ficaram disponíveis em 60s"

**Causa:** Os containers Docker não subiram corretamente.

**Solução:**
```powershell
# Verificar status dos containers
docker ps

# Ver logs de um container específico
docker logs integration-ms-cadastros
docker logs integration-ms-ordens
docker logs integration-ms-estoque

# Reiniciar os containers
docker-compose -f docker-compose.integration.yml down
docker-compose -f docker-compose.integration.yml up -d --build
```

### Erro: "unable to prepare context: path not found"

**Causa:** Os microserviços não estão clonados nos locais corretos.

**Solução:** Verifique que `ms-cadastros`, `ms-ordens` e `ms-estoque` estão no diretório pai (`c:\Users\user\source\repos\`).

### Erro de build: "The type or namespace name 'Reqnroll' could not be found"

**Solução:**
```powershell
dotnet restore
dotnet clean
dotnet build
```

### Testes falhando com timeout

**Causa:** Sagas assíncronas podem demorar até 30s para completar.

**Solução:** Isso é esperado para cenários que aguardam processamento assíncrono (Outbox, Saga, Alertas).

## 📝 Configuração

### reqnroll.json

Configura o Reqnroll para usar português:

```json
{
  "language": {
    "feature": "pt-BR"
  }
}
```

### appsettings.Test.json (opcional)

Você pode criar este arquivo para sobrescrever URLs dos serviços:

```json
{
  "Services": {
    "MsCadastros": { "BaseUrl": "http://localhost:5001" },
    "MsOrdens": { "BaseUrl": "http://localhost:5002" },
    "MsEstoque": { "BaseUrl": "http://localhost:5003" }
  },
  "RabbitMQ": {
    "Host": "localhost",
    "Port": "5672",
    "User": "guest",
    "Password": "guest"
  }
}
```

## 🔐 Autenticação

Os testes usam JWT gerado automaticamente pelo `JwtTokenGenerator` com:
- **Issuer:** ms-cadastros
- **Audience:** mecanicaos
- **Role padrão:** Admin
- **Expiração:** 120 minutos

A chave JWT está hardcoded para testes: `ChaveSecretaMuitoSeguraParaJWTMecanicaOS2024!@#$%`

## 📦 Dependências Principais

- **Reqnroll 3.3.3** — Framework BDD
- **Reqnroll.xUnit 3.3.0** — Adapter xUnit
- **FluentAssertions 6.12.0** — Assertions fluentes
- **MassTransit 8.2.0** — Cliente RabbitMQ
- **xUnit 2.9.0** — Test runner

## 🎯 Resultado Esperado

Ao executar `dotnet test`, você deve ver:

```
Execução de Teste Bem-sucedida.
Total de testes: 121
     Aprovados: 121
Tempo total: ~1 minuto
```

## 🤝 Contribuindo

1. Crie uma branch de feature: `git checkout -b feature/nova-funcionalidade`
2. Adicione seus cenários `.feature` em `Features/`
3. Implemente os step definitions em `StepDefinitions/`
4. Execute os testes: `dotnet test`
5. Commit suas mudanças
6. Abra um Pull Request

## 📄 Licença

Este projeto está licenciado sob a Licença MIT - veja o arquivo [LICENSE](LICENSE) para detalhes.

