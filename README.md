# FarmRent – Agricultural Equipment Rental System (Maharashtra)

React + Vite frontend, ASP.NET Core 10 Web API, Entity Framework Core, PostgreSQL.

## 0. Install these first

- .NET 10 SDK
- Node.js 22.12 or newer
- PostgreSQL with pgAdmin

Check with `dotnet --version` and `node -v`.

## 1. Create the database (pgAdmin)

1. Open pgAdmin and connect to your server.
2. Right-click **Databases** > **Create** > **Database**.
3. Name it (for example `farmrent`) and click **Save**.

Do not create tables yourself. Migrations do that.

## 2. Set the connection string

Your password is stored in .NET "user secrets", outside the project folder.

```bash
cd backend
dotnet restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD"
```

Replace `YOUR_DB`, `YOUR_USER` and `YOUR_PASSWORD`.

## 3. Create the tables (EF Core migrations)

Run once, inside `backend`:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
dotnet ef migrations add InitialCreate
dotnet ef database update
```

- If `dotnet ef` is "not found", close and reopen the terminal.
- If the tool is already installed, use `dotnet tool update` instead of `install`.
- The second command creates a `Migrations` folder. Keep it; it is your database schema.
- If you change a model later: `dotnet ef migrations add SomeName`, then `dotnet ef database update`.

## 4. Run the backend

```bash
cd backend
dotnet run --launch-profile http
```

- API: http://localhost:5080
- Swagger: http://localhost:5080/swagger

On first run, demo data is added automatically:

| Id | Name | Role |
|----|------|------|
| 1 | Ramesh Patil | Owner |
| 2 | Sunita Deshmukh | Owner |
| 3 | Ganesh Jadhav | Farmer |
| 4 | Kavita Shinde | Farmer |

It also adds 4 sample equipment listings. No manual inserts are needed.

## 5. Run the frontend

Open a second terminal:

```bash
cd frontend
npm install
npm run dev
```

Open http://localhost:5173. Use the **Demo user** list (top right) to switch between Owner and Farmer.

## 6. Test with Swagger

Open http://localhost:5080/swagger, pick an endpoint, click **Try it out**, then **Execute**.

| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | /api/users | Demo users |
| GET | /api/equipment?ownerId= | All equipment, or one owner's |
| GET | /api/equipment/{id} | One equipment |
| POST | /api/equipment | Add |
| PUT | /api/equipment/{id} | Edit |
| DELETE | /api/equipment/{id}?ownerId= | Delete |
| POST | /api/bookings | New booking request |
| GET | /api/bookings/farmer/{farmerId} | Farmer's bookings |
| GET | /api/bookings/owner/{ownerId} | Owner's received requests |
| PUT | /api/bookings/{id}/accept?ownerId= | Accept |
| PUT | /api/bookings/{id}/reject?ownerId= | Reject |
| PUT | /api/bookings/{id}/cancel?farmerId= | Cancel |

Body for `POST /api/equipment`:

```json
{ "equipmentName": "Seed Drill", "category": "Seeder", "description": "Nine row drill",
  "rentPerDay": 900, "district": "Latur", "ownerId": 1 }
```

Body for `POST /api/bookings` (use future dates):

```json
{ "equipmentId": 1, "farmerId": 3, "startDate": "2027-01-10", "endDate": "2027-01-12" }
```

## 7. Feature testing checklist

Equipment (as Ramesh)
- [ ] Add equipment; it appears in My Listings
- [ ] Edit its price; the new price shows
- [ ] Delete it; it disappears
- [ ] Refresh the page; data is still correct

Search and filters
- [ ] Search by name
- [ ] Filter by category, district, minimum and maximum price
- [ ] Use several filters together, then Clear

Bookings
- [ ] As Ganesh, book the tractor; status is Pending; amount = days × rent (both end days counted)
- [ ] As Kavita, request overlapping dates (allowed while nothing is accepted)
- [ ] As Ramesh, accept Ganesh's request
- [ ] Accepting Kavita's request now shows an overlap error; reject it
- [ ] Booking the accepted dates again is blocked
- [ ] Deleting the tractor is blocked while it has an active booking
- [ ] As Ganesh, My Bookings shows Accepted; Cancel works

Database
- [ ] In pgAdmin: your database > Schemas > public > Tables shows `Users`, `Equipment`, `Bookings`

## 8. Project structure and flow

```
backend/   Models (tables), Data (DbContext, demo data), Controllers (API)
frontend/  src/pages, src/components, src/services (Axios calls)
```

Page → `services/api.js` (Axios) → Controller → `AppDbContext` → PostgreSQL

## 9. Say this in your review (limitations)

- There is no login. The demo dropdown only picks a user, so the ownership checks are **not real security**: anyone can send another user's Id. No passwords are stored.
- Two accepts sent at exactly the same moment could both pass the overlap check.
- Images are web links, not uploads.

## Common errors

| Message | Fix |
|---------|-----|
| Connection string is missing | Redo step 2 |
| password authentication failed | Wrong username or password in step 2 |
| relation "Users" does not exist | Run step 3 |
| Cannot reach the server (in browser) | Start the backend (step 4) |
| Port 5173 is already in use | Close the other frontend terminal |
"# FarmRent" 
