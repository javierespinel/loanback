# Bank Loan System - Sistema de Gestión de Préstamos Bancarios

Sistema completo de gestión de préstamos bancarios desarrollado con .NET Core 8 y arquitectura limpia.

## 🏗️ Arquitectura

El proyecto sigue los principios de **Clean Architecture (Arquitectura Limpia)** con las siguientes capas:

### Capas del Sistema

1. **Domain** - Núcleo del negocio
   - Entidades (`User`, `Loan`)
   - Enumeraciones (`LoanStatus`, `UserRole`)
   - Interfaces de repositorios

2. **Application** - Lógica de aplicación
   - DTOs (Data Transfer Objects)
   - Servicios de aplicación
   - Validadores (FluentValidation)
   - Interfaces de servicios

3. **Infrastructure** - Implementaciones técnicas
   - DbContext (Entity Framework Core)
   - Repositorios concretos
   - Servicios de autenticación (JWT)
   - Unit of Work

4. **API** - Capa de presentación
   - Controllers REST
   - Middleware personalizado
   - Configuración de Swagger
   - Autenticación y Autorización

## 📋 Requisitos Previos

- **.NET 8.0 SDK** o superior
- **PostgreSQL 12+** (o configurar para usar InMemory/SQLite)
- **Visual Studio 2022** o **Visual Studio Code**
- **Postman** o similar (para probar la API)

## 🛠️ Configuración e Instalación

### 1. Clonar el Repositorio

```bash
git clone <repository-url>
cd BankLoanSystem
```

### 2. Configurar la Base de Datos

Editar `appsettings.json` en el proyecto API:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=bankloansystem;Username=postgres;Password=tu_password"
  }
}
```

**Alternativa**: Usar InMemory Database (para pruebas):

En `Program.cs`, reemplazar:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
```

Por:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("BankLoanSystemDb"));
```

### 3. Restaurar Paquetes

```bash
dotnet restore
```

### 4. Aplicar Migraciones

```bash
cd src/BankLoanSystem.API
dotnet ef database update
```

### 5. Ejecutar la Aplicación

```bash
dotnet run
```

La API estará disponible en:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000` o `https://localhost:5001`

## 🎯 Usuarios Predefinidos

El sistema incluye dos usuarios de prueba (seed data):

### Usuario Normal
- **Email**: `usuario@test.com`
- **Password**: `123`
- **Rol**: User
- **Puede**: Solicitar préstamos, ver sus propios préstamos

### Administrador
- **Email**: `admin@test.com`
- **Password**: `123`
- **Rol**: Admin
- **Puede**: Ver todos los préstamos, aprobar/rechazar solicitudes

## 📡 Endpoints de la API

### Autenticación

#### POST `/api/auth/login`
Iniciar sesión y obtener token JWT

**Request:**
```json
{
  "email": "usuario@test.com",
  "password": "123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "usuario@test.com",
  "fullName": "Usuario Test",
  "role": "User",
  "userId": "11111111-1111-1111-1111-111111111111"
}
```

### Préstamos

#### POST `/api/loans`
Crear nueva solicitud de préstamo (requiere autenticación)

**Headers:**
```
Authorization: Bearer {token}
```

**Request:**
```json
{
  "amount": 10000,
  "termMonths": 12
}
```

#### GET `/api/loans/my-loans`
Obtener préstamos del usuario autenticado

**Headers:**
```
Authorization: Bearer {token}
```

#### GET `/api/loans/{id}`
Obtener préstamo específico por ID

**Headers:**
```
Authorization: Bearer {token}
```

#### GET `/api/loans/pending`
Obtener préstamos pendientes (solo Admin)

**Headers:**
```
Authorization: Bearer {token}
```

#### PUT `/api/loans/{id}/process`
Aprobar o rechazar préstamo (solo Admin)

**Headers:**
```
Authorization: Bearer {token}
```

**Request:**
```json
{
  "approve": true,
  "rejectionReason": "Motivo de rechazo (opcional)"
}
```

#### GET `/api/loans`
Obtener todos los préstamos (solo Admin)

**Headers:**
```
Authorization: Bearer {token}
```

## 🧪 Ejecutar Tests

```bash
cd tests/BankLoanSystem.Tests
dotnet test
```

Los tests incluyen:
- ✅ Tests unitarios de servicios
- ✅ Tests de entidades del dominio
- ✅ Tests de cálculos de préstamos
- ✅ Tests de validación

## 📊 Estructura del Proyecto

