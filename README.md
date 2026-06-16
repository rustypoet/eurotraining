# EuroTraining Digital

Platforma digitala pentru **Scoala EuroTraining** — furnizor autorizat ANC de formare profesionala pentru adulti, cu diplome recunoscute de Ministerul Muncii si Ministerul Educatiei, valabile in Uniunea Europeana. Reteaua cuprinde **4 sucursale** (Timisoara — sediu principal, Arad, Oradea, Satu Mare) si un portofoliu de **28 cursuri autorizate**.

---

## Prezentare generala si modulele platformei

Platforma acopera cele **7 module** identificate in analiza de nevoi:

| # | Modul | Stare Faza 1 | Note |
|---|-------|-------------|------|
| 1 | **Catalog cursuri public** | Implementat | 28 cursuri cu filtrare dupa domeniu, tip program, sucursala, cautare text |
| 2 | **Inscrieri online** | Implementat | Formular inscriere, upload documente, tracking status prin link public |
| 3 | **CRM lead-uri** | Implementat | Pipeline Interesat → Contactat → Inscris → Abandonat, notite operator |
| 4 | **Gestiune serii** | Implementat | Creare serii, locuri disponibile in timp real, statut serie |
| 5 | **Plan de plata in rate** | Implementat | Avans + N rate lunare, marcare plata, emitere factura automata |
| 6 | **Diplome & verificare** | Implementat | Emitere diploma cu numerotare ANC per sucursala + an, cod QR, registru centralizat, pagina publica de verificare |
| 7 | **Examene & rezultate** | Implementat | Programare examen final, catalog note (teorie + practica → medie), Admis/Respins, emitere diploma din rezultat |
| 8 | **Vouchere & campanii** | Implementat | Coduri unice de reducere, validare publica, aplicare la inscriere (campania 50% 2026), generare in masa, urmarire utilizare |
| 9 | **Notificari (outbox)** | Implementat | Inregistrare notificari email/SMS la inscriere, aprobare, plata rata, emitere diploma; jurnal admin (worker real ar trimite prin SendGrid/SMS) |
| 10 | **Materiale didactice** | Implementat | Upload PDF/Word/PPT per curs, listare publica per curs, descarcare (e-learning teoretic) |
| 11 | **Teste grila (autoevaluare)** | Implementat | Banca de intrebari per curs, test public cu feedback imediat (scor + explicatii), management intrebari in admin |
| 12 | **Rapoarte & export ANC** | Implementat | Venituri per sucursala/luna/curs, rate restante, statistici inscrieri, export CSV (registru diplome ANC + situatie financiara) |

**Implementat:** catalog public, inscrieri, upload documente, CRM lead-uri, dashboard admin, gestiune serii, plan de plata in rate, autentificare JWT, **examene** (programare, catalog note, Admis/Respins), **diplome ANC** (numerotare per sucursala+an, cod QR, registru, verificare publica), **vouchere** (coduri unice, reducere la inscriere — campania 50% 2026), **notificari outbox** (email/SMS inregistrate la evenimente cheie), **materiale didactice** (upload + listare per curs), **teste grila** (autoevaluare publica cu feedback) si **rapoarte & export ANC** (CSV).

**Ramas planificat (Faza 2):** portal cursant autentificat (login dedicat), dispatcher real de notificari (SendGrid + SMS-uri.ro / Twilio).

**Ramas planificat (Faza 3):** integrare plata online (Netopia/card), facturare e-Factura ANAF, aplicatie mobila formator (PWA), video lectii.

---

## Diagrama arhitectura

```
+------------------+       /api proxy        +----------------------+
|                  |  ───────────────────►   |                      |
|  React 19 SPA    |                         |  .NET 9 Web API      |
|  Vite 8 + TS     |  ◄───────────────────   |  (controllers)       |
|  TanStack Query  |     JSON (camelCase)     |                      |
|  http://         |                         |  EF Core 9           |
|  localhost:5173  |                         |  Npgsql              |
+------------------+                         +----------+-----------+
                                                        |
                                               EF Core migrations
                                               + seed la startup
                                                        |
                                             +----------v-----------+
                                             |                      |
                                             |  PostgreSQL 16       |
                                             |  (Docker)            |
                                             |  localhost:5433      |
                                             |  DB: eurotraining    |
                                             +----------------------+
```

