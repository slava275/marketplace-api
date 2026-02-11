# Layered Marketplace Web API — Step-by-Step Implementation

## Table of Contents
- [Overview](#overview)
- [Project Architecture](#project-architecture)
    - [Domain Model](#domain-model)
    - [Project Structure](#project-structure)
    - [Architecture Diagrams](#architecture-diagrams)
- [Step-by-Step Implementation](#step-by-step-implementation)
    - [Step 1: Data Layer](#step-1-data-layer)
    - [Step 2: Business Layer](#step-2-business-layer)
    - [Step 3: Web API Layer](#step-3-webapi-layer)
- [Working with Git Branches](#working-with-git-branches)
- [Setup and Getting Started](#setup-and-getting-started)
- [Testing and Validation](#testing-and-validation)
- [Common Issues and Solutions](#common-issues-and-solutions)
- [Deliverables and Evaluation](#deliverables-and-evaluation)

## Overview
- **Data Layer** (repositories, entities, EF Core)
- **Business Layer** (services, models, validation)
- **Web API Layer** (controllers, DI, API endpoints)
  
The project includes comprehensive unit and integration tests for each step.

## Project Architecture

### Domain Model

The application represents a trading market management system with the following main entities:

- **Customer** - buyer with personal data (name, surname, birth date) and discount
- **Product** - product with name, price and category
- **ProductCategory** - category for grouping products
- **Receipt** - purchase document linked to a customer
- **ReceiptDetail** - receipt line items with quantity and product price

### Project Structure

```
marketpl-tests-main/
├── Data/                          # Data Access Layer
│   ├── Entities/                  # Domain entities
│   ├── Repositories/              # Repository implementations
│   ├── Interfaces/                # Repository interfaces
│   ├── Data/                      # DbContext and UnitOfWork
│   ├── Migrations/                # EF Core migrations
│   ├── DataLayerClassDiagram.puml # Data layer architecture
│   └── DataEntitiesDiagram.puml   # Entity relationships
├── Business/                      # Business Logic Layer
│   ├── Services/                  # Business service implementations
│   ├── Interfaces/                # Service interfaces
│   ├── Models/                    # DTOs and business models
│   ├── Validation/                # Custom exceptions
│   ├── AutomapperProfile.cs       # Object mapping configuration
│   └── BusinessLayerClassDiagram.puml # Business layer architecture
├── WebApi/                        # Presentation Layer
│   ├── Controllers/               # API controllers
│   ├── Services/                  # Web API services
│   ├── Program.cs                 # Application startup
│   └── appsettings.json          # Configuration
├── Business.Tests/                # Business layer unit tests
├── Data.Tests/                    # Data layer unit tests
├── WebApi.Tests/                  # Integration tests
└── README.md                      # This file
```

### Architecture Diagrams

#### 1. Simplified Architecture Diagram
<img src="/images/ArchitectureSimple.png" alt="Simplified Architecture" width="400" height="600">

#### 2. Detailed Architecture diagram

Click the diagram for details.  
![Architecture](/images/Architecture.png)

#### 3. Data Entities Diagram
<img src="/images/DataEntitiesDiagram.png" alt="Data Entities Diagram" width="850" height="850">

#### 4. Business Models Diagram
<img src="/images/ModelsClassDiagram.png" alt="Business Models Diagram" width="600" height="700">

#### 5. Business Layer Class Diagram

Click the diagram for details   
![Business Layer Class Diagram](images/BusinessLayerClassDiagram.png)

### Layer Responsibilities

#### Data Layer (`Data/`)
- **Entities**: Domain models representing database tables
- **Repositories**: Data access abstraction layer with CRUD operations
- **UnitOfWork**: Transaction management and repository coordination
- **DbContext**: Entity Framework Core context configuration

#### Business Layer (`Business/`)
- **Services**: Business logic implementation and orchestration
- **Models**: Data Transfer Objects (DTOs) for API communication
- **Validation**: Business rules enforcement and custom exceptions
- **AutoMapper**: Object mapping between entities and DTOs

#### Web API Layer (`WebApi/`)
- **Controllers**: REST API endpoints and HTTP request handling
- **Dependency Injection**: Service registration and lifetime management
- **Configuration**: Application settings and startup logic
- **Documentation**: Swagger/OpenAPI integration