```
BankLoanSystem/
├── src/
│   ├── BankLoanSystem.Domain/          # Capa de dominio
│   │   ├── Entities/                   # User, Loan
│   │   ├── Enums/                      # LoanStatus, UserRole
│   │   └── Interfaces/                 # IRepository, IUnitOfWork
│   ├── BankLoanSystem.Application/     # Capa de aplicación
│   │   ├── DTOs/                       # Data Transfer Objects
│   │   ├── Services/                   # LoanService
│   │   ├── Interfaces/                 # IAuthService, ILoanService
│   │   └── Validators/                 # FluentValidation
│   ├── BankLoanSystem.Infrastructure/  # Capa de infraestructura
│   │   ├── Data/                       # DbContext
│   │   ├── Repositories/               # Implementaciones
│   │   └── Services/                   # AuthService
│   └── BankLoanSystem.API/             # Capa de API
│       ├── Controllers/                # AuthController, LoansController
│       ├── Middleware/                 # ExceptionHandling
│       └── Program.cs                  # Configuración
├── tests/
│   └── BankLoanSystem.Tests/           # Tests unitarios
│       └── Unit/                       # LoanServiceTests, etc.
└── BankLoanSystem.sln                  # Solución
```

## 🎨 Patrones y Principios Aplicados

### Arquitectura y Diseño
- ✅ **Clean Architecture** - Separación de responsabilidades
- ✅ **SOLID Principles** - Código mantenible y escalable
- ✅ **Repository Pattern** - Abstracción de acceso a datos
- ✅ **Unit of Work** - Gestión de transacciones
- ✅ **Dependency Injection** - Inversión de control

### Buenas Prácticas
- ✅ **DTOs** - Separación de modelos de dominio y API
- ✅ **Async/Await** - Operaciones asíncronas
- ✅ **Logging** - Trazabilidad con Serilog
- ✅ **Validación** - FluentValidation
- ✅ **Caché** - Optimización de consultas
- ✅ **Exception Handling** - Middleware centralizado

## 📝 Respuestas a Parte Teórica

### 1. Optimización en Sistemas Financieros

**Estrategias implementadas:**

- **Concurrencia**: Uso de async/await y operaciones no bloqueantes
- **Caché**: MemoryCache para reducir consultas repetitivas a BD
- **Patrones de diseño**: 
  - Repository Pattern para abstracción
  - Unit of Work para transacciones atómicas
  - Dependency Injection para desacoplamiento
- **Escalabilidad**: 
  - Arquitectura limpia permite escalar por capas
  - Stateless API compatible con balanceo de carga
  - Caché distribuida fácil de implementar (Redis)

### 2. Seguridad en APIs Financieras

**Protecciones implementadas:**

- **Inyección SQL**: Entity Framework Core con queries parametrizadas
- **Autenticación**: JWT con expiración y validación robusta
- **Autorización**: Basada en roles (User/Admin)
- **Hash de contraseñas**: BCrypt con salt automático
- **CORS**: Configurado para permitir solo orígenes autorizados
- **Validación**: FluentValidation en todas las entradas
- **HTTPS**: Redireccionamiento forzado en producción

### 3. Transacciones en Sistemas Distribuidos

**Implementación:**

- **Unit of Work Pattern**: Garantiza atomicidad en operaciones
- **Transacciones explícitas**: BeginTransaction, Commit, Rollback
- **Manejo de errores**: Try-catch con rollback automático
- **Idempotencia**: IDs únicos (GUID) para prevenir duplicados
- **Logging**: Trazabilidad completa de operaciones

### 4. Pruebas Unitarias e Integración

**Implementadas:**

- **Framework**: xUnit como runner de tests
- **Mocking**: Moq para aislar dependencias
- **Assertions**: FluentAssertions para legibilidad
- **Cobertura**: Tests de servicios, entidades y lógica de negocio
- **Herramientas**: 
  - Visual Studio Test Explorer
  - dotnet test CLI
  - InMemory Database para tests de integración

### 5. Gestión de Estado en Front-end

**Recomendaciones para React:**

- **Estado global**: Context API o Redux para autenticación
- **Estado local**: useState/useReducer para formularios
- **Token JWT**: Almacenado en localStorage/sessionStorage
- **Interceptores**: Axios para agregar token automáticamente
- **Refresh token**: Renovación automática antes de expiración
- **Protected routes**: HOC o React Router guards
- **Validación**: Formik + Yup en cliente

## 🔧 Tecnologías Utilizadas

### Backend
- **.NET 8.0** - Framework principal
- **Entity Framework Core** - ORM
- **PostgreSQL** - Base de datos
- **JWT Bearer** - Autenticación
- **BCrypt.Net** - Hash de contraseñas
- **FluentValidation** - Validación de DTOs
- **Serilog** - Logging estructurado
- **Swagger/OpenAPI** - Documentación

### Testing
- **xUnit** - Framework de testing
- **Moq** - Mocking framework
- **FluentAssertions** - Assertions expresivas

