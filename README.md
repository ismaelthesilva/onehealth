# OneHealth - Health Business Demo App

A full-stack health appointment booking system built for demonstrating React, .NET, and Razor Pages.

## 🏥 Project Overview

**Interview Demo Project for Netsoft, Auckland**  
Built by: Ismael Silva  
Date: November 2025

### Tech Stack

**Frontend:**
- React 18 with TypeScript
- Vite (build tool)
- Tailwind CSS (styling)
- React Testing Library (tests)

**Backend:**
- .NET 8 (ASP.NET Core Web API)
- Razor Pages (admin interface)
- Entity Framework Core
- SQLite database
- JWT authentication (mocked)

## 📁 Project Structure

```
/onehealth
  /backend            # .NET 8 Web API + Razor Pages
  /frontend           # Vite + React + TypeScript + Tailwind
  /docs               # Interview talking points and architecture
  .gitignore
  README.md
```

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK
- Node.js 18+ and npm
- Git

### Running the Application

**Terminal 1 - Backend:**
```bash
cd backend
dotnet watch run
# Runs on http://localhost:5000
```

**Terminal 2 - Frontend:**
```bash
cd frontend
npm install
npm run dev
# Runs on http://localhost:5173
```

### Seeding Data
The database will be automatically seeded with:
- 2 doctors (Dr. Smith, Dr. Jones)
- 3 sample appointments

## 🎯 Demo Features

1. **Patient Booking Flow** (React UI)
   - View available doctors
   - Book an appointment with date/time selection
   - Real-time validation

2. **Admin Dashboard** (Razor Pages)
   - View all appointments
   - See doctor schedules
   - Mark appointments as attended

3. **API Integration**
   - RESTful API with CORS enabled
   - JWT token flow (mocked)
   - TypeScript models matching backend

## 🧪 Testing

```bash
# Backend tests
cd backend/Tests
dotnet test

# Frontend tests
cd frontend
npm test
```

## 📚 Interview Talking Points

See `/docs/INTERVIEW.md` for:
- Architecture decisions
- Why this tech stack
- Tradeoffs and improvements
- 5-minute demo script

## 🔗 API Endpoints

- `GET /api/doctors` - List all doctors
- `GET /api/appointments` - List all appointments
- `POST /api/appointments` - Create new appointment
- `GET /Admin` - Razor admin dashboard

## 📝 License

MIT License - Demo project for educational purposes