Backend si frontend ruleaza pe gazda (host) prin `dotnet run` / `npm run dev`.
Docker Compose furnizeaza **numai Postgres** pentru dezvoltare locala.

---

## Stack tehnologic

| Nivel | Tehnologie | Versiune |
|-------|-----------|---------|
| Frontend | React + Vite + TypeScript | React 19 / Vite 8 / TS 6 |
| Routing | react-router-dom | 7 |
| Fetch / cache | @tanstack/react-query + axios | 5 / 1 |
| Stilizare | Tailwind CSS | 3 |
| Backend | ASP.NET Core Web API | .NET 9 |
| ORM | Entity Framework Core + Npgsql | 9.0.x |
| Autentificare | JWT Bearer (HS256) | via Microsoft.AspNetCore.Authentication.JwtBearer 9.0 |
| Parole | BCrypt.Net-Next | 4.0.3 |
| Baza de date | PostgreSQL | 16 |
| Container | Docker Compose | v3.9 |

---

## Prerequisite

- **Docker Desktop** (sau Docker Engine + Compose plugin) — pentru Postgres
- **.NET SDK 9** — `dotnet --version` trebuie sa returneze `9.x.x`
- **Node.js 20+** si npm — `node --version` trebuie sa returneze `v20.x` sau mai recent

---

## Quickstart (dezvoltare locala)

### 1. Porniti baza de date

```sh
# Din radacina proiectului:
docker compose up -d db
# Asteptati pana cand healthcheck-ul trece (cateva secunde):
docker compose ps
# STATUS-ul db trebuie sa fie "healthy"
```

> **Port:** containerul de dezvoltare expune Postgres pe **`localhost:5433`** (nu 5432),
> pentru a evita conflictul cu un Postgres nativ deja instalat pe masina de dezvoltare.
> Connection string-ul din `appsettings.json` foloseste deja portul 5433. Daca portul 5432
> este liber pe masina dumneavoastra, puteti reveni la 5432 in `docker-compose.yml` +
> `appsettings.json` + `DesignTimeDbContextFactory.cs`.

Alternativ, rulati scriptul de initializare care asteapta automat:

```sh
./scripts/dev.sh
```

### 2. Porniti backend-ul (.NET 9)

```sh
cd backend/EuroTraining.Api
dotnet run --launch-profile http
```

La pornire, aplicatia:
1. Aplica automat migrarile EF Core (`Database.Migrate()`)
2. Sedeaza datele initiale: 4 sucursale, 28 cursuri, serii demo, formatori, utilizatori admin

**Backend disponibil la:** `http://localhost:5080`
**Swagger UI:** `http://localhost:5080/swagger`

### 3. Porniti frontend-ul (React + Vite)

```sh
# Intr-un terminal separat, din radacina proiectului:
cd frontend
npm install
npm run dev
```

**Frontend disponibil la:** `http://localhost:5173`

Vite proxiaza automat cererile `/api/*` catre `http://localhost:5080` — nu este necesara nicio configurare suplimentara.

---

## Credentiale sedate (login admin)

| Email | Parola | Rol | Sucursala |
|-------|--------|-----|-----------|
| `admin@eurotraining.ro` | `Admin123!` | Admin | Timisoara (HQ) |
| `operator.arad@eurotraining.ro` | `Operator123!` | Operator | Arad |

Accesati panoul de administrare la: `http://localhost:5173/admin/login`

### Vouchere demo (reducere la inscriere)

| Cod | Reducere | Note |
|-----|----------|------|
| `EDU2026` | 50% | Campania educationala 2026 (expira 31.12.2026, 100 utilizari) |
| `WELCOME10` | 10% | Reducere de bun venit |

Introduceti codul in formularul de inscriere (`/inscriere/:seriesId`) pentru a aplica reducerea la planul de plata.

---

## Endpoints API principale

