# Clean Architecture CQRS User API

[![.NET](https://github.com/diegorondao/clean-architecture-cqrs-user-api/actions/workflows/dotnet.yml/badge.svg)](https://github.com/diegorondao/clean-architecture-cqrs-user-api/actions/workflows/dotnet.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET Version](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-green.svg)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
[![CQRS](https://img.shields.io/badge/Pattern-CQRS-orange.svg)](https://martinfowler.com/bliki/CQRS.html)

> **Clean Architecture CQRS User API** é uma implementação de referência de uma API RESTful moderna para gerenciamento de usuários, construída com Clean Architecture, CQRS e padrões de desenvolvimento robustos.

## 📋 Sobre o Projeto

O **Clean Architecture CQRS User API** é uma implementação de referência que demonstra como construir uma API escalável, testável e mantível seguindo os princípios da Clean Architecture e o padrão CQRS. O projeto serve como exemplo prático de boas práticas de desenvolvimento de software.

### 🎯 Diferenciais Técnicos

- **Clean Architecture**: Separação clara entre camadas de domínio, aplicação, infraestrutura e apresentação
- **CQRS (Command Query Responsibility Segregation)**: Separação entre operações de leitura e escrita
- **MediatR**: Implementação do padrão Mediator para desacoplamento
- **FluentValidation**: Validação robusta e desacoplada
- **DynamoDB**: Banco de dados NoSQL escalável da AWS
- **Testes Automatizados**: Cobertura completa com testes unitários e de integração

### 🏗️ Arquitetura do Projeto

O projeto segue os princípios da **Clean Architecture** com separação clara de responsabilidades:

```
┌─────────────────────────────────────────────────────────────┐
│                        API Layer                            │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │   Controllers   │  │   Middleware    │  │   Filters    │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                    Application Layer                        │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │    Commands     │  │     Queries     │  │  Validation  │ │
│  │    Handlers     │  │    Handlers     │  │              │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                      Domain Layer                           │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │    Entities     │  │  Value Objects  │  │  Interfaces  │ │
│  │   Exceptions    │  │                 │  │              │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                   Infrastructure Layer                      │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │   Repositories  │  │     Mappers     │  │   External   │ │
│  │                 │  │                 │  │   Services   │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

### 📁 Estrutura de Diretórios

```
src/
├── API/                    # Camada de apresentação
│   ├── Controllers/        # Controllers REST
│   └── Program.cs         # Configuração da aplicação
├── Application/           # Lógica de negócio
│   ├── Commands/          # Comandos CQRS (Create, Update, Delete)
│   ├── Queries/           # Queries CQRS (Read)
│   └── Validation/        # Validações FluentValidation
├── Domain/               # Entidades e regras de negócio
│   ├── Entities/         # Entidades de domínio
│   ├── ValueObjects/     # Objetos de valor
│   ├── Interfaces/       # Contratos de repositório
│   └── Exceptions/       # Exceções de domínio
└── Infrastructure/       # Implementações externas
    └── Repositories/     # Repositórios DynamoDB

tests/
├── Tests.Unit.Domain/           # Testes unitários do domínio
├── Tests.Unit.Infrastructure/   # Testes unitários da infraestrutura
└── Tests.Integration.Application/ # Testes de integração

infra/                   # Infraestrutura como código
├── dynamodb.tf         # Configuração DynamoDB
└── main.tf            # Configuração Terraform
```

## 🛠️ Tecnologias e Bibliotecas

### Backend
- **.NET 9.0** - Framework principal
- **ASP.NET Core** - Web framework
- **MediatR** - Implementação do padrão Mediator
- **FluentValidation** - Validação de dados
- **AutoMapper** - Mapeamento de objetos

### Banco de Dados
- **Amazon DynamoDB** - Banco de dados NoSQL
- **AWS SDK for .NET** - SDK oficial da AWS

### Testes
- **xUnit** - Framework de testes
- **Moq** - Framework de mocking
- **FluentAssertions** - Assertions expressivas

### Infraestrutura
- **Terraform** - Infraestrutura como código
- **Docker** - Containerização
- **LocalStack** - AWS local para desenvolvimento

## 🚀 Instalação e Setup

### Pré-requisitos

- .NET 9.0 SDK
- Docker e Docker Compose
- Terraform (opcional, para deploy)

### 1. Clone o repositório

```bash
git clone git@github.com:diegorondao/clean-architecture-cqrs-user-api.git
cd clean-architecture-cqrs-user-api
```

### 2. Instale as dependências

```bash
dotnet restore
```

### 3. Inicie os serviços de infraestrutura

```bash
docker-compose up -d
```

### 4. Execute a aplicação

```bash
dotnet run --project src/API
```

A API estará disponível em: `http://localhost:8080/v1`

### 5. Verifique a documentação

Acesse a documentação OpenAPI em: `http://localhost:8080/swagger`

## 📚 Endpoints da API

### Usuários

#### Listar Usuários
```http
GET /v1/users?company={company}
```

**Parâmetros:**
- `company` (query, obrigatório): ID da empresa

**Resposta:**
```json
[
  {
    "id": "user#f5db27a9-20c0-4c6a-8d92-b2a09a1a90a1",
    "name": "João Silva",
    "description": "Desenvolvedor Full Stack",
    "createdAt": "2023-01-01T00:00:00Z"
  }
]
```

#### Criar Usuário
```http
POST /v1/users
```

**Body:**
```json
{
  "company": "b62676be-a6f0-4bba-9ad2-e117826b6b36",
  "name": "João Silva",
  "description": "Desenvolvedor Full Stack"
}
```

#### Buscar Usuário por UUID
```http
GET /v1/users/{uuid}
```

**Parâmetros:**
- `uuid` (path, obrigatório): UUID do usuário

#### Atualizar Usuário
```http
PUT /v1/users/{uuid}
```

**Parâmetros:**
- `uuid` (path, obrigatório): UUID do usuário

**Body:**
```json
{
  "name": "João Silva Atualizado",
  "description": "Desenvolvedor Full Stack Sênior"
}
```

#### Excluir Usuário
```http
DELETE /v1/users/{uuid}
```

**Parâmetros:**
- `uuid` (path, obrigatório): UUID do usuário

## 🧪 Testes

### Executar todos os testes

```bash
dotnet test
```

### Executar testes específicos

```bash
# Testes unitários do domínio
dotnet test tests/Tests.Unit.Domain/

# Testes unitários da infraestrutura
dotnet test tests/Tests.Unit.Infrastructure/

# Testes de integração
dotnet test tests/Tests.Integration.Application/
```

### Cobertura de testes

```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Tipos de Testes Implementados

- **Testes Unitários**: Testam componentes isolados (entidades, value objects, repositórios)
- **Testes de Integração**: Testam a integração entre camadas (commands, queries, handlers)
- **Testes de Validação**: Garantem que as validações funcionam corretamente

## 📋 Padrões e Convenções

### Padrões de Código

- **Clean Architecture**: Separação clara entre camadas
- **CQRS**: Separação entre comandos (write) e queries (read)
- **Repository Pattern**: Abstração do acesso a dados
- **Mediator Pattern**: Desacoplamento entre componentes
- **FluentValidation**: Validação declarativa e extensível

### Estrutura de Commits

```
feat: adiciona funcionalidade de criação de usuário
fix: corrige validação de email
docs: atualiza documentação da API
test: adiciona testes para validação de usuário
refactor: refatora repositório de usuários
```

### Versionamento da API

- **Semantic Versioning**: MAJOR.MINOR.PATCH
- **Backward Compatibility**: Mantida entre versões minor
- **Deprecation Policy**: Avisos antecipados para breaking changes

## 🤝 Como Contribuir

### 1. Fork o projeto

### 2. Crie uma branch para sua feature

```bash
git checkout -b feature/nova-funcionalidade
```

### 3. Desenvolva sua feature

- Siga os padrões de código estabelecidos
- Adicione testes para novas funcionalidades
- Mantenha a cobertura de testes

### 4. Execute os testes

```bash
dotnet test
```

### 5. Commit suas mudanças

```bash
git commit -m "feat: adiciona nova funcionalidade"
```

### 6. Push para a branch

```bash
git push origin feature/nova-funcionalidade
```

### 7. Abra um Pull Request

- Descreva as mudanças realizadas
- Inclua testes se aplicável
- Atualize a documentação se necessário

## 📄 Licença

Este projeto está licenciado sob a Licença MIT - veja o arquivo [LICENSE](LICENSE) para detalhes.

## 👥 Contato

- **Autor**: Diego Rondão
- **LinkedIn**: [Diego Rondão](https://www.linkedin.com/in/diego-rondao/)
- **GitHub**: [@diegorondao](https://github.com/diegorondao)

## 🙏 Agradecimentos

- Clean Architecture por Uncle Bob
- CQRS por Greg Young
- Comunidade .NET
---

**Clean Architecture CQRS User API** - Implementação de referência com arquitetura limpa e padrões modernos 🚀

