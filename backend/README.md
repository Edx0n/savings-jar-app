# Savings Jar API

![.NET](https://img.shields.io/badge/.NET-8-512bd4?logo=dotnet&logoColor=white) ![ASP.NET](https://img.shields.io/badge/ASP.NET_Core-8-512bd4?logo=dotnet&logoColor=white) ![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)

## Overview
This is the backend API for the Savings Jar application, a goal-tracking system built with ASP.NET Core 8.

## Tech Stack
- .NET 8 Web API
- In-memory data persistence
- Data Annotations for validation

## Getting Started
1. Install .NET 8 SDK.
2. Run `dotnet run` from the `backend/` directory.
3. Access Swagger UI at `http://localhost:5000/swagger`.

## API Reference
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| GET | /api/goals | List all savings goals |
| POST | /api/goals | Create a new goal |
| GET | /api/goals/{id} | Get specific goal details |
| PUT | /api/goals/{id} | Update progress or target |
| DELETE | /api/goals/{id} | Remove a goal |
| GET | /api/goals/summary | Get aggregate analytics |

## License
MIT

## Author
Built by [@Edx0n](https://github.com/Edx0n)