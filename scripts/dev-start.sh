#!/bin/bash

echo "🚀 Iniciando ambiente de desenvolvimento..."

echo "📦 Iniciando PostgreSQL e Azurite..."
docker-compose up -d

echo "⏳ Aguardando PostgreSQL..."
sleep 5

echo "🔄 Executando migrações..."
cd src/Api
dotnet ef database update
cd ../..

echo "✅ Ambiente pronto!"
echo "💡 Para testar mensageria:"
echo "   1. Execute a API: cd src/Api && dotnet run"
echo "   2. Execute o Worker: cd src/Worker && dotnet run"
echo "   3. Faça um POST para /orders"