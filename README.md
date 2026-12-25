# Clinic Mangment Api-1

ASP.NET Core Web API for a Clinic Management System built with Entity Framework Core, SQL Server, AutoMapper, Generic Repository pattern, and Swagger UI.

## Modules
- **Clinic Module**: Full CRUD + status update (`GET`, `GET by id`, `POST`, `PUT`, `PATCH /status`, `DELETE`) with automatic migration and JSON seeding (`DataSeeding/Files/clinics.json`).
- **Doctor Module**: Full CRUD (`GET`, `GET by id`, `POST`, `PUT`, `DELETE`) with `1:M` relationship to `Clinic` (`DeleteBehavior.Restrict`), string-stored `DoctorTitle` enum, unique `Email` and `Phone` indexes, and flattened `ClinicName` in responses.

## Run
```bash
dotnet run
```
Swagger UI is available in `Development` mode at `/swagger`.
