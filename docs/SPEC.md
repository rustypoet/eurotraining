# EuroTraining Digital — Build Contract (SPEC)

This is the **authoritative contract** for the platform. Backend and frontend are built
by separate agents — both MUST conform to the types, routes, enums and field names below
**exactly** so the API and UI match. When in doubt, match this file.

Derived from `EuroTraining_Analiza_Detaliata.docx`: ANC-authorized Romanian vocational
training provider, **4 branches** (Timișoara HQ, Arad, Oradea, Satu Mare), **28 courses**,
**installment payments** as a first-class feature. UI copy is in **Romanian**.

## 0. Tech & versions (already scaffolded — do NOT change versions)

- Backend: **.NET 9** Web API (controllers), single project `backend/EuroTraining.Api`.
  Packages already installed: `Npgsql.EntityFrameworkCore.PostgreSQL` 9.0.4,
  `Microsoft.EntityFrameworkCore.Design` 9.0.0, `Microsoft.AspNetCore.Authentication.JwtBearer` 9.0.0,
  `BCrypt.Net-Next` 4.0.3.
- DB: **PostgreSQL 16** (via docker-compose).
- Frontend: **React 19 + Vite 8 + TypeScript 6**, `react-router-dom` 7, `@tanstack/react-query` 5,
  `axios` 1, `tailwindcss` 3. Located in `frontend/`.
- Ports: backend **http://localhost:5080**, frontend dev **http://localhost:5173**.
  Vite dev server proxies `/api` → `http://localhost:5080`. Frontend axios baseURL = `/api`.
- CORS: backend allows `http://localhost:5173`.

## 1. Backend folder layout (single project, folder-separated)

```
backend/EuroTraining.Api/
  Program.cs                      # DI, EF, JWT, CORS, swagger, Migrate()+Seed on startup
  appsettings.json                # ConnectionStrings:Default, Jwt section
  Domain/
    Enums.cs                      # all enums (section 3)
    Entities/                     # one file per entity (section 2)
  Data/
    AppDbContext.cs               # DbSets + Fluent config + enum->string conversions
    DbSeeder.cs                   # seeds branches, courses, series, trainers, rooms, admin user
    SeedData.cs                   # the 28 courses + 4 branches static data (from seed-data.json)
    DesignTimeDbContextFactory.cs # so `dotnet ef migrations add` works without a running DB
    Migrations/                   # generated
  Dtos/                           # request/response records (section 4)
  Services/                       # JwtTokenService, PaymentPlanService, CurrentUser helper
  Controllers/                    # section 5
```

Conventions:
- JSON: `System.Text.Json`, **camelCase** properties, **enums serialized as strings**
  via `JsonStringEnumConverter` (member name verbatim, e.g. `"CalificareNivel2"`).
- Money: `decimal`, currency RON (lei), serialized as JSON number.
- Dates: `DateOnly` for course/series dates & due dates; `DateTime` (UTC) for timestamps.
  Npgsql maps `DateTime` to `timestamptz` — always use `DateTime.UtcNow`.
- Every entity has `int Id` (identity) unless noted. Use `Guid PublicRef` where a
  non-sequential public identifier is needed (enrollments, diplomas).

## 2. Entities (EF Core, PostgreSQL)

**Branch** (`branches`): Id, Name, City, Address, Phone, Email, Schedule, IsHeadquarters(bool),
  nav: Series, Trainers, Rooms.

**Course** (`courses`): Id, Slug(unique), Name, Domain(enum CourseDomain), DurationLabel(string e.g. "5 luni"),
  ProgramType(enum), StudyRequirement(enum EducationLevel), CorCode(string?, nullable),
  ShortDescription(string), Description(string, long), TheoryHours(int), PracticeHours(int),
  Competencies(string[] -> jsonb or text[]), Price(decimal), DownPayment(decimal),
  InstallmentCount(int), IsActive(bool). nav: Series.
  Note InstallmentsAvailable is always true for this school (computed: InstallmentCount > 0).

