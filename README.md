🚀 OpsPilot

Enterprise-grade IT Operations & Incident Management Platform

A production-ready .NET 8 backend demonstrating how modern enterprises build secure, observable, auditable and scalable internal platforms.

<p align="center"> <img src="https://raw.githubusercontent.com/talhayilmazc/opspilot/main/docs/banner.png" width="800"/> </p>
🧠 What is OpsPilot?

OpsPilot is a real-world backend system that models how banks, telecoms and SaaS companies run their production operations:

Who accessed what?

Who created or modified a ticket?

Was it authorized?

Was it logged?

Can it be audited later?

Can it be scaled and monitored?

This is not a CRUD demo — this is how production IT & DevOps platforms are built.

🏗 Architecture
┌───────────────┐
│   Frontend    │
│  (future UI)  │
└───────┬───────┘
        │ REST
        ▼
┌──────────────────────────┐
│      OpsPilot API         │
│  .NET 8 Web API           │
│                           │
│  ┌──────────────┐        │
│  │  Auth & RBAC │        │
│  ├──────────────┤        │
│  │  Tickets     │        │
│  ├──────────────┤        │
│  │  Audit Logs  │        │
│  ├──────────────┤        │
│  │ SLA Jobs     │        │
│  └──────────────┘        │
└───────┬───────────┬──────┘
        │           │
        ▼           ▼
┌──────────────┐  ┌───────────────┐
│ PostgreSQL   │  │ Redis         │
│ (System of   │  │ (Refresh      │
│ record)      │  │  Tokens)      │
└──────────────┘  └───────────────┘
        │
        ▼
┌──────────────────┐
│ OpenTelemetry     │
│ (Tracing + Logs)  │
└──────────────────┘

🔐 Security Model
Layer	How it is protected
API	JWT Bearer Tokens
Sessions	Refresh token rotation (Redis)
Users	Hashed + salted passwords (PBKDF2)
Access	Role-Based Access Control (RBAC)
Auditing	Every critical action is logged
Roles
Role	Capabilities
Viewer	Read-only
Agent	Create & work tickets
Admin	Full system + audit access
🧾 Core Features
🧑 Authentication

Secure password hashing (PBKDF2)

JWT access tokens (15 min)

Redis-backed refresh tokens

Token rotation

🎫 Ticketing System

Priority & status management

SLA deadlines

Automatic escalation job

Immutable audit trail

🕵 Audit & Compliance

Every sensitive action is recorded:

Who?
Did what?
To which entity?
At what time?


Perfect for:

Banking

Telecom

ISO 27001

SOC2

GDPR environments

⏱ SLA Automation

Background job checks for overdue tickets:

Open ticket
    ↓
DueAt passed?
    ↓
Escalate to Critical
    ↓
Write audit log


This is how real NOC & SOC teams work.

🧪 Enterprise-grade Testing

This project uses real databases in tests:

Component	Technology
PostgreSQL	Testcontainers
Redis	Testcontainers
API	WebApplicationFactory
Assertions	FluentAssertions

No mocks.
No in-memory DB lies.
This is real infrastructure testing.

🐳 Dockerized Stack

One command runs everything:

docker compose up --build


You get:

Service	Purpose
API	OpsPilot backend
PostgreSQL	Main database
Redis	Refresh tokens
OpenTelemetry	Tracing & metrics
🔍 Observability

The system exports telemetry using OpenTelemetry:

Request traces

Performance metrics

Error logging

This matches modern SRE & DevOps practices.

🔄 CI Pipeline

Every push runs:

Restore → Build → Integration Tests


With GitHub Actions:

No broken code gets merged

All APIs are verified against real databases

🔑 Default Admin

Automatically seeded on startup:

Username: admin
Password: admin123!
Role: Admin

📡 API Endpoints
Method	URL	Description
POST	/api/auth/login	Login
POST	/api/auth/refresh	Refresh token
POST	/api/tickets	Create ticket
GET	/api/tickets/latest	List tickets
GET	/api/audit/latest	Admin audit log
💼 Why this project matters

This repository demonstrates:

✔ Secure backend architecture
✔ Enterprise authentication
✔ Role-based authorization
✔ Production logging & auditing
✔ Background job automation
✔ Observability
✔ Containerized infrastructure
✔ CI/CD pipelines
✔ Real integration testing

This is exactly what companies like CRSOFT, Hub Energy, Kron, banks, fintechs, SaaS firms look for.

👨‍💻 Author

Talha Yılmaz
IT Operations & Software Engineer
GitHub: https://github.com/talhayilmazc

LinkedIn: https://linkedin.com/in/talha-yilmaz-38a13a225