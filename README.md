# ChangeFlow

A web app for managing change requests between a software company and its clients. A client submits a request, the team estimates it, the client approves, and the request goes through development and testing until it's delivered and invoiced.

I worked on this project during my internship.

## Features

- Manage clients, projects and users
- Submit and track change requests
- Status workflow with Admin and Client roles
- Effort estimation and client approval
- Comments and file attachments on each request
- Invoices
- Dashboard

## Built with

- **Backend:** ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT
- **Frontend:** Angular 18, Tailwind CSS

## How to run

### What you need

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v18 or newer)
- SQL Server (local or online)
- EF Core tools: `dotnet tool install --global dotnet-ef`

### 1. Clone the repo

```bash
git clone https://github.com/MohamedElzahid1/ChangeFlow.git
cd ChangeFlow
```

### 2. Set up the backend

Open `backend/ChangeX.API/appsettings.json` and fill in:

- `ConnectionStrings:DefaultConnection` – your SQL Server connection string
- `AppSettings:Token` – any random string of at least 64 characters (used to sign login tokens)

Don't commit these values.

Create the database:

```bash
cd backend
dotnet ef database update --project ChangeX.DAL --startup-project ChangeX.API
```

Run the API:

```bash
dotnet run --project ChangeX.API --launch-profile https
```

The API runs on https://localhost:7275

### 3. Run the frontend

In a new terminal:

```bash
cd frontend
npm install
npm start
```

Open http://localhost:4200 in your browser.

### 4. Log in

The first time the API runs, it creates an admin account:

- **Email:** admin@changeflow.com
- **Password:** Admin@123

Change this password after you log in (from the Users page). You can also pick your own by adding `SeedAdmin:Email` and `SeedAdmin:Password` to `appsettings.json` before the first run.