**CourseSeries** (`course_series`): Id, CourseId(fk), BranchId(fk), StartDate(DateOnly), EndDate(DateOnly),
  Capacity(int), SeatsTaken(int), Status(enum SeriesStatus), TrainerId(fk?, nullable).
  Computed (not stored): SeatsAvailable = Capacity - SeatsTaken.

**Trainer** (`trainers`): Id, FullName, Email, Phone, Specializations(string), Certifications(string?), BranchId(fk).

**Room** (`rooms`): Id, BranchId(fk), Name, Type(enum RoomType), Capacity(int).

**Student** (`students`): Id, FullName, Cnp(string,13), Email, Phone, EducationLevel(enum), Address(string?),
  CreatedAt(DateTime). (CNP stored plain for MVP; note in README it would be encrypted in prod.)

**Enrollment** (`enrollments`): Id, PublicRef(Guid, unique), StudentId(fk), CourseSeriesId(fk),
  Status(enum EnrollmentStatus, default Pending), ConsentGdpr(bool), RejectionReason(string?),
  CreatedAt(DateTime), DecidedAt(DateTime?). nav: Documents, PaymentPlan.

**EnrollmentDocument** (`enrollment_documents`): Id, EnrollmentId(fk), Type(enum DocumentType),
  FileName, StoragePath, ContentType, SizeBytes(long), Status(enum DocumentStatus, default Pending), UploadedAt(DateTime).

**PaymentPlan** (`payment_plans`): Id, EnrollmentId(fk, unique), TotalAmount(decimal),
  DownPayment(decimal), InstallmentCount(int), CreatedAt(DateTime). nav: Installments.

**Installment** (`installments`): Id, PaymentPlanId(fk), Sequence(int, 0 = avans/down payment),
  Amount(decimal), DueDate(DateOnly), Status(enum InstallmentStatus, default Pending),
  PaidAt(DateTime?), PaymentMethod(enum PaymentMethod?), nav: Invoice?.

**Invoice** (`invoices`): Id, InstallmentId(fk, unique), Number(string, e.g. "ET-2026-000123"),
  IssuedAt(DateTime), Amount(decimal), Status(enum InvoiceStatus, default Issued).

**Exam** (`exams`): Id, CourseSeriesId(fk), ScheduledAt(DateTime), Location(string), CommissionInfo(string?).

**ExamResult** (`exam_results`): Id, ExamId(fk), StudentId(fk), TheoryGrade(decimal?), PracticeGrade(decimal?),
  FinalGrade(decimal?), Passed(bool).

**Diploma** (`diplomas`): Id, PublicRef(Guid), StudentId(fk), CourseId(fk), SeriesNumber(string),
  Number(string, unique), CorCode(string?), IssuedAt(DateOnly), VerificationCode(string, unique, used in QR URL).

**Lead** (`leads`): Id, FullName, Email, Phone, CourseId(fk?), BranchId(fk?), Message(string?),
  Status(enum LeadStatus, default Interesat), Notes(string?), CreatedAt(DateTime), OperatorId(fk?).

**User** (`users`): Id, FullName, Email(unique), PasswordHash, Role(enum UserRole), BranchId(fk?), CreatedAt.

Use Fluent API for unique indexes (Course.Slug, Enrollment.PublicRef, Diploma.Number,
Diploma.VerificationCode, User.Email, Invoice.InstallmentId, PaymentPlan.EnrollmentId) and
`OnDelete` Restrict for most FKs (Cascade only Enrollment->Documents, PaymentPlan->Installments).
Store `string[]` Competencies as Npgsql `text[]` (`.HasColumnType("text[]")`).

## 3. Enums (Domain/Enums.cs) — serialize as strings

