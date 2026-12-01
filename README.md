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

## Getting started

**Backend**

Add your database connection string and JWT key to `backend/ChangeX.API/appsettings.json` (don't commit them), then:

```bash
cd backend/ChangeX.API
dotnet run
```

**Frontend**

```bash
cd frontend
npm install
npm start
```

Then open http://localhost:4200