| Metoda | Endpoint | Descriere | Auth |
|--------|----------|-----------|------|
| GET | `/api/courses` | Lista cursuri (filtrare: domain, branch, programType, q) | — |
| GET | `/api/courses/{slug}` | Detalii curs + serii disponibile | — |
| GET | `/api/branches` | Lista cele 4 sucursale | — |
| GET | `/api/domains` | Domeniile cu numarul de cursuri | — |
| POST | `/api/leads` | Trimitere formular de contact / interes | — |
| POST | `/api/enrollments` | Inscriere online noua | — |
| POST | `/api/enrollments/{ref}/documents` | Upload document (PDF/JPG/PNG, max 5 MB) | — |
| GET | `/api/enrollments/{ref}` | Tracking status inscriere (link public) | — |
| GET | `/api/verify/{code}` | Verificare diploma prin cod QR | — |
| GET | `/api/vouchers/{code}` | Validare cod voucher (reducere) | — |
| GET | `/api/courses/{slug}/materials` | Materiale didactice ale cursului | — |
| GET | `/api/courses/{slug}/quiz` | Test grila autoevaluare (fara raspunsuri corecte) | — |
| POST | `/api/courses/{slug}/quiz/submit` | Trimitere raspunsuri → scor + explicatii | — |
| POST | `/api/auth/login` | Autentificare (returneaza JWT) | — |
| GET | `/api/admin/dashboard` | Statistici dashboard | JWT |
| GET | `/api/admin/enrollments` | Lista inscrieri (filtrare status) | JWT |
| POST | `/api/admin/enrollments/{id}/approve` | Aprobare inscriere + generare plan plata | JWT |
| POST | `/api/admin/enrollments/{id}/reject` | Respingere inscriere | JWT |
| GET | `/api/admin/leads` | Lista lead-uri CRM | JWT |
| GET | `/api/admin/series` | Lista serii de curs | JWT |
| POST | `/api/admin/series` | Creare serie noua | JWT |
| GET | `/api/admin/installments` | Lista rate (filtrare status) | JWT |
| POST | `/api/admin/installments/{id}/pay` | Marcare rata platita + emitere factura | JWT |
| GET | `/api/admin/exams` | Lista examene (filtrare dupa serie) | JWT |
| POST | `/api/admin/exams` | Programare examen final pentru o serie | JWT |
| GET | `/api/admin/exams/{id}` | Detalii examen + candidati (cursanti aprobati) | JWT |
| POST | `/api/admin/exams/{id}/grade` | Inregistrare note (teorie + practica → medie, Admis/Respins) | JWT |
| POST | `/api/admin/exams/{id}/issue-diploma` | Emitere diploma pentru un candidat admis | JWT |
| GET | `/api/admin/diplomas` | Registru diplome (filtrare sucursala, cautare) | JWT |
| GET | `/api/admin/diplomas/{id}` | Detalii diploma (pentru tiparire) | JWT |
| GET | `/api/admin/vouchers` | Lista vouchere + utilizare | JWT |
| POST | `/api/admin/vouchers` | Generare coduri unice (campanie) | JWT |
| POST | `/api/admin/vouchers/{id}/disable` | Dezactivare voucher | JWT |
| GET | `/api/admin/notifications` | Jurnal notificari (filtrare tip/status) | JWT |
| GET/POST/DELETE | `/api/admin/materials` | Gestiune materiale didactice (upload, stergere) | JWT |
| GET/POST/DELETE | `/api/admin/quiz-questions` | Gestiune banca de intrebari grila | JWT |
| GET | `/api/admin/reports/financial` | Raport financiar (sucursala/luna/curs) | JWT |
| GET | `/api/admin/reports/enrollments` | Statistici inscrieri | JWT |
| GET | `/api/admin/reports/diplomas/export` | Export CSV registru diplome ANC | JWT |
| GET | `/api/admin/reports/financial/export` | Export CSV situatie financiara | JWT |

Documentatia completa a API-ului este disponibila in Swagger UI la `/swagger` cand `ASPNETCORE_ENVIRONMENT=Development`.

Erorile urmeaza standardul **RFC 7807 ProblemDetails** (statusCode, title, detail).

---

## Structura proiectului

