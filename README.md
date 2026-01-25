# Task Manager

A full-stack task management application with user authentication, task categorization, and real-time updates.

## Tech Stack

### Backend
- **ASP.NET Core 10.0** - Web API framework
- **PostgreSQL** - Relational database
- **Entity Framework Core** - ORM with Code-First approach
- **JWT Authentication** - Secure token-based authentication
- **BCrypt** - Password hashing

### Frontend
- **Angular 18+** - Frontend framework with standalone components
- **AG Grid Community** - Professional data grid for task lists
- **Tailwind CSS** - Utility-first CSS framework
- **RxJS & Signals** - Reactive state management
- **TypeScript** - Type-safe development

### DevOps
- **Docker & Docker Compose** - Containerization
- **Nginx** - Frontend web server
- **Multi-stage builds** - Optimized container images

## Getting Started with Docker

### Prerequisites
- Docker Desktop installed and running

### Quick Start

1. Clone the repository
2. Run the application:
```bash
docker compose up --build -d
```

3. Access the application:
   - **Frontend**: http://localhost:80
   - **Backend API**: http://localhost:8080
   - **PostgreSQL**: localhost:5432

### Stopping the Application
```bash
docker compose down
```

### View Logs
```bash
docker compose logs -f
```
