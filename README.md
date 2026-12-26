# FarmRent – Agricultural Equipment Rental System (Maharashtra)

React + Vite frontend, ASP.NET Core 10 Web API, JWT Authentication, Entity Framework Core, PostgreSQL.

## 0. Install these first

- .NET 10 SDK
- Node.js 22.12 or newer (or 18+)
- PostgreSQL (local or Neon PostgreSQL)

## 1. Configure secrets (no hardcoded credentials or JWT keys)

Inside `backend`:

```bash
cd backend
dotnet restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD"
dotnet user-secrets set "Jwt:Key" "REPLACE_WITH_A_STRONG_RANDOM_SECRET_AT_LEAST_32_CHARS"
dotnet user-secrets set "SeedData:DemoPassword" "REPLACE_WITH_DEMO_USER_PASSWORD"
```

### Environment variables for Render (Production)

- `ConnectionStrings__DefaultConnection`: Your Neon PostgreSQL connection string
- `Jwt__Key`: Strong random secret (at least 32 characters)
- `Jwt__Issuer`: `FarmRent.Api` (optional default)
- `Jwt__Audience`: `FarmRent.Frontend` (optional default)
- `Jwt__ExpiryMinutes`: `1440` (optional default, 24 hours)
- `SeedData__DemoPassword`: Password used to seed/initialize missing password hashes for the 4 demo users
- `FrontendUrl`: Your Netlify frontend URL (e.g. `https://your-site.netlify.app`)

### Environment variables for Netlify (Frontend)

- `VITE_API_URL`: Your Render backend API URL ending with `/api` (e.g. `https://your-api.onrender.com/api`)

`frontend/public/_redirects` is included so React Router routes (`/login`, `/register`, `/my-bookings`, etc.) work on direct refresh.

## 2. Apply EF Core migrations (safe, preserves existing records)

Inside `backend`:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
dotnet ef database update
```

This applies `20261226140000_AddUserPasswordHash`, which adds the `PasswordHash` column to `Users` with a safe empty default without dropping or recreating any table.

## 3. Run the backend

```bash
cd backend
dotnet run --launch-profile http
```

- API: `http://localhost:5080`
- Swagger: `http://localhost:5080/swagger`

On startup, if the database is empty (and `SeedData:DemoPassword` is set), the 4 demo users and 4 equipment listings are seeded. On an existing database where those 4 demo users have empty `PasswordHash` values, their hashes are populated safely using `SeedData:DemoPassword` without modifying equipment or booking records:

| Id | Name | Email | Role |
|----|------|-------|------|
| 1 | Ramesh Patil | `ramesh@example.com` | Owner |
| 2 | Sunita Deshmukh | `sunita@example.com` | Owner |
| 3 | Ganesh Jadhav | `ganesh@example.com` | Farmer |
| 4 | Kavita Shinde | `kavita@example.com` | Farmer |

## 4. Run the frontend

```bash
cd frontend
npm install
npm run dev
```

Open `http://localhost:5173`.

## 5. API Endpoints

| Method | Endpoint | Access | Purpose |
|--------|----------|--------|---------|
| POST | `/api/auth/register` | Public | Register Owner/Farmer account and receive JWT |
| POST | `/api/auth/login` | Public | Authenticate and receive JWT |
| GET | `/api/auth/me` | `[Authorize]` | Get currently logged-in user profile |
| GET | `/api/users/me` | `[Authorize]` | Get currently logged-in user profile |
| GET | `/api/users` | `[Authorize]` | List users (without password hashes) |
| GET | `/api/equipment` | Public | Browse all equipment |
| GET | `/api/equipment/{id}` | Public | View equipment details |
| GET | `/api/equipment/mine` | `Owner` | List logged-in owner's equipment |
| POST | `/api/equipment` | `Owner` | Create equipment (owner taken from JWT) |
| PUT | `/api/equipment/{id}` | `Owner` | Update own equipment |
| DELETE | `/api/equipment/{id}` | `Owner` | Delete own equipment (if no active bookings) |
| GET | `/api/bookings/farmer` | `Farmer` | List logged-in farmer's bookings |
| GET | `/api/bookings/owner` | `Owner` | List booking requests received by logged-in owner |
| POST | `/api/bookings` | `Farmer` | Create booking request (farmer taken from JWT) |
| PUT | `/api/bookings/{id}/accept` | `Owner` | Accept pending request for own equipment |
| PUT | `/api/bookings/{id}/reject` | `Owner` | Reject pending request for own equipment |
| PUT | `/api/bookings/{id}/cancel` | `Farmer` | Cancel own booking |
