# ExpensesTracker

**A calm, local-first expense tracker for Windows — built with C# and Windows Forms.**

ExpensesTracker is a desktop personal-finance application that makes it easy to record spending, review a month at a glance, and export a ledger to CSV. It pairs a **SQLite**-backed **.NET Framework 4.7.2** backend with a fully hand-painted **"Quiet Ledger"** interface — every button, input, dropdown, card, and icon is drawn in-house with GDI+, with no third-party UI libraries.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Windows%20Forms-239120?logo=csharp&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-local%20database-003B57?logo=sqlite&logoColor=white)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

## Preview

| Sign in | Dashboard |
| :---: | :---: |
| ![Sign in](docs/screenshots/login.png) | ![Dashboard](docs/screenshots/dashboard.png) |

| Monthly Summary | Settings |
| :---: | :---: |
| ![Monthly Summary](docs/screenshots/summary.png) | ![Settings](docs/screenshots/settings.png) |

## Overview

ExpensesTracker covers a complete desktop workflow without requiring a server or internet connection:

- Secure local sign-in with hashed passwords
- A dashboard that links to adding, reviewing, and summarizing expenses
- Monthly expense filtering and category breakdowns
- A hand-painted currency selector persisted in the local database
- CSV export of any selected month
- A consistent custom-drawn interface across every screen

The project was built as a portfolio piece to showcase **C# desktop development, custom Windows Forms rendering, Win32/DWM interop, and clean separation between UI, services, and data access.**

## Features

### Authentication
- Custom borderless **980 × 640** login window in the Quiet Ledger style
- Username and password fields with placeholders, focus states, validation, and a Caps Lock warning
- Password masking with an eye button to show/hide the password
- Loading state, inline error/info banners, and keyboard support (`Enter` submits, `Esc` closes, `Tab` navigates)
- Password verification through **BCrypt.Net-Next**
- DPI-aware layout with manual scaling

### Expense management
- **Add Expense** dialog for amount, category, date, and an optional note
- Inline validation for amounts and categories
- **View Expenses** window with:
  - Month selector (`yyyy-MM`)
  - Category filter
  - Expense table with formatted amounts and category names
  - Add, delete (with confirmation), refresh, and close actions
- Categories and expenses stored locally in **SQLite**

### Monthly summary and CSV export
- Dedicated **Summary** window for any selected month
- Total spent, comparison against the previous month, and spending by category
- Hero total rendered with lining numerals for clean decimal alignment
- **Export to CSV** writes the selected month's expenses to a user-chosen file
- CSV columns: `Id,Amount,Category,Date,Note`
- UTF-8 with BOM, proper escaping for commas, quotes, and line breaks, and success/error feedback

### Settings and currency
- **Settings** dialog opened from the dashboard header
- Custom-painted currency dropdown with keyboard and mouse navigation
- Supports `$`, `€`, and `DA` (displayed before or after the amount as appropriate)
- Currency preference persisted in the `settings` table and applied throughout the app

### Quiet Ledger interface
- Evergreen headers, ivory backgrounds, rounded white cards, soft shadows, and gold accents
- Custom-painted controls built from scratch:
  - `BrandPanel`
  - `IconButton`
  - `PrimaryButton`
  - `SecondaryButton`
  - `RoundedTextBox`
  - `RoundedCheckBox`
  - `RoundedComboBox`
- DPI-aware scaling, draggable borderless headers, DWM rounded corners, and native drop shadows via Win32 P/Invoke
- Georgia headings paired with Segoe UI body text

## Tech Stack

| Layer | Technology |
| --- | --- |
| Language / runtime | C# on .NET Framework 4.7.2 |
| UI | Windows Forms with custom GDI+ painting |
| Database | SQLite via `System.Data.SQLite` 2.0.5 |
| Password hashing | `BCrypt.Net-Next` 4.2.0 |
| Data access | ADO.NET with parameterized SQLite commands |
| Export | Built-in `StreamWriter` with UTF-8 BOM |
| Solution | `ExpensesTracker.slnx` |

No third-party UI libraries are used.

## Technical Highlights

- **Custom control library:** buttons, text fields, a checkbox, a combo box with a custom popup, and decorative panels are painted directly with `System.Drawing` and handle their own hover, focus, keyboard, and DPI states.
- **Native Windows integration:** `DwmSetWindowAttribute`, `ReleaseCapture`, `SendMessage`, and `CS_DROPSHADOW` give the borderless windows native rounding, borders, dragging, and shadows.
- **Layered architecture:** forms handle presentation, static service classes own business rules and SQL, `Models` carry data, and `Data/DBHelper.cs` centralizes connections and seeding.
- **Parameterized SQLite access:** user input is passed through parameters, and every connection enables `PRAGMA foreign_keys = ON`.
- **Async-friendly login flow:** `LoginForm.SignInHandler` exposes an asynchronous handler so the UI stays responsive while credentials are verified.
- **Defensive CSV export:** values containing separators or line breaks are escaped, amounts are written with invariant formatting, and files are written as UTF-8 with BOM for spreadsheet compatibility.

## Getting Started

### Prerequisites

- Windows 10 or Windows 11
- Visual Studio 2022 with the **.NET desktop development** workload and the **.NET Framework 4.7.2 targeting pack**
- NuGet package restore for the dependencies in `ExpensesTracker/packages.config`

### Run in Visual Studio

1. Open `ExpensesTracker.slnx` or `ExpensesTracker/ExpensesTracker.csproj`.
2. Restore NuGet packages if prompted.
3. Set `ExpensesTracker` as the startup project and press `F5`.
4. Sign in with the default development account below.

