PedidoManager API
Solução desenvolvida para o desafio técnico de gerenciamento e cálculo de impostos de produtos de um pedido, integrando fluxos entre sistemas externos. 

🚀 Tecnologias e Bibliotecas

Framework: .NET 8 


Banco de Dados: Entity Framework Core (In-Memory) 


Logging: Serilog


Validação: FluentValidation (Auto-validation) 


Testes Unitários: xUnit, NSubstitute, Bogus e FluentAssertions


Testes de Integração: WebApplicationFactory (Testcontainers preparado)

🏗️ Arquitetura
A aplicação foi estruturada em camadas para garantir a separação de responsabilidades e facilitar a manutenção: 


PedidoManager.API: Orquestração da aplicação, Controllers, Middlewares e configurações de DI. 


PedidoManager.Application: Regras de aplicação, DTOs, Serviços e Validadores. 


PedidoManager.Domain: Core do negócio, Entidades, Enums e Interfaces (SOLID). 


PedidoManager.Data: Camada de persistência e repositórios. 

⚙️ Regras de Imposto e Feature Flag
O sistema suporta dois modelos de cálculo de imposto, selecionáveis via Feature Flag no appsettings.json: 


Cálculo em Vigor: Aplica 30% sobre o valor total dos itens. 


Reforma Tributária: Aplica 20% sobre o valor total dos itens. 

Configuração no appsettings.json:

JSON

"FeatureManagement": {
  "UsarReformaTributaria": true
}
🧪 Testes Automatizados
A solução foca em garantir a qualidade através de:


Testes Unitários: Validação de regras de negócio e cálculo de impostos. 


Testes de Integração: Validação do fluxo completo da API (Controller ao Banco). 

Para executar os testes:

Bash

dotnet test
📖 Instruções de Execução

Requisitos: Possuir o SDK do .NET 8 instalado. 

Execução:

Bash

dotnet run --project src/PedidoManager.API

Swagger: Com a API rodando, acesse https://localhost:7196/swagger (ou a porta configurada) para testar os endpoints.