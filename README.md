# ChangeFlow

**Change Request Management System**: a full-stack web app that takes a client's change request from submission through estimation, approval, delivery and invoicing.

Built during an internship.

## What it does

- **Clients & projects**: manage the companies served and the systems built for them.
- **Change requests (CRs)**: clients submit requests with priority, scope and description.
- **Role-based workflow**: each CR moves through statuses (Analysis → Estimation → Client Approval → Design → Development → Testing → Delivered → Completed), and each step can only be performed by the right role (Admin or Client).
- **Estimation**: estimated man-hours × hourly rate, approved by the client before work starts.
- **Comments & attachments**: every CR keeps its full conversation and files.
- **Invoicing**: invoices generated from approved CRs.
- **Dashboard**: overview of pending, in-progress and completed work.

## Tech stack

| Part | Folder | Stack |
|---|---|---|
| Backend | [`backend/`](backend/) | ASP.NET Core Web API (.NET 10), 3-layer architecture (API / BLL / DAL), Entity Framework Core, SQL Server, JWT authentication |
| Frontend | [`frontend/`](frontend/) | Angular 18 (standalone components, Signals), Tailwind CSS v4, ZardUI |

See [`frontend/ARCHITECTURE.md`](frontend/ARCHITECTURE.md) for the frontend's feature-based structure.

## Running locally

### 1. Backend

Secrets are **not** stored in the repo. Set them once with .NET user-secrets:

```bash
cd backend/ChangeX.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=...;User Id=...;Password=...;TrustServerCertificate=true;"
dotnet user-secrets set "AppSettings:Token" "<a long random string, at least 64 characters>"
dotnet run
```

On a server, use environment variables instead: `ConnectionStrings__DefaultConnection` and `AppSettings__Token`.

The API listens on `https://localhost:7275`.

### 2. Frontend

```bash
cd frontend
npm install
npm start
```

Open `http://localhost:4200/`. Calls to `/api` and `/attachments` are proxied to the backend (see `frontend/proxy.conf.json`).

## History

This repo combines the former `ChangeX-BackEnd` and `ChangeX-FrontEnd` repositories, with the full commit history of both. The code projects keep their original `ChangeX.*` names.