### Run from the command line

Restore packages with Visual Studio, `nuget.exe`, or your preferred NuGet client, then build and launch from the output directory:

```powershell
nuget restore .\ExpensesTracker\ExpensesTracker.csproj
dotnet build .\ExpensesTracker\ExpensesTracker.csproj -c Debug

Push-Location .\ExpensesTracker\bin\Debug
.\ExpensesTracker.exe
Pop-Location
```

The app resolves `Data\schema.sql` and `Data\expenses.db` relative to its working directory, so launch it from `ExpensesTracker\bin\Debug` (or set that as the working directory).

### Default development account

| Username | Password |
| --- | --- |
| `admin` | `admin123` |

This account is seeded by `DBHelper.SeedUsers` when the database is first created. Replace or remove it before using the application with real data.

### Reset local data

Delete `ExpensesTracker\bin\Debug\Data\expenses.db` and relaunch the app. The database and seed data will be recreated automatically.

## How It Works

1. `Program.Main` initializes the local database and assigns the login form's authentication handler.
2. `AuthService.Login` looks up the username and verifies the supplied password against its BCrypt hash.
3. On success, `MainForm` opens and acts as the dashboard hub for expenses, summaries, settings, and sign-out.
4. Expense operations go through `ExpenseService` and `CategoryService`; settings and currency formatting go through `SettingsService` and `CurrencyService`.
5. `SummaryForm` queries monthly totals and category breakdowns, then exports the selected month directly from the database when requested.

## Project Structure

```text
ExpensesTracker/
├─ docs/screenshots/            README preview images
├─ ExpensesTracker.slnx
└─ ExpensesTracker/
   ├─ Controls/                 Custom-painted UI controls
   │  ├─ BrandPanel.cs
   │  ├─ IconButton.cs
   │  ├─ PrimaryButton.cs
   │  ├─ RoundedCheckBox.cs
   │  ├─ RoundedComboBox.cs
   │  ├─ RoundedTextBox.cs
   │  └─ SecondaryButton.cs
   ├─ Data/
   │  ├─ DBHelper.cs            Connections, schema loading, seeding
   │  └─ schema.sql             SQLite schema (copied to build output)
   ├─ Forms/
   │  ├─ LoginForm(.Designer).cs
   │  ├─ MainForm(.Designer).cs
   │  ├─ AddExpenseForm(.Designer).cs
   │  ├─ ViewExpensesForm(.Designer).cs
   │  ├─ SummaryForm(.Designer).cs
   │  └─ SettingsForm(.Designer).cs
   ├─ Models/
   │  ├─ Category.cs
   │  └─ Expense.cs
   ├─ Services/
   │  ├─ AuthService.cs         SQLite user lookup + BCrypt verification
   │  ├─ CategoryService.cs     Category queries
   │  ├─ CurrencyService.cs     Currency symbol and amount formatting
   │  ├─ ExpenseService.cs      Add, delete, monthly totals, and breakdown queries
   │  └─ SettingsService.cs     Key/value settings persistence
   ├─ UI/
   │  ├─ AppTheme.cs            Palette, fonts, icons, drawing helpers
   │  └─ NativeMethods.cs       Win32/DWM interop
   ├─ Properties/               Assembly metadata and generated settings/resources
   ├─ Program.cs                Entry point and authentication wiring
   ├─ App.config                .NET Framework runtime configuration
   ├─ app.manifest              DPI awareness and OS compatibility
   └─ packages.config           NuGet dependencies
```

## Database

- **Runtime file:** `Data/expenses.db`, resolved relative to the application's working directory (normally `ExpensesTracker/bin/Debug/Data/expenses.db`).
- **Schema:** `Data/schema.sql` creates four tables:
  - `users` — username and BCrypt password hash
  - `categories` — expense categories
  - `expenses` — amount, category reference, date, and note
  - `settings` — key/value application preferences such as currency
- **First launch:** `DBHelper.InitiateDatabase()` runs the schema script, seeds nine default categories, and seeds the `admin` user.
- **Later launches:** `CREATE TABLE IF NOT EXISTS` preserves existing data, and the seed routines skip tables that already contain rows.
- **Default categories:** Food, Transportation, Entertainment, Utilities, Healthcare, Education, Shopping, Travel, and Miscellaneous.
- **Version control:** runtime SQLite files (`*.db`, journals, WAL/SHM files) are ignored by `.gitignore`.

## Design Notes

- The "Quiet Ledger" palette and drawing helpers live in `UI/AppTheme.cs`; all forms share the same visual language.
- `LoginForm` builds its layout in code for precise DPI scaling, while the other forms combine WinForms designer layouts with custom-painted backgrounds, headers, shadows, badges, and footer cards.
- WinForms' designer only shows a partial preview of the custom-painted surfaces — run the app to see the final appearance.
- `SummaryForm` uses Cambria for the hero total so all digits share a consistent baseline and decimal alignment.

## Security Notes

- Passwords are stored as BCrypt hashes, never plain text.
- SQLite commands use parameters for user-supplied values.
- This is a local single-user desktop application with a seeded development account and an unencrypted local database; it is not hardened for multi-user or production deployment as-is.

## Current Limitations and Next Steps

- **Log out** currently closes the dashboard and exits the app instead of returning to the login screen.
- **Editing existing expenses** is not implemented yet (add and delete are supported).
- **Keep me signed in**, account registration, and password recovery are not implemented.
- The SQLite path is currently fixed in `Data/DBHelper.cs`; configurable storage and schema migrations are future improvements.
- Automated tests, CI, and an installer are not yet set up.

## License

This project is licensed under the [MIT License](LICENSE).
