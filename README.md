<div align="right">
  <a href="./Readme.fa.md"><b>فارسی 🇮🇷</b></a>
</div>

# Car-Information-System

Car Information System (CIS) is a comprehensive vehicle inspection platform built with .NET WinForms. It provides tools for managing vehicle records, body and engine inspections, expert evaluations, customer information, reporting, and document printing through a modern desktop interface.

## Overview

CIS is designed for auto inspection offices and vehicle appraisal businesses. It centralizes customer and vehicle data, lets an expert record a full body/engine inspection with a status for every part, and turns the result into a printable, well-formatted inspection report (with PDF export) — all backed by a local SQLite database.

## Features

- **Authentication** — password-protected login with salted PBKDF2 password hashing, and an in-app option to change the password.
- **Dashboard** — quick navigation to all sections of the app.
- **Customer & Vehicle Records** — add, edit, search, and remove vehicles along with their owner's information (name, address, national code, phone number).
- **Vehicle Inspection (Karshenasi)** — select a vehicle and record the condition of every body part (fenders, hood, trunk, roof, chassis, doors, etc.), engine, electrical system, emissions, and mileage, plus a free-text expert opinion.
- **Print & PDF Export** — generate a clean, print-ready inspection report with owner info, vehicle info, and the expert's findings, with the option to print directly or save as a PDF file.
- **Reminders** — track upcoming tasks/reminders with priority and category.
- **Reports / Activity Log** — every insert, update, and delete operation across the app is automatically logged with a timestamp and description, and can be filtered by date range.
- **Employees** — manage staff records (personal info, experience, salary, education, etc.).
- **Settings** — change the application password.
- **Persian (RTL) UI** — the interface is fully right-to-left and uses the embedded Vazir font family so Persian text renders correctly on any machine, with no font installation required.

## Tech Stack

| Layer         | Technology                                   |
|---------------|-----------------------------------------------|
| UI Framework  | .NET 8, Windows Forms                         |
| UI Components | [AntdUI](https://github.com/AntdUI/AntdUI)    |
| Database      | SQLite (via `Microsoft.Data.Sqlite`)          |
| Fonts         | Vazir (embedded, loaded at runtime)           |
| Printing      | `System.Drawing.Printing` (native GDI+)       |

## Project Structure

```
CarInforMation/
├── DataBase/          # SQLite connection, schema creation, activity logging
├── Design/             # Font manager, UI helpers, custom styling
├── Helper/             # Navigation helper, password hashing helper
├── Models/             # Data models
├── Properties/          # Embedded resources (fonts, images)
├── Resources/           # Images and font files (.ttf)
├── UserControls/        # Application pages (Dashboard, Cars, Inspections, Employees, Reminders, Reports, Settings)
├── LoginForm.cs         # Login screen
├── MainForm.cs          # Main application shell / navigation host
└── Program.cs            # Application entry point
```

## Getting Started

### Prerequisites
- .NET 8 SDK
- Windows (Windows Forms is Windows-only)

### Run the project
```bash
git clone <repository-url>
cd CarInforMation
dotnet restore
dotnet run
```

On first launch, the SQLite database file (`CarInformation.db`) and all required tables are created automatically next to the executable, along with a default login password.

Pass word is "1234" for the first Time.

## Database

The application uses a local SQLite database with tables for `Customers`, `Cars`, `Employees`, `Inspections`, `Reminders`, `Reports`, and `AppSettings`. The schema is created automatically on first run — no manual setup required.

> **Note:** Parts of the database layer and printing/reporting logic in this project were developed with the help of AI assistance.

## License

This project currently has no license file. Add one (e.g., MIT) if you plan to distribute or open-source it.
