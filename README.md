# Specimen Check-In API

A multi-tenant specimen check-in application built with **ASP.NET Core 8**, **Entity Framework Core**, **SQLite**, and **JWT Authentication**.

The application allows pathology labs to manage specimen manifests, receive specimens, flag discrepancies, and close manifests (even when there are open discrepancies).

---

## Technologies

- ASP.NET Core 8
- Entity Framework Core (Code First)
- SQLite
- JWT Authentication
- Swagger / OpenAPI

---

## Running the application

1. Clone the repository.
2. Apply the database migrations (or simply run the application; migrations are applied automatically on startup).
3. The application seeds sample data automatically.
4. Run the API.
5. Open Swagger and authenticate using one of the seeded users.

### Seeded users

| Username | Password | Lab |
|----------|----------|-----|
| user_a | 123456 | Lab A |
| user_b | 123456 | Lab B |
| user_c | 123456 | Lab C |

Each user belongs to a different laboratory, allowing tenant isolation to be tested easily.

---

# Design Decisions

## 1. Azure topology

I would deploy the solution using **Azure App Service** for the ASP.NET Core API and **Azure SQL Database** as the relational database. Authentication would continue using JWT tokens. Azure Key Vault would store secrets such as JWT signing keys and connection strings.

For larger deployments, Azure Blob Storage could be used for documents or specimen attachments, while Azure Functions and Azure Queue Storage (or Azure Service Bus) could process asynchronous operations such as notifications, audit events, or reconciliation jobs.

Typical request flow:

```
Client (Angular)
        │
        ▼
Azure App Service
        │
 JWT Authentication
        │
 Business Services
        │
 Entity Framework Core
        │
        ▼
 Azure SQL Database
```

---

## 2. Tenant isolation

Tenant isolation is enforced entirely on the server.

Each authenticated user belongs to a single laboratory (`LabId`), which is stored as a JWT claim. Every repository query receives the current `LabId` and filters data accordingly. For example, manifests are always queried using both the manifest identifier and the current laboratory identifier.

This prevents users from accessing or modifying data belonging to another tenant, even if they know another manifest's identifier.

---

## 3. HIPAA-aware handling

Patient information should be protected both in transit and at rest.

- Use HTTPS/TLS for all communications.
- Encrypt sensitive data at rest using Azure SQL encryption features.
- Store secrets and signing keys in Azure Key Vault.
- Avoid logging patient names or other protected health information.
- Use structured logging with sensitive fields redacted.
- Apply role-based authorization and least-privilege access.
- Maintain audit logs for access to patient-related operations.

These practices reduce the exposure of protected health information while supporting compliance with HIPAA security requirements.

---

## Notes

This project focuses on demonstrating:

- Multi-tenant architecture
- RESTful API design
- Entity Framework Core
- Clean layering (Controllers → Services → Repositories)
- JWT Authentication
- Idempotent specimen receiving

---

## Pending work

With some extra time, I would like to implement some missing features, such as:

- Discrepancy reconciliation
- Add an off-manifest bottle discrepancy
- Unit testing
