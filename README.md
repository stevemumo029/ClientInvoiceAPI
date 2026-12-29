# Client & Invoice Management REST API

A lightweight, enterprise-ready RESTful backend API built with **ASP.NET Core (.NET 10)** and **Microsoft SQL Server** for managing B2B client accounts and invoice lifecycles.

## Tech Stack
* **Framework:** C#, .NET 10, ASP.NET Core Minimal APIs
* **Database:** Microsoft SQL Server 2025 Developer Edition
* **Data Access:** Parameterized ADO.NET (`Microsoft.Data.SqlClient`)
* **API Documentation:** OpenAPI

## Project Architecture
* `Database/schema.sql` — Relational SQL schema with primary/foreign key constraints and seed data.
* `ClientInvoiceAPI/Models/` — Immutable C# `record` DTOs for requests and responses.
* `ClientInvoiceAPI/Data/` — Repository layer handling async SQL connections and parameterized queries.
* `ClientInvoiceAPI/Program.cs` — REST endpoints with input validation and HTTP status handling.

## API Endpoints
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/clients` | Retrieve all registered clients |
| `GET` | `/api/invoices` | Retrieve all invoices |
| `POST` | `/api/invoices` | Create a new pending invoice |
| `PUT` | `/api/invoices/{id}/pay` | Mark an existing invoice as `Paid` |

## Local Setup
1. Execute `Database/schema.sql` in SQL Server Management Studio (SSMS) to create `ClientInvoiceDB`.
2. Update `DefaultConnection` in `ClientInvoiceAPI/appsettings.json` with your SQL Server instance.
3. Run `dotnet run` inside the `ClientInvoiceAPI/` project folder.
