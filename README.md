# Lace

A personal planner that combines a to-do list with a calendar. You can add tasks by hand, or just type what you want, like "I have a meeting tomorrow from 10 to 11:30", and Lace turns it into tasks for you.

This was my individual project in my second semester at Fontys ICT (spring 2026).

## Features

- To-do list split into past due, pending and completed
- Simple tasks, and scheduled tasks with a date, start and end time, which show up in the calendar
- Collections: reusable groups of tasks, like a morning routine, that you can apply to a day at a start time
- Natural language input: a message is sent to a small Go service that uses an LLM to turn it into tasks or a collection
- Accounts with hashed passwords (BCrypt) and cookie authentication

## Architecture

The solution is split into layers, so the business logic doesn't depend on the database or the UI:

| Project | What it does |
|---|---|
| `Lace` | ASP.NET Core Razor Pages frontend, with FullCalendar for the calendar |
| `Lace.BLL` | Services with the business logic, and the repository interfaces |
| `Lace.DAL` | Repositories that implement those interfaces, using Dapper and SQL Server |
| `Lace.Domain` | Domain classes and DTOs |
| `Lace.TEST` | MSTest unit tests for the services, using fake repositories |
| `Lace.API` | Go service that parses natural language with [BAML](https://docs.boundaryml.com) |

## Tech stack

- C# and .NET 10, ASP.NET Core Razor Pages
- SQL Server with Dapper
- Go 1.26 with BAML for the LLM calls
- MSTest
- Deployed on Azure during the semester (no longer online)

## Running it locally

Requires the .NET 10 SDK, Go and a SQL Server database.

1. Set the connection string in `Lace/appsettings.json` (`ConnectionStrings:DefaultConnection`).
2. Start the web app:
   ```bash
   dotnet run --project Lace
   ```
3. For the natural language input, start the Go service on port 8081:
   ```bash
   cd Lace.API
   go run .
   ```
   The LLM client is configured in `Lace.API/baml_src/clients.baml`. It expects an OpenAI-compatible endpoint on `localhost:4141`; other providers (OpenAI, Anthropic) are set up there too and read their API keys from environment variables.

Run the tests with:

```bash
dotnet test Lace.TEST
```
