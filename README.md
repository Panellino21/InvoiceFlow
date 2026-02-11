# 🧾 InvoiceFlow

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![Vue.js](https://img.shields.io/badge/Vue.js-3.x-4FC08D?style=flat-square&logo=vue.js)](https://vuejs.org/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](LICENSE)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?style=flat-square&logo=docker)](https://www.docker.com/)

> Sistema di fatturazione elettronica enterprise con workflow approvazione, generazione PDF e dashboard analytics

![Architecture](docs/images/architecture.png)

## 🎯 Panoramica

**InvoiceFlow** è un sistema completo per la gestione della fatturazione elettronica, progettato seguendo i principi della Clean Architecture e pattern CQRS. Offre funzionalità enterprise come workflow di approvazione multi-livello, generazione automatica PDF e analytics in tempo reale.

## ✨ Funzionalità

| Feature | Descrizione |
|---------|-------------|
| 📄 **Gestione Fatture** | Creazione, modifica ed eliminazione fatture con validazione XML |
| ✅ **Workflow Approvazione** | Flusso multi-livello con notifiche automatiche |
| 📊 **Dashboard Analytics** | Grafici real-time su fatturato, scadenze e trend |
| 📑 **Generazione PDF** | Export professionale con QuestPDF |
| 📧 **Notifiche Email** | Alerting automatico su eventi chiave |
| 🔐 **Autenticazione JWT** | Sicurezza enterprise con role-based access |

## 🏗️ Architettura

```
┌─────────────────────────────────────────────────────────────────┐
│                        Frontend (Vue.js 3)                       │
└─────────────────────────────────────────────────────────────────┘
                                 │
                                 ▼
┌─────────────────────────────────────────────────────────────────┐
│                      API Gateway (.NET 8)                        │
│                    ┌─────────────────────┐                       │
│                    │   Authentication    │                       │
│                    │   Rate Limiting     │                       │
│                    │   Request Logging   │                       │
│                    └─────────────────────┘                       │
└─────────────────────────────────────────────────────────────────┘
                                 │
         ┌───────────────────────┼───────────────────────┐
         ▼                       ▼                       ▼
┌─────────────────┐   ┌─────────────────┐   ┌─────────────────┐
│    Commands     │   │    Queries      │   │   Notifications │
│    (MediatR)    │   │   (MediatR)     │   │   (Background)  │
└─────────────────┘   └─────────────────┘   └─────────────────┘
         │                       │                       │
         └───────────────────────┼───────────────────────┘
                                 ▼
┌─────────────────────────────────────────────────────────────────┐
│                     Domain Layer                                 │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐              │
│  │  Entities   │  │   Values    │  │   Events    │              │
│  └─────────────┘  └─────────────┘  └─────────────┘              │
└─────────────────────────────────────────────────────────────────┘
                                 │
                                 ▼
┌─────────────────────────────────────────────────────────────────┐
│                 Infrastructure Layer                             │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐           │
│  │  SQL Server  │  │  Azure Blob  │  │    Email     │           │
│  │  (EF Core)   │  │   Storage    │  │   Service    │           │
│  └──────────────┘  └──────────────┘  └──────────────┘           │
└─────────────────────────────────────────────────────────────────┘
```

## 🛠️ Tech Stack

### Backend
- **.NET 8** - Framework principale
- **ASP.NET Core Web API** - REST API
- **MediatR** - CQRS pattern implementation
- **Entity Framework Core 8** - ORM
- **FluentValidation** - Validazione input
- **QuestPDF** - Generazione documenti PDF
- **Serilog** - Structured logging

### Frontend
- **Vue.js 3** - Framework UI con Composition API
- **TypeScript** - Type safety
- **Pinia** - State management
- **Vue Router** - Navigation
- **Chart.js** - Grafici analytics
- **Tailwind CSS** - Styling

### Infrastructure
- **SQL Server** - Database relazionale
- **Azure Blob Storage** - Storage documenti
- **Docker** - Containerizzazione
- **Docker Compose** - Orchestrazione locale

## 📁 Struttura Progetto

```
InvoiceFlow/
├── src/
│   ├── InvoiceFlow.API/              # ASP.NET Core Web API
│   │   ├── Controllers/              # API Controllers
│   │   ├── Middleware/               # Custom middleware
│   │   └── Program.cs                # Entry point
│   │
│   ├── InvoiceFlow.Application/      # Business logic (CQRS)
│   │   ├── Commands/                 # Command handlers
│   │   ├── Queries/                  # Query handlers
│   │   ├── DTOs/                     # Data transfer objects
│   │   └── Validators/               # FluentValidation
│   │
│   ├── InvoiceFlow.Domain/           # Domain entities
│   │   ├── Entities/                 # Domain models
│   │   ├── ValueObjects/             # Value objects
│   │   ├── Events/                   # Domain events
│   │   └── Interfaces/               # Repository contracts
│   │
│   ├── InvoiceFlow.Infrastructure/   # External concerns
│   │   ├── Persistence/              # EF Core DbContext
│   │   ├── Repositories/             # Repository implementations
│   │   ├── Services/                 # External services
│   │   └── Migrations/               # Database migrations
│   │
│   └── InvoiceFlow.Web/              # Vue.js Frontend
│       ├── src/
│       │   ├── components/           # Vue components
│       │   ├── views/                # Page views
│       │   ├── stores/               # Pinia stores
│       │   └── services/             # API services
│       └── package.json
│
├── tests/
│   ├── InvoiceFlow.UnitTests/        # Unit tests
│   └── InvoiceFlow.IntegrationTests/ # Integration tests
│
├── docs/                             # Documentation
├── docker-compose.yml                # Docker orchestration
├── Dockerfile                        # API Dockerfile
└── InvoiceFlow.sln                   # Solution file
```

## 🚀 Quick Start

### Prerequisiti

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [SQL Server](https://www.microsoft.com/sql-server) (o usa Docker)

### Avvio con Docker Compose

```bash
# Clona il repository
git clone https://github.com/Panellino21/InvoiceFlow.git
cd InvoiceFlow

# Avvia tutti i servizi
docker-compose up -d

# L'applicazione sarà disponibile su:
# - API: http://localhost:5000
# - Frontend: http://localhost:3000
# - SQL Server: localhost:1433
```

### Avvio Manuale

```bash
# Backend
cd src/InvoiceFlow.API
dotnet restore
dotnet run

# Frontend (in un altro terminale)
cd src/InvoiceFlow.Web
npm install
npm run dev
```

## 📋 API Endpoints

### Invoices

| Method | Endpoint | Descrizione |
|--------|----------|-------------|
| `GET` | `/api/invoices` | Lista fatture con paginazione |
| `GET` | `/api/invoices/{id}` | Dettaglio fattura |
| `POST` | `/api/invoices` | Crea nuova fattura |
| `PUT` | `/api/invoices/{id}` | Modifica fattura |
| `DELETE` | `/api/invoices/{id}` | Elimina fattura |
| `POST` | `/api/invoices/{id}/approve` | Approva fattura |
| `POST` | `/api/invoices/{id}/reject` | Rifiuta fattura |
| `GET` | `/api/invoices/{id}/pdf` | Download PDF |

### Analytics

| Method | Endpoint | Descrizione |
|--------|----------|-------------|
| `GET` | `/api/analytics/summary` | Riepilogo fatturato |
| `GET` | `/api/analytics/monthly` | Trend mensile |
| `GET` | `/api/analytics/by-status` | Distribuzione per stato |

## 🧪 Testing

```bash
# Esegui tutti i test
dotnet test

# Test con coverage
dotnet test --collect:"XPlat Code Coverage"

# Solo unit tests
dotnet test tests/InvoiceFlow.UnitTests

# Solo integration tests
dotnet test tests/InvoiceFlow.IntegrationTests
```

## 🔧 Configurazione

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=InvoiceFlow;Trusted_Connection=true;TrustServerCertificate=true"
  },
  "JwtSettings": {
    "Secret": "your-secret-key-here-min-32-chars",
    "Issuer": "InvoiceFlow",
    "Audience": "InvoiceFlow.Clients",
    "ExpirationInMinutes": 60
  },
  "EmailSettings": {
    "SmtpServer": "smtp.example.com",
    "Port": 587,
    "Username": "notifications@example.com",
    "FromEmail": "noreply@invoiceflow.com"
  },
  "AzureBlobStorage": {
    "ConnectionString": "your-azure-storage-connection-string",
    "ContainerName": "invoices"
  }
}
```

## 📊 Screenshots

### Dashboard
![Dashboard](docs/images/dashboard.png)

### Lista Fatture
![Invoices](docs/images/invoices.png)

### Dettaglio Fattura
![Invoice Detail](docs/images/invoice-detail.png)

## 🤝 Contributing

1. Fork il repository
2. Crea un branch (`git checkout -b feature/AmazingFeature`)
3. Commit le modifiche (`git commit -m 'Add AmazingFeature'`)
4. Push al branch (`git push origin feature/AmazingFeature`)
5. Apri una Pull Request

## 📄 License

Distribuito sotto licenza MIT. Vedi `LICENSE` per maggiori informazioni.

## 👤 Autore

**Davide Panella**
- GitHub: [@Panellino21](https://github.com/Panellino21)
- Email: dpanella04@gmail.com

---

⭐ Se questo progetto ti è utile, lascia una stella!
