# ContactsApp

A simple ASP.NET Core 9 MVC web application for managing personal contacts.

## Features

- View all contacts in a sortable table
- Add, edit, and delete contacts via modal dialogs
- Fields: Name (required), Mobile Phone, Job Title, Birth Date
- Client-side validation with inline error messages
- Toast notifications for success/failure feedback
- SQLite database with Entity Framework Core migrations applied on startup

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 9 MVC |
| Database | SQLite via EF Core 9 |
| UI | Bootstrap 5, Bootstrap Icons |

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## Getting Started

```bash
# Clone the repository
git clone https://github.com/DaftCod/ContactsApp.git
cd ContactsApp

# Run the app (migrations run automatically on startup)
dotnet run
```

Then open `https://localhost:5001` (or the URL shown in the terminal).

## API Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/contacts` | List all contacts (ordered by name) |
| POST | `/api/contacts` | Create a contact |
| PUT | `/api/contacts/{id}` | Update a contact |
| DELETE | `/api/contacts/{id}` | Delete a contact |

## Project Structure

```
ContactsApp/
├── Controllers/
│   └── ContactsController.cs   # MVC controller + REST API
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext
├── Migrations/                  # EF Core migrations
├── Models/
│   └── Contact.cs               # Contact entity
├── Views/
│   └── Contacts/Index.cshtml   # Single-page UI with embedded JS
└── ContactsApp.csproj
```
