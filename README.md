# Hospital Management Services API

A REST API for managing hospital departments, doctors, patients and appointments, built as the capstone of the **.NET & MS SQL Server Volunteer Program**.

**Stack:** ASP.NET Core Web API (.NET 10) · Entity Framework Core 10 (code-first, migrations) · MS SQL Server · Swagger / OpenAPI

---

## Table of contents

1. [Features](#features)
2. [Architecture](#architecture)
3. [Data model (ERD)](#data-model-erd)
4. [Setup](#setup)
5. [API endpoints](#api-endpoints)
6. [Business rules](#applied-business-rules)
7. [Error format](#error-format)
8. [Seed data](#seed-data)
9. [Running the tests](#running-the-tests)
10. [Test list](#Test-list)

---

## Features

- Full CRUD for **Departments**, **Doctors** and **Patients**
- Appointment booking with business rules enforced (no double booking, working hours, no past bookings, status flow)
- Free-slot lookup per doctor per day
- Patient visit history and a daily summary report
- Filtering, searching and paging on list endpoints
- Soft delete on every table (`IsDeleted`) with global query filters
- `CreatedAt` / `UpdatedAt` maintained automatically
- Global exception handling that returns `ProblemDetails`
- Swagger UI and demo seed data

## Architecture

```
Controllers  →  Services (interfaces + implementations)  →  Data (HospitalDbContext)  →  SQL Server
```

- **Controllers** – HTTP only: routing, status codes, model binding.
- **Services** – business rules and queries, registered through dependency injection.
- **DTOs** – entities never leave the API; every endpoint takes and returns DTOs.
- **Exceptions** – `ConflictException` (409), `KeyNotFoundException` (404) and `ArgumentException` (400) are translated to `ProblemDetails` by `ApiExceptionHandler`.

```
├── HospitalApi.slnx
├── README.md
├── docs/
│   ├── erd.png
│   ├── architecture.png
│   ├── request-flow.png
│   └── HospitalApi.postman_collection.json
├── HospitalApi.Tests/          xUnit unit tests
└── HospitalApi/
    ├── Controllers/
    ├── Data/            HospitalDbContext, SeedingData
    ├── DTOs/
    ├── Exceptions/
    ├── Migrations/
    ├── Models/
    ├── Services/        + Interfaces/
    └── Program.cs
```

## Data model (ERD)

![Hospital ERD](docs/erd.png)

| Relationship | Cardinality | On delete |
|---|---|---|
| Department → Doctor | 1 : N | Restrict |
| Doctor → Appointment | 1 : N | Restrict |
| Patient → Appointment | 1 : N | Restrict |
| Appointment → Prescription (bonus) | 1 : N | Restrict |

- Every table has `Id`, `CreatedAt`, `UpdatedAt` and `IsDeleted` inherited from BaseEntity.
- `Patients.MRN` has a **unique index**.
- `Appointments` has an index on `(DoctorId, StartTime)` to speed up the overlap check.
- `AppointmentStatus` is stored as text: `Booked`, `CheckedIn`, `Completed`, `Cancelled`, `NoShow`.

## Setup

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Developer / Express / LocalDB) and optionally SSMS
- EF Core CLI (only needed for manual migration commands):
  `dotnet tool install --global dotnet-ef`

### Steps

1. **Clone the repository**

   ```bash
   git clone https://github.com/r1rxxm/hospital-api-rahaf.git
   cd hospital-api-rahaf
   ```

2. **Set the connection string.**
   Open `HospitalApi/appsettings.json` and edit `ConnectionStrings:HospitalConnection` to point at your SQL Server, for example:

   ```json
   "HospitalConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HospitalSystem;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

   Or override it without touching the file, using an environment variable:

   ```powershell
   $env:ConnectionStrings__HospitalConnection = "Server=.\SQLEXPRESS;Database=HospitalSystem;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

3. **Run the API** (one command: applies migrations, creates the database and loads the seed data)

   ```bash
   dotnet run --project HospitalApi --launch-profile https
   ```

   If it's preferred to apply migrations yourself:

   ```bash
   dotnet ef database update --project HospitalApi
   ```

4. **Open Swagger:** <https://localhost:7147/swagger> (or <http://localhost:5130/swagger>).
   Swagger is only enabled in the `Development` environment.

**Set the JWT signing key (once per machine it's never committed):**

```bash
dotnet user-secrets init --project HospitalApi
dotnet user-secrets set "Jwt:Key" "<any 32 random characters>" --project HospitalApi
```

## Run with Docker (optional)

```bash
cp .env.example .env        # then edit JWT_KEY (32+ chars) and the SQL password
docker compose up --build
```

Swagger: <http://localhost:8080/swagger>. SQL Server is exposed on `localhost,1434` (login `sa`). `docker compose down -v` removes the database volume.
## Authentication

The API uses JWT bearer tokens with three roles: **Admin**, **Receptionist** and **Doctor**.

1. `POST /api/auth/login` with a username and password returns a token.
2. Send it as `Authorization: Bearer <token>`. In Swagger, click **Authorize** and paste the token.
3. Wrong or missing token gives **401**. A valid token without the right role gives **403**.

Demo accounts (created only in the Development environment, for testing):

| Username | Password | Role |
|---|---|---|
| admin | Admin123 | Admin |
| reception | Reception123 | Receptionist |
| doctor | Doctor123 | Doctor |

| Area | Admin | Receptionist | Doctor |
|---|---|---|---|
| Create staff accounts | ✓ | | |
| Departments, doctors: read | ✓ | ✓ | ✓ |
| Departments, doctors: write | ✓ | | |
| Patients: read | ✓ | ✓ | ✓ |
| Patients: create / update | ✓ | ✓ | |
| Patients: delete | ✓ | | |
| Appointments: read, change status | ✓ | ✓ | ✓ |
| Appointments: book | ✓ | ✓ | |
| Prescriptions: read and write | ✓ | | ✓ |
| Daily report | ✓ | | |

## API endpoints

Base URL: `https://localhost:7147`

### Departments

| Method | Route | Purpose | Success |
|---|---|---|---|
| GET | `/api/departments` | List all departments | 200 |
| GET | `/api/departments/{id}` | Get one department | 200 / 404 |
| POST | `/api/departments` | Create a department | 201 |
| PUT | `/api/departments/{id}` | Update a department | 204 / 404 |
| DELETE | `/api/departments/{id}` | Soft-delete a department | 204 / 404 |

### Doctors

| Method | Route | Purpose | Success |
|---|---|---|---|
| GET | `/api/doctors?departmentId=&specialty=&page=&pageSize=` | List / filter doctors (paged) | 200 |
| GET | `/api/doctors/{id}` | Get one doctor | 200 / 404 |
| POST | `/api/doctors` | Create a doctor | 201 |
| PUT | `/api/doctors/{id}` | Update a doctor | 204 / 404 |
| DELETE | `/api/doctors/{id}` | Soft-delete a doctor | 204 / 404 |
| GET | `/api/doctors/{id}/slots?date=YYYY-MM-DD` | Free / booked 30-min slots for a day | 200 / 404 |

### Patients

| Method | Route | Purpose | Success |
|---|---|---|---|
| GET | `/api/patients?search=&page=&pageSize=` | Search by name or MRN (paged) | 200 |
| GET | `/api/patients/{id}` | Get one patient | 200 / 404 |
| POST | `/api/patients` | Register a patient (MRN must be unique) | 201 / 409 |
| PUT | `/api/patients/{id}` | Update a patient | 204 / 404 / 409 |
| DELETE | `/api/patients/{id}` | Soft-delete a patient | 204 / 404 |
| GET | `/api/patients/{id}/appointments` | A patient's visit history | 200 / 404 |

### Appointments

| Method | Route | Purpose | Success |
|---|---|---|---|
| POST | `/api/appointments` | Book a slot (rules enforced) | 201 / 400 / 404 / 409 |
| GET | `/api/appointments?doctorId=&patientId=&date=&page=&pageSize=` | List by doctor, patient or date (paged) | 200 |
| GET | `/api/appointments/{id}` | Get one appointment | 200 / 404 |
| PATCH | `/api/appointments/{id}/status` | Check in, complete, cancel, no-show | 204 / 400 / 404 / 409 |

### Prescriptions

| Method | Route | Purpose | Success |
|---|---|---|---|
| POST | `/api/appointments/{appointmentId}/prescriptions` | Write a prescription (visit must be CheckedIn or Completed) | 201 / 400 / 404 / 409 |
| GET | `/api/appointments/{appointmentId}/prescriptions` | Prescriptions of one appointment | 200 / 404 |
| GET | `/api/patients/{patientId}/prescriptions` | A patient's medication history | 200 / 404 |
| GET | `/api/prescriptions/{id}` | Get one prescription | 200 / 404 |
| PUT | `/api/prescriptions/{id}` | Correct medication or dosage | 204 / 400 / 404 |
| DELETE | `/api/prescriptions/{id}` | Soft-delete a prescription | 204 / 404 |

### Reports

| Method | Route | Purpose | Success |
|---|---|---|---|
| GET | `/api/reports/daily-summary?date=YYYY-MM-DD` | Appointment counts by department and status | 200 |

**Paging:** `page` starts at 1 (default 1); `pageSize` is 1–100 (default 10). Paged responses look like:

```json
{ "items": [], "page": 1, "pageSize": 10, "totalCount": 0, "totalPages": 0 }
```

### Example requests

Booking an appointment (use the clinic's `+03:00` offset):

```http
POST /api/appointments
Content-Type: application/json

{
  "doctorId": 1,
  "patientId": 1,
  "startTime": "2026-12-06T09:30:00+03:00"
}
```

Change an appointment's status:

```http
PATCH /api/appointments/1/status
Content-Type: application/json

{ "status": "CheckedIn" }
```

## Applied Business rules

| Rule | How it is enforced | Response |
|---|---|---|
| No double booking | A doctor cannot hold two overlapping `Booked`/`CheckedIn` appointments; check runs inside a serializable transaction | **409 Conflict** |
| Working hours only | Sunday–Thursday, 08:00–16:00, 30-minute slots | **400** |
| No past bookings | `StartTime` must be in the future | **400** |
| Valid status flow | `Booked → CheckedIn → Completed`, or `Booked → Cancelled / NoShow`; no going back | **409 Conflict** |
| Unique patients | `MRN` is unique | **409 Conflict** |
| Clear validation | DataAnnotations on every input DTO | **400** + `ProblemDetails` |

Clinic time is **UTC+3**.

## Error format

All errors use `application/problem+json`:

```json
{
  "status": 409,
  "title": "Conflict",
  "detail": "This doctor already has an appointment during that time.",
  "instance": "/api/appointments"
}
```

Unexpected errors return a generic 500 message; details are written to the log only.

## Seed data

On first run the database is seeded with demo data (it's safe to run repeatedly since it never duplicates):

- 4 departments (Cardiology, Neurology, Pediatrics, Radiology)
- 11 doctors across those departments
- 11 patients (MRN `DEMO-0001` … `DEMO-0011`)
- 11 upcoming appointments (next working day) and 6 historical ones for testing the daily report

## Running the tests
 
xUnit tests cover the business rules (booking rules, status flow and delete rules). They use an in-memory database, so SQL Server is not needed.
 
```bash
dotnet test
```
 
Or in Visual Studio: **Test → Run All Tests** (Test Explorer).

### Test list

27 test cases in 3 test classes (16 test methods; the `Theory` methods run once per data row). They run against an in-memory database, so no SQL Server is needed.

#### AppointmentServiceTests – booking rules (15 cases)

| Test | What it checks | Expected result |
|---|---|---|
| `CreateAsync_ValidSlot_BooksTheAppointment` | A valid Sunday–Thursday 09:00 slot | Saved with status `Booked` |
| `CreateAsync_FirstAndLastSlotOfTheDay_AreAccepted` | 08:00 and 15:30 (the last slot ends exactly at 16:00) | Accepted |
| `CreateAsync_InThePast_ThrowsArgumentException` | A time in the past | 400, "must be booked in the future" |
| `CreateAsync_OnTheWeekend_ThrowsArgumentException` | Friday and Saturday | 400 |
| `CreateAsync_OutsideWorkingHours_ThrowsArgumentException` | 07:30, 16:00 and 23:30 | 400 |
| `CreateAsync_NotOnA30MinuteBoundary_ThrowsArgumentException` | 09:10 and 09:45 | 400 |
| `CreateAsync_SameDoctorSameTime_ThrowsConflict` | Second patient books the same doctor and time | 409 |
| `CreateAsync_SlotOfACancelledAppointment_CanBeBookedAgain` | A cancelled slot is freed | Rebooking succeeds |
| `CreateAsync_TimeSentInUtc_IsCheckedOnTheClinicClock_Accepted` | `05:00Z` is 08:00 clinic time | Accepted, stored as 08:00 with +03:00 offset |
| `CreateAsync_TimeSentInUtc_IsCheckedOnTheClinicClock_Rejected` | `13:00Z` is 16:00 clinic time (closed) | 400 |

#### AppointmentStatusFlowTests – status rules (8 cases)

| Test | Cases | Expected result |
|---|---|---|
| `UpdateStatusAsync_AllowedTransition_ChangesTheStatus` | Booked → CheckedIn, Booked → Cancelled, Booked → NoShow, CheckedIn → Completed | Status changes |
| `UpdateStatusAsync_ForbiddenTransition_ThrowsConflictAndKeepsTheStatus` | Completed → Booked, Cancelled → CheckedIn, Booked → Completed, NoShow → Completed | 409, status unchanged |

#### DeleteRuleTests – delete rules (4 cases)

| Test | What it checks | Expected result |
|---|---|---|
| `DeleteDepartment_WithActiveDoctors_ThrowsConflict` | Department that still has doctors | 409, department still visible |
| `DeleteDepartment_WithoutDoctors_SoftDeletesIt` | Department with no doctors | Hidden from queries, row kept with `IsDeleted = true` |
| `DeleteDoctor_WithUpcomingBookedAppointment_ThrowsConflict` | Doctor with an upcoming booked appointment | 409 |
| `DeleteDoctor_WhoseOnlyUpcomingAppointmentIsCancelled_IsDeleted` | Doctor whose only upcoming appointment is cancelled | Deleted |

> The in-memory database does not enforce the unique booking index or real transactions, so those two protections are verified through the API (Swagger / Postman) rather than by unit tests.
