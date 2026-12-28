# FarmRent 🌾
### Agricultural Equipment Rental System

FarmRent is a web application that connects farmers with agricultural equipment owners. Farmers can browse and book equipment, while owners can manage listings and booking requests.

## 🚀 Live Demo

[Visit FarmRent](https://farmrent-746z.netlify.app)

## 🛠️ Tech Stack

- **Frontend:** React, Vite, JavaScript
- **Backend:** ASP.NET Core 10 Web API, C#
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Authentication:** JWT
- **API Requests:** Axios

## ✨ Features

- User Registration and Login
- Owner and Farmer Roles
- Add, Edit and Delete Equipment
- Browse Agricultural Equipment
- Send Booking Requests
- Accept or Reject Bookings
- Cancel Bookings
- JWT Authentication and Role-based Authorization

## 🗄️ Database

FarmRent uses PostgreSQL with three main tables:

1. **Users** – Stores user details and roles.
2. **Equipment** – Stores equipment listings.
3. **Bookings** – Stores booking requests.

## 📁 Project Structure

```text
FarmRent/
├── backend/
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   ├── Services/
│   └── Program.cs
│
├── frontend/
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── context/
│   │   └── services/
│   └── package.json
│
└── README.md
```

## 💻 Run Locally

**1. Clone the repository**

```bash
git clone https://github.com/vrunda-bramhe/FarmRent.git
cd FarmRent
```

**2. Run Backend**

```bash
cd backend
dotnet restore
dotnet run --launch-profile http
```

Configure database connection and JWT secrets using .NET User Secrets before running.

**3. Run Frontend**

Open another terminal:

```bash
cd frontend
npm install
npm run dev
```

Open `http://localhost:5173`.

## 🔐 Authentication

FarmRent uses JWT (JSON Web Token) authentication to secure API requests. User roles control access to Owner and Farmer features.

## 👩‍💻 Developer

**Vrunda Bramhe**

[GitHub Repository](https://github.com/vrunda-bramhe/FarmRent)
