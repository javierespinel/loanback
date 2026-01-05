# Instrucciones de Ejecución - Bank Loan System

### 1. Instalar PostgreSQL
- Descargar e instalar PostgreSQL desde https://www.postgresql.org/download/
- Durante la instalación, configurar:
  - Usuario: `postgres`
  - Password: `postgres` (o la que prefieras)
  - Puerto: `5432`

### 2. Crear la Base de Datos
```sql
-- Abrir pgAdmin o psql
CREATE DATABASE bankloansystem;
```

### 3. Configurar Connection String
Editar `src/BankLoanSystem.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=bankloansystem;Username=postgres;Password=TU_PASSWORD_AQUI"
  }
}
```

### 4. Aplicar Migraciones
```bash
cd src/BankLoanSystem.API
dotnet ef database update
```

### 5. Ejecutar
```bash
dotnet run
```

---

## Opción 2: Ejecutar con InMemory Database (Rápido para Pruebas)

### 1. Modificar Program.cs
Abrir `src/BankLoanSystem.API/Program.cs` y reemplazar la línea:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
```

Por:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("BankLoanSystemDb"));
```

### 2. Agregar Paquete NuGet
```bash
cd src/BankLoanSystem.API
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.0
```

### 3. Ejecutar
```bash
dotnet run
```

---

## Abrir en Visual Studio

### 1. Abrir Solución
- Abrir Visual Studio 2022
- File → Open → Project/Solution
- Seleccionar `BankLoanSystem.sln`

### 2. Configurar Startup Project
- Click derecho en `BankLoanSystem.API` → Set as Startup Project

### 3. Ejecutar
- Presionar F5 o click en el botón Play (IIS Express o BankLoanSystem.API)

---

## Probar la API

### 1. Swagger UI
Navegar a: `http://localhost:5000` o `https://localhost:5001`

Verás la documentación interactiva de Swagger.

### 2. Usuarios de Prueba

#### Usuario Normal:
- Email: `usuario@test.com`
- Password: `123`

#### Administrador:
- Email: `admin@test.com`
- Password: `123`

### 3. Flujo de Prueba

#### Paso 1: Login
POST `/api/auth/login`
```json
{
  "email": "usuario@test.com",
  "password": "123"
}
```

Respuesta:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "usuario@test.com",
  "fullName": "Usuario Test",
  "role": "User",
  "userId": "11111111-1111-1111-1111-111111111111"
}
```

#### Paso 2: Autorizar en Swagger
- Click en el botón "Authorize" en la parte superior
- Ingresar: `Bearer {tu_token_aqui}`
- Click "Authorize"

#### Paso 3: Crear Préstamo
POST `/api/loans`
```json
{
  "amount": 15000,
  "termMonths": 24
}
```

#### Paso 4: Ver Mis Préstamos
GET `/api/loans/my-loans`

#### Paso 5: Login como Admin
POST `/api/auth/login`
```json
{
  "email": "admin@test.com",
  "password": "123"
}
```

#### Paso 6: Ver Préstamos Pendientes (Admin)
GET `/api/loans/pending`

#### Paso 7: Aprobar/Rechazar Préstamo (Admin)
PUT `/api/loans/{loan-id}/process`
```json
{
  "approve": true
}
```

O para rechazar:
```json
{
  "approve": false,
  "rejectionReason": "Ingresos insuficientes"
}
```

---

## Ejecutar Tests

```bash
cd tests/BankLoanSystem.Tests
dotnet test
```

O desde Visual Studio:
- Test → Run All Tests

---

## Estructura de URLs

- Swagger UI: `http://localhost:5000`
- API Base: `http://localhost:5000/api`


---

### Error: "The type initializer for 'Npgsql.NpgsqlConnection' threw an exception"
```bash
dotnet add package System.Runtime.CompilerServices.Unsafe --version 6.0.0
```

### Error: "Port 5000 already in use"
Editar `src/BankLoanSystem.API/Properties/launchSettings.json` y cambiar los puertos.

### Ver Logs
Los logs se guardan en: `src/BankLoanSystem.API/logs/`




