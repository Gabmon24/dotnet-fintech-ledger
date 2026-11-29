# 💳 Fintech Ledger & Double-Entry Accounting Engine (.NET 8)

[![Build & Test](https://github.com/Gabmon24/dotnet-fintech-ledger/actions/workflows/ci.yml/badge.svg)](https://github.com/Gabmon24/dotnet-fintech-ledger)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120.svg)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean%20%2F%20Onion-blue.svg)](https://blog.cleancoder.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

> **Motor transaccional y libro contable financiero de partida doble (Double-Entry Bookkeeping) construido con C# .NET 8, Clean Architecture, Entity Framework Core y claves de idempotencia para prevenir cobros duplicados.**

---

## 🎯 Reto de Negocio & Solución Técnica

En los sistemas financieros y pasarelas de pago, los errores de concurrencia y los reintentos de red provocan **cobros dobles** y **descuadres contables**.

Este proyecto resuelve estos problemas mediante:
1. **Partida Doble Estricta:** Cada transacción genera dos piernas contables equilibradas (`Débito` y `Crédito`). La suma total de débitos siempre es igual a la suma total de créditos.
2. **Claves de Idempotencia (`Idempotency-Key`):** Si una petición de pago se reintenta por inestabilidad de red, el motor reconoce la clave única y retorna el resultado existente sin debitar fondos dos veces.
3. **Invariantes de Dominio Protegidos:** El objeto de valor `Money` impide montos negativos y bloquea operaciones entre divisas diferentes (`CurrencyMismatchException`).

---

## 🏛️ Arquitectura del Sistema (Clean Architecture)

```mermaid
graph TD
    subgraph Presentation ["1. Capa de Presentación (Api)"]
        Controllers["Controllers (Accounts & Transactions)"]
        Middleware["Global Error Handling (ProblemDetails)"]
        Swagger["OpenAPI / Swagger UI"]
    end

    subgraph Application ["2. Capa de Aplicación (CQRS)"]
        Services["TransactionService"]
        DTOs["Request / Response DTOs"]
        Interfaces["IApplicationDbContext"]
    end

    subgraph Domain ["3. Capa de Dominio (Core)"]
        Account["Account (Aggregate Root)"]
        Transaction["Transaction Entity"]
        Ledger["LedgerEntry (Debit/Credit)"]
        Money["Money (Value Object)"]
    end

    subgraph Infrastructure ["4. Capa de Infraestructura"]
        EF["Entity Framework Core 8"]
        Postgres["PostgreSQL / In-Memory Db"]
    end

    Presentation --> Application
    Application --> Domain
    Infrastructure --> Application
    Infrastructure --> Domain
```

---

## 📂 Estructura de la Solución

```text
dotnet-fintech-ledger/
├── src/
│   ├── FintechLedger.Domain/          # Entidades puras, Value Objects, Enums y Excepciones
│   │   ├── Entities/                  # Account, Transaction, LedgerEntry
│   │   ├── ValueObjects/              # Money (inmutable, sobrecarga de operadores)
│   │   └── Exceptions/                # DomainException, InsufficientFundsException
│   ├── FintechLedger.Application/     # Casos de uso, interfaces, DTOs y TransactionService
│   ├── FintechLedger.Infrastructure/  # EF Core DbContext, mapeo Fluent API y PostgreSQL
│   └── FintechLedger.Api/             # ASP.NET Core 8 Web API, Controladores y Middleware
├── tests/
│   └── FintechLedger.UnitTests/       # Pruebas unitarias en xUnit (Dominio y Aplicación)
├── .github/workflows/ci.yml           # CI/CD automatizado con .NET 8 SDK
├── Dockerfile                         # Imagen multi-stage optimizada
├── docker-compose.yml                 # Orquestación de API + PostgreSQL
└── FintechLedger.sln                  # Solución de Visual Studio / .NET CLI
```

---

## 🚀 Inicio Rápido (Quickstart)

### Opción 1: Levantar con Docker Compose (API + PostgreSQL)

```bash
docker compose up --build
```
* La API y la documentación Swagger estarán disponibles en: `http://localhost:8080`

### Opción 2: Ejecución Local con .NET 8 SDK

```bash
# 1. Restaurar dependencias
dotnet restore

# 2. Ejecutar la suite de pruebas unitarias xUnit
dotnet test

# 3. Iniciar la Web API
dotnet run --project src/FintechLedger.Api/FintechLedger.Api.csproj
```

---

## 📡 Ejemplos de Uso de la API (cURL)

### 1. Crear una Cuenta Financiera
```bash
curl -X POST "http://localhost:8080/api/v1/accounts" \
     -H "Content-Type: application/json" \
     -d '{
       "accountNumber": "ACC-5001",
       "accountHolderName": "Gabriel Montiel",
       "currency": "USD",
       "initialBalance": 1000.00
     }'
```

### 2. Transferencia Atómica con Idempotencia
```bash
curl -X POST "http://localhost:8080/api/v1/transactions/transfer" \
     -H "Content-Type: application/json" \
     -d '{
       "idempotencyKey": "tx-payment-uuid-987654",
       "sourceAccountId": "b2e4f012-3456-4789-a012-3456789abcde",
       "targetAccountId": "c3f5a123-4567-4890-b123-4567890bcdef",
       "amount": 250.00,
       "currency": "USD",
       "description": "Pago de servicios de consultoria"
     }'
```

---

## 🧪 Pruebas Unitarias Automatizadas (xUnit)

La suite de pruebas en `FintechLedger.UnitTests` cubre:
- **Aritmética y divisas de `Money`:** Prevención de montos negativos y validación de divisas idénticas.
- **Invariantes de `Account`:** Imposibilidad de sobregiro y bloqueo de operaciones en cuentas congeladas.
- **Doble entrada contable:** Verificación de que cada transferencia genera exactamente 1 débito y 1 crédito por montos equivalentes.
- **Idempotencia:** Confirmación de que repetir una transacción con la misma clave no duplica el débito.

---

## 👨‍💻 Autor

**Gabriel Montiel Chamorro**  
*Desarrollador de Software Full-Stack (.NET, React, TypeScript, Python) | Licenciado en Informática (Tesis Meritoria 4.7/5.0 - Res. N.º 0072/2024) | Tecnólogo en Análisis y Desarrollo de Software (SENA ADSO)*  
📍 Montería, Córdoba, Colombia  
- **GitHub:** [@Gabmon24](https://github.com/Gabmon24)  
- **Email:** [Ximter2416@gmail.com](mailto:Ximter2416@gmail.com)  
- **LinkedIn:** [linkedin.com/in/gabriel-montielc](https://linkedin.com/in/gabriel-montielc)

---

## 📄 Licencia

Este proyecto está bajo la licencia **MIT** - consulta el archivo [LICENSE](LICENSE) para más detalles.