- `CourseDomain`: Constructii, Alimentar, Servicii, IndustrieUsoara, Comert, Tic
- `ProgramType`: Calificare, CalificareNivel2, Perfectionare, Initiere
- `EducationLevel`: InvatamantDeBaza, InvatamantMinim, StudiiGenerale, StudiiSuperioareLicenta, StudiiSuperioareMaster
- `SeriesStatus`: Open, Full, InProgress, Completed, Cancelled
- `EnrollmentStatus`: Pending, Approved, Rejected, Waitlisted, Cancelled
- `DocumentType`: CarteIdentitate, DiplomaStudii, Cazier, Fotografie, Alt
- `DocumentStatus`: Pending, Approved, Rejected
- `InstallmentStatus`: Pending, Paid, Overdue
- `InvoiceStatus`: Issued, Cancelled
- `LeadStatus`: Interesat, Contactat, Inscris, Abandonat
- `RoomType`: Teorie, Atelier, Laborator
- `PaymentMethod`: Card, Transfer, Numerar, Voucher
- `UserRole`: Admin, Operator, Trainer, Student

### Romanian display labels (frontend `src/lib/labels.ts` AND backend may send *Label fields)
- CourseDomain → { Constructii:"Construcții și Industrie", Alimentar:"Alimentar", Servicii:"Servicii", IndustrieUsoara:"Industrie ușoară", Comert:"Comerț", Tic:"TIC" }
- ProgramType → { Calificare:"Calificare", CalificareNivel2:"Calificare Nivel 2", Perfectionare:"Perfecționare", Initiere:"Inițiere" }
- EducationLevel → { InvatamantDeBaza:"Învățământ de bază", InvatamantMinim:"Învățământ minim", StudiiGenerale:"Studii generale", StudiiSuperioareLicenta:"Studii superioare licență", StudiiSuperioareMaster:"Studii superioare master" }
- EnrollmentStatus → { Pending:"În așteptare", Approved:"Aprobat", Rejected:"Respins", Waitlisted:"Listă de așteptare", Cancelled:"Anulat" }
- InstallmentStatus → { Pending:"De plată", Paid:"Plătită", Overdue:"Restantă" }
- LeadStatus → { Interesat:"Interesat", Contactat:"Contactat", Inscris:"Înscris", Abandonat:"Abandonat" }

## 4. DTOs (JSON shapes; backend `Dtos/`, frontend `src/api/types.ts`)

All enum fields are strings. Backend returns both the enum string and a `*Label` Romanian
string for fields the UI displays prominently (domain, programType, studyRequirement, status).

```
CourseListItemDto      { id, slug, name, domain, domainLabel, durationLabel, programType, programTypeLabel,
                         studyRequirement, studyRequirementLabel, price, downPayment, installmentCount,
                         shortDescription, isActive, openSeriesCount, minAvailableSeats }
CourseDetailDto        { ...CourseListItemDto, corCode, description, theoryHours, practiceHours,
                         competencies: string[], installmentAmount, series: CourseSeriesDto[] }
CourseSeriesDto        { id, courseId, courseName, branchId, branchName, startDate, endDate,
                         capacity, seatsTaken, seatsAvailable, status, statusLabel, trainerName }
BranchDto              { id, name, city, address, phone, email, schedule, isHeadquarters }
DomainDto              { value, label, courseCount }
LeadCreateDto (req)    { fullName, email, phone, courseId?, branchId?, message? }
LeadDto                { id, fullName, email, phone, courseName?, branchName?, message?, status, statusLabel, notes?, createdAt }
EnrollmentCreateDto(req){ courseSeriesId, fullName, cnp, email, phone, educationLevel, address?, consentGdpr }
EnrollmentCreatedDto   { publicRef, status, statusLabel } // returned by POST
EnrollmentStatusDto    { publicRef, status, statusLabel, courseName, branchName, seriesStartDate,
                         createdAt, rejectionReason?, paymentPlan: PaymentPlanDto? }
EnrollmentAdminDto     { id, publicRef, status, statusLabel, student:{fullName,cnp,email,phone,educationLevel,educationLevelLabel,address},
                         courseName, branchName, seriesStartDate, consentGdpr, createdAt, rejectionReason?,
                         documents: DocumentDto[] }
DocumentDto            { id, type, fileName, contentType, sizeBytes, status, uploadedAt }
PaymentPlanDto         { id, totalAmount, downPayment, installmentCount, installments: InstallmentDto[] }
InstallmentDto         { id, sequence, amount, dueDate, status, statusLabel, paidAt? }
InstallmentRowDto      { id, enrollmentPublicRef, studentName, courseName, branchName, sequence,
                         amount, dueDate, status, statusLabel, paidAt? }   // admin financial list
LoginRequestDto (req)  { email, password }
AuthResponseDto        { token, expiresAt, user: { id, fullName, email, role, branchId? } }
DashboardDto           { totalCourses, activeSeries, pendingEnrollments, approvedThisMonth,
                         totalStudents, totalLeads, overdueInstallments, revenueThisMonth,
                         leadsByStatus: { interesat, contactat, inscris, abandonat } }
DiplomaVerificationDto { valid, studentName?, courseName?, programTypeLabel?, seriesNumber?, number?, issuedAt?, corCode? }
```

