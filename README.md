# Order System

Sistema de pedidos com mensageria usando Azurite (desenvolvimento) e Azure Service Bus (produção).

## Requisitos

### Desenvolvimento

- .NET 9.0 SDK
- Docker e Docker Compose
- Git

### Produção

- Azure Service Bus namespace
- PostgreSQL (Azure Database ou similar)

## Setup do Projeto

### Configuração inicial

```bash
# Execute o script de setup (Linux/macOS)
./scripts/dev-start.sh

# Ou manualmente:
docker-compose up -d
cd src/Api && dotnet ef database update && cd ../..
```

### Executar aplicação

#### Opção 1: Tudo no Docker

```bash
# Subir todos os containers
docker-compose up
```

#### Opção 2: Híbrido (Recomendado para desenvolvimento)

```bash
# Subir apenas serviços básicos (PostgreSQL + Azurite)
docker-compose up postgres azurite

# Terminal 1 - API
(cd src/Api ; dotnet run)

# Terminal 2 - Worker
(cd src/Worker ; dotnet run)

# Terminal 3 - Frontend
(cd src/Frontend ; npm run dev)
```

### Testar

#### Swagger UI (Recomendado)

Acesse http://localhost:5000/swagger para usar a interface gráfica da API.

#### Via curl

```bash
# Criar pedido
curl -X POST http://localhost:5000/orders \
  -H "Content-Type: application/json" \
  -d '{"cliente":"João","produto":"Notebook","valor":2500.00}'

# Listar pedidos
curl http://localhost:5000/orders
```

## Mensageria

### Desenvolvimento

- Usa fila em memória (AzuriteServiceBusProvider)
- Não requer configuração externa
- Mensagens processadas localmente

### Produção

- Usa Azure Service Bus real
- Configure `SERVICEBUS_CONNECTIONSTRING` no `.env`

```bash
# Copie o exemplo e configure
cp .env.production.example .env.production
# Edite com suas configurações reais

# Execute em produção
docker-compose -f docker-compose.prod.yml up
```

## Estrutura

- **API**: Endpoints REST para pedidos
- **Worker**: Processa mensagens de pedidos criados
- **Shared**: Modelos e abstrações compartilhadas
- **Messaging**: Abstração para Azurite/Azure Service Bus

## Configuração Automática

O sistema detecta automaticamente o ambiente:

- `Development`: AzuriteServiceBusProvider (em memória)
- `Production`: AzureServiceBusProvider (Azure Service Bus)
