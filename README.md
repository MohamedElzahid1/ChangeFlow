# ChangeX

Change Request Management System — full-stack monorepo.

| Folder | What it is | Stack |
|---|---|---|
| [`backend/`](backend/) | ChangeX API (`ChangeX.API`, `ChangeX.BLL`, `ChangeX.DAL`) | .NET / ASP.NET Core |
| [`frontend/`](frontend/) | Web client | Angular 18 |

## Running locally

**Backend**

```bash
cd backend
dotnet run --project ChangeX.API
```

The API listens on `https://localhost:7275`.

**Frontend**

```bash
cd frontend
npm install
npm start   # or: ng serve --proxy-config proxy.conf.json
```

Open `http://localhost:4200/`. Requests to `/api` and `/attachments` are proxied to the backend (see `frontend/proxy.conf.json`).

## History

This repo combines the former `ChangeX-BackEnd` and `ChangeX-FrontEnd` repositories. Every commit from both is kept, so `git log -- frontend/` and `git log -- backend/` show each side's original history.