## 5. API endpoints

Public (no auth):
- `GET  /api/courses?domain=&branch=&programType=&q=`  → `CourseListItemDto[]`
      (filters: domain enum, branch id, programType enum, q full-text on name/description/competencies)
- `GET  /api/courses/{slug}`                            → `CourseDetailDto` (404 if missing)
- `GET  /api/courses/{id}/series`                       → `CourseSeriesDto[]` (open/inprogress only)
- `GET  /api/domains`                                   → `DomainDto[]` (with courseCount)
- `GET  /api/branches`                                  → `BranchDto[]`
- `POST /api/leads`                  body LeadCreateDto → 201 `LeadDto`
- `POST /api/enrollments`            body EnrollmentCreateDto → 201 `EnrollmentCreatedDto`
      (creates Student + Enrollment(Pending); if series full → status Waitlisted; increments SeatsTaken if not full)
- `POST /api/enrollments/{publicRef}/documents` (multipart/form-data: file, type) → 201 `DocumentDto`
      (saves to `wwwroot/uploads/{publicRef}/`; max 5MB; PDF/JPG/PNG only)
- `GET  /api/enrollments/{publicRef}`                   → `EnrollmentStatusDto` (public status tracking)
- `GET  /api/verify/{verificationCode}`                 → `DiplomaVerificationDto` (always 200; valid:false if not found)

Admin (JWT, role Admin or Operator):
- `POST /api/auth/login`             body LoginRequestDto → `AuthResponseDto` (401 on bad creds)
- `GET  /api/auth/me`                                   → AuthResponseDto.user
- `GET  /api/admin/dashboard`                           → `DashboardDto`
- `GET  /api/admin/enrollments?status=`                 → `EnrollmentAdminDto[]`
- `GET  /api/admin/enrollments/{id}`                    → `EnrollmentAdminDto`
- `POST /api/admin/enrollments/{id}/approve`            → `EnrollmentAdminDto`
      (sets Approved + DecidedAt; calls PaymentPlanService to generate plan+installments from course)
- `POST /api/admin/enrollments/{id}/reject`  body {reason} → `EnrollmentAdminDto` (Rejected; frees a seat)
- `GET  /api/admin/leads?status=`                       → `LeadDto[]`
- `POST /api/admin/leads/{id}/status` body {status,notes?} → `LeadDto`
- `GET  /api/admin/series`                              → `CourseSeriesDto[]`
- `POST /api/admin/series`           body {courseId,branchId,startDate,endDate,capacity,trainerId?} → 201 `CourseSeriesDto`
- `GET  /api/admin/installments?status=`                → `InstallmentRowDto[]`
- `POST /api/admin/installments/{id}/pay` body {method} → `InstallmentDto` (marks Paid + issues Invoice)

Errors: return RFC7807 ProblemDetails for 400/401/404. Validation via DataAnnotations + `[ApiController]`.

