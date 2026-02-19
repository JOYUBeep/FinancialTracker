# Financial Tracker - Clean Architecture Application

A comprehensive financial tracking application built with ASP.NET Core Blazor Server and following **Clean Architecture** principles.

## Features
- Clean architecture (Domain, Application, Infrastructure, Presentation layers)
- Repository Pattern with Unit of Work
- Double-entry bookkeeping
- Budget tracking and alerts
- Account and transaction management
- Financial reports and analytics
- Real-time UI updates
- Multi-currency support

## Quick Start

### Run
```bash
dotnet restore
dotnet run
```

Open https://localhost:5001

## Project Structure

**Domain/** - Core entities and business logic
**Application/** - Services, DTOs, and abstractions
**Infrastructure/** - Data access and repositories  
**Pages/** - Blazor components and pages
**Shared/** - Layout and navigation

## Key Features

- **Dashboard**: Net worth, transactions, accounts, budgets
- **Accounts**: Create and manage accounts with transaction history
- **Reports**: Financial analysis and budget tracking
- **Budget Alerts**: Real-time budget exceed notifications
- **Double-Entry**: Loan and debt accounting support

## Architecture Benefits

✅ Separation of Concerns
✅ Highly Testable
✅ Easy Database Migration
✅ Scalable Design
✅ Dependency Injection Ready

