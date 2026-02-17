# Mood2Music

Mood2Music is a layered **ASP.NET Core** web application that helps users discover music based on mood and manage playlists. Built with a clean separation between **Presentation**, **Business**, and **Data Access** layers, backed by **SQL Server** and **Entity Framework Core**.

**Live demo:** https://i546396.luna.fhict.nl/

---

## Why this project (internship context)

This project demonstrates:

-  Clean architecture (services + repositories, separation of concerns)
-  Dependency Injection, session state, and configuration management
-  Database persistence with EF Core + SQL Server
-  Testable business logic with unit tests

---

## Features

-  Mood-based song discovery
-  Playlist creation and management
-  User persistence (database-backed)
-  External API integration (Last.fm / YouTube keys configured via `appsettings.json`)
-  Session support (30 min idle timeout)

---

## Tech Stack

-  **C# / .NET (ASP.NET Core)**
-  **Razor Pages** (presentation layer)
-  **Entity Framework Core**
-  **SQL Server**
-  **Unit tests** (`BusinessLayer.UnitTest`)

---

## Project Structure

-  `PresentationLayer/` — ASP.NET Core web UI, middleware pipeline, configuration
-  `BusinessLayer/` — application logic (services, domain rules)
-  `DataAccessLayer/` — EF Core `DbContext`, repositories, data models/migrations
-  `BusinessLayer.UnitTest/` — unit tests
-  `Mood2Music.sln` — solution file

---

## Getting Started (Local Development)

### Prerequisites

-  .NET SDK (matching the repo’s target framework)
-  SQL Server (LocalDB or full SQL Server)
-  (Optional) VS Code + C# Dev Kit / Visual Studio

### 1) Clone

```bash
git clone <your-repo-url>
cd mood2music
```