```
EuroTraining/                        <- radacina repo
├── docker-compose.yml               <- Postgres 16 pentru dev local
├── .env.example                     <- template variabile de mediu
├── .gitignore
├── README.md                        <- acest fisier
├── scripts/
│   └── dev.sh                       <- pornire DB + instructiuni
├── docs/
│   ├── SPEC.md                      <- contractul complet al platformei
│   └── seed-data.json               <- cele 28 cursuri + 4 sucursale (date reale)
├── infra/                           <- (rezervat pentru viitoare configurari CI/CD)
├── backend/
│   └── EuroTraining.Api/
│       ├── Program.cs               <- DI, EF, JWT, CORS, Swagger, Migrate+Seed
│       ├── appsettings.json         <- ConnectionStrings, Jwt
│       ├── Domain/
│       │   ├── Enums.cs             <- toate enum-urile (CourseDomain, ProgramType, etc.)
│       │   └── Entities/            <- cate un fisier per entitate
│       ├── Data/
│       │   ├── AppDbContext.cs      <- DbSets + configurare Fluent API
│       │   ├── DbSeeder.cs          <- sedeaza sucursale, cursuri, serii, useri
│       │   ├── SeedData.cs          <- datele statice (28 cursuri + 4 sucursale)
│       │   ├── DesignTimeDbContextFactory.cs
│       │   └── Migrations/          <- generate de EF Core
│       ├── Dtos/                    <- recorduri request/response (vezi SPEC sectiunea 4)
│       ├── Services/                <- JwtTokenService, PaymentPlanService, CurrentUser
│       └── Controllers/             <- endpoint-uri (vezi SPEC sectiunea 5)
└── frontend/
    ├── vite.config.ts               <- proxy /api -> http://localhost:5080
    ├── tailwind.config.ts           <- culori brand (navy #1A3A6B, amber accent)
    └── src/
        ├── main.tsx                 <- QueryClientProvider + RouterProvider
        ├── App.tsx                  <- definitia rutelor
        ├── lib/labels.ts            <- enum -> etichete romanesti + formatLei/formatDate
        ├── api/
        │   ├── client.ts            <- axios baseURL='/api' + interceptor JWT
        │   ├── types.ts             <- tipuri TypeScript (mirror SPEC sectiunea 4)
        │   └── hooks.ts             <- TanStack Query hooks
        ├── auth/
        │   ├── AuthContext.tsx      <- token in localStorage, login/logout
        │   └── RequireAuth.tsx      <- guard rute /admin/*
        ├── components/              <- Navbar, Footer, CourseCard, Badge, StatCard, etc.
        └── pages/
            ├── Home.tsx, Catalog.tsx, CourseDetail.tsx
            ├── Enrollment.tsx, EnrollmentStatus.tsx
            ├── DiplomaVerify.tsx, Contact.tsx
            └── admin/
                ├── Login.tsx, Dashboard.tsx
                ├── Enrollments.tsx, Leads.tsx
                ├── Series.tsx, Financial.tsx
                ├── Exams.tsx, Diplomas.tsx, DiplomaPrint.tsx
                ├── Vouchers.tsx
                └── AdminLayout.tsx
```

---

## Note importante despre date

> **Taxonomia cursurilor, duratele si tipurile de program sunt REALE**, extrase direct din documentul de analiza al scolii (`EuroTraining_Analiza_Detaliata.docx`) si de pe site-ul `scoalaeurotraining.ro`.
>
> **Preturile (RON), avansurile, codurile COR si orele de teorie/practica sunt ILUSTRATIVE** — documentul sursa nu le specifica. Acestea vor fi inlocuite cu valorile reale inainte de lansarea in productie.

Totalizator cursuri sedate:

| Domeniu | Numar cursuri |
|---------|--------------|
| Constructii si Industrie | 12 |
| Alimentar | 3 |
| Servicii | 8 |
| Industrie usoara | 2 |
| Comert | 1 |
| TIC | 2 |
| **Total** | **28** |

---

## Note de securitate pentru productie

- **CNP-ul** studentilor este stocat in clar in baza de date MVP. In productie trebuie criptat la nivel de aplicatie sau camp (AES-256 recomandat).
- **JWT secret key** trebuie sa fie generat aleator, minimum 32 caractere, si stocat in secrets manager (nu in appsettings.json comis in repo).
- **Fisierele uploadate** (`wwwroot/uploads/`) trebuie mutate pe un storage obiect dedicat (S3/Azure Blob) in productie, cu acces controlat.
- Activati HTTPS si HSTS inainte de expunerea publica.

---

## Comenzi utile

```sh
# Regenerare migrari EF (din backend/EuroTraining.Api)
dotnet ef migrations add NumeMigrare

# Aplicare manuala migrari
dotnet ef database update

# Build frontend productie
cd frontend && npm run build

# Verificare tipuri TypeScript
cd frontend && npx tsc --noEmit

# Oprire si curatare Docker
docker compose down -v   # sterge si volumul (pierde datele DB!)
docker compose down      # opreste fara a sterge datele
```
