# 💳 PaymentContext API

API REST desenvolvida com **ASP.NET Core** seguindo os princípios de **Domain-Driven Design (DDD)** e **Modelagem de Domínios Ricos**, baseada no curso do [Balta.io](https://balta.io).

---

## 🏗️ Arquitetura

O projeto é dividido em 4 camadas:

```
PaymentContext/
├── PaymentContext.Shared        # Interfaces e classes base
├── PaymentContext.Domain        # Regras de negócio (DDD)
├── PaymentContext.Api           # API REST + Banco de Dados
└── PaymentContextTests          # Testes unitários
```

### Shared
Contém as abstrações base utilizadas por toda a solução: `Entity`, `ICommand`, `ICommandResult` e `IHandler`.

### Domain
Coração da aplicação, onde vivem as regras de negócio:
- **Entities**: `Student`, `Subscription`, `Payment`, `BoletoPayment`, `CreditCardPayment`, `PaypalPayment`
- **Value Objects**: `Name`, `Document`, `Email`, `Address`
- **Commands**: `CreateBoletoSubscriptionCommand`, `CreateCreditCardSubscriptionCommand`, `CreatePaypalSubscriptionCommand`
- **Handlers**: `SubscriptionHandler`
- **Repositories**: `IStudentRepository`
- **Services**: `IEmailService`

### Api
Camada de apresentação e infraestrutura:
- Controllers REST
- Repositório com Entity Framework Core + SQLite
- Serviço de e-mail
- Injeção de dependência

---

## 🚀 Tecnologias

- [.NET 8](https://dotnet.microsoft.com/)
- [ASP.NET Core Web API](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core 8](https://docs.microsoft.com/ef/core/)
- [SQLite](https://www.sqlite.org/)
- [Flunt](https://github.com/andrebaltieri/flunt) — Notificações e validações
- [Swagger / Swashbuckle](https://swagger.io/)

---

## 📋 Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio Code](https://code.visualstudio.com/)

---

## ▶️ Como rodar o projeto

**1. Clone o repositório:**
```bash
git clone https://github.com/Alef0814/PaymentContext.git
cd PaymentContext
```

**2. Entre na pasta da API:**
```bash
cd PaymentContext.Api
```

**3. Aplique as migrations:**
```bash
dotnet ef database update
```

**4. Rode a API:**
```bash
dotnet run
```

**5. Acesse o Swagger:**
```
http://localhost:5200/swagger
```

---

## 📡 Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/v1/subscriptions/boleto` | Criar assinatura via Boleto |

### Exemplo de requisição — Boleto

```json
{
  "firstName": "João",
  "lastName": "Silva",
  "document": "12345678901",
  "email": "joao@email.com",
  "barCode": "123456789",
  "boletoNumber": "BOL-001",
  "paymentNumber": "PAY-001",
  "paidDate": "2026-04-09T00:00:00",
  "expireDate": "2026-05-09T00:00:00",
  "total": 99.90,
  "totalPaid": 99.90,
  "payer": "João Silva",
  "payerDocument": "12345678901",
  "payerDocumentType": 1,
  "payerEmail": "joao@email.com",
  "street": "Rua das Flores",
  "number": "123",
  "neighborhood": "Centro",
  "city": "São Paulo",
  "state": "SP",
  "country": "BR",
  "zipCode": "01001000"
}
```

---

## 🧪 Testes

Para rodar os testes unitários:

```bash
cd PaymentContextTests
dotnet test
```

---

## 📚 Conceitos aplicados

- **Domain-Driven Design (DDD)**
- **Modelagem de Domínios Ricos**
- **Value Objects**
- **Fail Fast Validations**
- **Repository Pattern**
- **Command Pattern**
- **Injeção de Dependência**

---

## 👩‍💻 Autora

Desenvolvido durante o curso **Modelando Domínios Ricos** do [Balta.io](https://balta.io).
