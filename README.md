# Yağız Tedarik E-Commerce

Kahve ve kahve ürünlerinin satışına yönelik geliştirilmiş Full-Stack e-ticaret uygulaması.

InfoTech Akademi Yazılım Uzmanlığı Bitirme Projesi.

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- ASP.NET Core MVC
- Entity Framework Core
- PostgreSQL 17
- Docker
- ASP.NET Core Identity
- Bootstrap
- Tabler Admin Panel

## Architecture

- Generic Repository Pattern
- Dependency Injection
- RESTful API
- DTO and ViewModel
- Role-Based Authorization
- Bearer Token Authentication
- Cookie Authentication

## Project Structure

- YagizTedarik.Api
- YagizTedarik.MVC
- YagizTedarik.slnx
- docker-compose.yml
- README.md

## Customer Features

- User Registration and Login
- Product Listing and Filtering
- Shopping Cart
- Demo Checkout
- Order History

## Admin Features

- Admin Dashboard
- Product Management (CRUD)
- Category Management (CRUD)
- Order Management
- Role-Based Access Control

## Security

- ASP.NET Core Identity
- Role-Based Authorization
- User Secrets
- Environment Variables
- Protected API Endpoints
- Secure Database Configuration

## Database

The application uses PostgreSQL 17 running inside a Docker container.

Database name: YAGIZTEDARIK_DB

Database user: YAGIZ_TEDARIK

## Payment

The payment system is implemented for demonstration purposes only.

No real financial transactions are processed.

## Installation and Setup

### Requirements

- .NET 10 SDK
- Docker Desktop
- Git

### Step 1 - Clone the Repository

Clone the repository and open the root project directory.

### Step 2 - Configure Environment Variables

Create a `.env` file in the root directory:

```env
POSTGRES_PASSWORD=YOUR_DATABASE_PASSWORD
```

Replace YOUR_DATABASE_PASSWORD with your own secure password.

### Step 3 - Start PostgreSQL

```bash
docker compose up -d
```

### Step 4 - Configure User Secrets

```bash
dotnet user-secrets init --project YagizTedarik.Api
```

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=YAGIZTEDARIK_DB;Username=YAGIZ_TEDARIK;Password=YOUR_DATABASE_PASSWORD" --project YagizTedarik.Api
```

Use the same database password configured in the `.env` file.

### Step 5 - Restore Dependencies

```bash
dotnet restore
```

### Step 6 - Build the Solution

```bash
dotnet build
```

### Step 7 - Start the API

```bash
dotnet run --project YagizTedarik.Api
```

### Step 8 - Start the MVC Application

Open a separate terminal:

```bash
dotnet run --project YagizTedarik.MVC
```

Open the MVC application using the local URL displayed in the terminal.

## Security Notice

Never commit database passwords, sensitive credentials or `.env` files to the repository.

## Future Improvements

- Real Payment Gateway Integration
- Custom User Interface Design
- Real Product Catalog
- Inventory Management Improvements
- Production Deployment

## Developer

Ömer Murat Aydoğan

Full-Stack Software Developer

## Project Status

Educational Full-Stack E-Commerce Graduation Project.