### PaymentPlanService logic
On enrollment approval: TotalAmount = course.Price; DownPayment = course.DownPayment;
InstallmentCount = course.InstallmentCount. Create Installment seq 0 = DownPayment due today;
then N installments of round((Price-DownPayment)/N) due monthly (last absorbs rounding),
status Pending. Invoice generated only when an installment is marked Paid:
Number = `ET-{year}-{6-digit zero-padded global counter}`.

## 6. Auth
JWT HS256. Secret from `appsettings.json` Jwt:Key (>= 32 chars), Issuer "EuroTraining",
Audience "EuroTrainingClient", 8h expiry. Claims: sub=userId, name, email, role, branchId.
Seed users (BCrypt hashed):
- `admin@eurotraining.ro` / `Admin123!`  role Admin (branch: Timișoara)
- `operator.arad@eurotraining.ro` / `Operator123!` role Operator (branch: Arad)

## 7. Frontend structure & routes

```
frontend/src/
  main.tsx              # QueryClientProvider + RouterProvider + BrowserRouter
  App.tsx               # routes
  index.css             # tailwind directives + base styles
  lib/labels.ts         # enum->Romanian label maps + formatLei(), formatDate()
  api/client.ts         # axios instance baseURL '/api' + JWT interceptor + 401 handler
  api/types.ts          # TS mirror of section 4 DTOs
  api/hooks.ts          # TanStack Query hooks (useCourses, useCourse, useBranches, ...)
  auth/AuthContext.tsx  # token in localStorage, login/logout, useAuth()
  auth/RequireAuth.tsx  # guards /admin/*
  components/           # Navbar, Footer, CourseCard, Badge, SeatBadge, Spinner, FilterBar, StatCard, Modal, Field
  pages/                # public pages
  pages/admin/          # admin pages
```

Brand: primary navy `#1A3A6B` (from the doc), accent amber for the "voucher 50% 2026" banner.
Tailwind config sets `colors.brand`. Mobile-first, responsive, clean professional look.

Public routes:
- `/`                       Home — hero, "voucher 50% 2026" banner, domains grid, featured courses, 4 branches, CTA.
- `/cursuri`                Catalog — FilterBar (domain, branch, programType, search) + CourseCard grid. Uses `GET /api/courses`.
- `/cursuri/:slug`          CourseDetail — price + installment plan box, competencies, hours, series list w/ live seats, "Înscrie-te" → enrollment.
- `/inscriere/:seriesId`    Enrollment — form (date identitate, CNP, studii, GDPR consent) → POST /api/enrollments → redirect to status.
- `/status/:publicRef`      EnrollmentStatus — shows status + payment plan (if approved).
- `/verificare`             DiplomaVerify — input code → GET /api/verify/{code}; also `/verificare/:code` auto-checks.
- `/contact`                Contact — branches + lead form (POST /api/leads).

Admin routes (under RequireAuth, with AdminLayout sidebar):
- `/admin/login`            Login form → POST /api/auth/login.
- `/admin`                  Dashboard — StatCards from GET /api/admin/dashboard + leads-by-status.
- `/admin/inscrieri`        Enrollments table + approve/reject (modal) + document list.
- `/admin/lead-uri`         CRM pipeline (columns by LeadStatus) + change status.
- `/admin/serii`            Series list + create-series form.
- `/admin/financiar`        Installments table (filter by status) + "marchează plătit".

Use TanStack Query for all reads (invalidate on mutations). Show loading/empty/error states.
All visible text in Romanian. Format money as `1.234 lei`, dates as `dd.MM.yyyy`.

## 8. Acceptance
- `dotnet build` clean; `dotnet ef migrations add InitialCreate` succeeds; app starts, applies
  migration, seeds 4 branches + 28 courses + series + admin users.
- `npm run build` (tsc + vite) clean — no TS errors, no unused-import errors (tsconfig is strict).
- Catalog lists 28 courses with working filters; course detail shows price + installment plan + series seats;
  enrollment submits; admin login works and dashboard/enrollments/leads/financial render.
