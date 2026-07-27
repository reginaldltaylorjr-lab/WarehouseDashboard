Live demo: https://warehousedashboard.azurewebsites.net/

---

# Warehouse Dashboard

An ASP.NET Core MVC warehouse monitoring dashboard built to simulate real-world operational software used in industrial automation and warehouse management environments.

This project was designed to combine software engineering principles with practical operational concepts such as carrier monitoring, alarm tracking, heartbeat status validation, filtering, and database-backed system visualization.

---

# Project Overview

The Warehouse Dashboard provides a centralized interface for monitoring warehouse carrier systems and operational alarms in a clean, easy-to-read dashboard format.

The application simulates concepts commonly found in:
- warehouse control systems (WCS)
- warehouse management systems (WMS)
- industrial automation platforms
- PLC-connected operational environments
- equipment monitoring systems

---

# Features

## Carrier Monitoring
- Connected / disconnected status
- Alive / not alive heartbeat tracking
- Carrier mode monitoring
- Last heartbeat timestamps

## Alarm Management
- Active alarm tracking
- Severity indicators
- Operational alert visualization

## Dashboard Analytics
- Total carriers
- Connected carriers
- Alive carriers
- Active alarm counts

## Filtering & Search
- Search by carrier name
- Filter by area
- Filter by operational status

## Database Integration
- SQL Server LocalDB
- Entity Framework Core
- Database migrations
- Seeded operational data

---

# Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server LocalDB
- Bootstrap 5
- Razor Views
- LINQ
- Git / GitHub

---

# Why I Built This

Coming from a background working around real warehouse automation and operational troubleshooting, I wanted to build a project that reflected practical industrial software concepts rather than generic tutorial applications.

This project helped strengthen my understanding of:
- ASP.NET Core MVC architecture
- database-backed application development
- Entity Framework Core
- SQL integration
- dashboard design
- operational system visualization
- Git and source control workflows

---

# Future Improvements

Planned upgrades include:
- Real-time status updates
- Auto-refresh monitoring
- Dynamic alarm generation
- User authentication
- Historical alarm tracking
- KPI card enhancements
- Improved dashboard styling
- API integration
- Azure deployment

---

# Dashboard Preview

## Main Dashboard View

<img width="1897" height="937" alt="dashboard-main" src="https://github.com/user-attachments/assets/2b3b5075-2fb4-4ed1-a27b-6c4d141fa5ab" />


---

# Setup Instructions

## Clone Repository

```bash
git clone https://github.com/reginaldtaylorjr-lab/WarehouseDashboard.git
```

## Run Project

1. Open solution in Visual Studio
2. Restore NuGet packages
3. Run migrations if needed
4. Start the application

---

# Author

Reginald Taylor

Focused on building practical software, automation, cloud, and operational technology solutions while transitioning deeper into modern software engineering and cloud development.
