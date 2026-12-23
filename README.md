# ExpensesTracker

A Windows desktop expense-tracking application built with **C#**, **Windows Forms**, and **.NET Framework 4.7.2**. The project currently ships a polished custom-painted sign-in experience backed by a local **SQLite** database and **BCrypt** password verification. The main expense-tracking screens are the next stage of development.

## Current Status

### Implemented

- Custom borderless **980 x 640** login window with the "Quiet Ledger" design
- Responsive layout with manual DPI scaling and a DPI-aware application manifest
- Username and password fields with placeholders, focus states, validation, and Caps Lock warning
- Masked password by default with an eye button to show/hide the password
- "Keep me signed in" checkbox, loading state, inline error/info banners, and accessible labels
- Keyboard support: `Enter` submits, `Esc` closes, `Tab` moves between controls, `Space`/`Enter` toggles the password icon button
- Draggable borderless window with a close button
- Local SQLite database created automatically from `Data/schema.sql`
- Seeded default expense categories and a default development user with a BCrypt-hashed password
- Authentication wired from the login form through `SignInHandler` to `AuthService.Login`

### Not Yet Implemented

- Expense, category, and reporting screens (`Forms/MainForm.cs` is currently a placeholder)
- Persistence of the "Keep me signed in" option (the value is passed to the sign-in handler but not stored yet)
- "Forgot password?" and account-creation flows
- A production-ready connection configuration (the SQLite path is currently defined in `Data/DBHelper.cs`)

## Tech Stack

| Area | Technology |
| --- | --- |
| Language / runtime | C# / .NET Framework 4.7.2 |
| UI | Windows Forms (all custom controls are drawn in-house) |
| Database | SQLite via `System.Data.SQLite` 2.0.5 |
| Password hashing | `BCrypt.Net-Next` 4.2.0 |
| Solution | `ExpensesTracker.slnx` |

No third-party UI libraries are used.

## Prerequisites

- Windows 10 or Windows 11
- Visual Studio 2022 with the **.NET desktop development** workload and the **.NET Framework 4.7.2 targeting pack**, or equivalent MSBuild/.NET Framework tooling
- NuGet package restore for the dependencies listed in `ExpensesTracker/packages.config`

## Getting Started

### Visual Studio

1. Open `ExpensesTracker.slnx` (or `ExpensesTracker/ExpensesTracker.csproj`).
2. Restore NuGet packages if prompted.
3. Set `ExpensesTracker` as the startup project and press `F5`.
4. Sign in with the default development account below.

### Command Line

From the repository root, after restoring packages (for example with `nuget restore ExpensesTracker\ExpensesTracker.csproj`, or automatically through Visual Studio):

```powershell
dotnet build .\ExpensesTracker\ExpensesTracker.csproj -c Debug
.\ExpensesTracker\bin\Debug\ExpensesTracker.exe
```

The build copies `Data/schema.sql` to the output directory so the database can be initialized on first launch.

### Default Development Account

| Username | Password |
| --- | --- |
| `admin` | `admin123` |

This account is seeded by `DBHelper.SeedUsers` when the database is first created. Replace or remove it before using the application with real data.

## How Sign-In Works

1. `Program.Main` initializes the database with `DBHelper.GetConnection()`, creates `LoginForm`, and assigns its `SignInHandler`.
2. The handler calls `AuthService.Login(username, password)`.
3. `AuthService` looks up the user by username and verifies the supplied password against the stored BCrypt hash.
4. On success, the handler returns `null`; the login dialog closes with `DialogResult.OK` and the application opens `MainForm`.
5. On failure, the handler returns an error message that is displayed in the form's error banner.

`LoginForm.SignInHandler` has the signature:

```csharp
Func<string, string, bool, Task<string>>
```

The parameters are username, password, and the "Keep me signed in" value. Return `null` or an empty string for success, or a message to show in the error banner. If no handler is assigned, the form simulates loading and displays an informational banner instead of authenticating.

## Database

- **Runtime file:** `Data/expenses.db`, relative to the application's working directory. When launched from the build output this resolves to `ExpensesTracker/bin/Debug/Data/expenses.db`.
- **Schema:** `ExpensesTracker/Data/schema.sql` creates the `users`, `categories`, and `expenses` tables, including foreign keys and constraints.
- **First launch:** the database file is created, the schema is executed, nine default categories are inserted, and the `admin` user is seeded with a BCrypt password hash.
- **Later launches:** foreign-key enforcement is enabled and the seed routines check whether data already exists.

The runtime database files are excluded from version control by `.gitignore`.

## Project Structure

```text
ExpensesTracker/
├─ ExpensesTracker.slnx
└─ ExpensesTracker/
   ├─ Controls/              Custom-painted UI controls
   │  ├─ BrandPanel.cs       Evergreen brand/artwork panel
   │  ├─ IconButton.cs       Close button and password/eye button
   │  ├─ PrimaryButton.cs    Sign-in button with loading spinner
   │  ├─ RoundedCheckBox.cs  "Keep me signed in" checkbox
   │  └─ RoundedTextBox.cs   Text field, validation, password toggle
   ├─ Data/
   │  ├─ DBHelper.cs         Connection creation and database seeding
   │  └─ schema.sql          SQLite schema (copied to build output)
   ├─ Forms/
   │  ├─ LoginForm.cs        Login window and sign-in flow
   │  └─ MainForm.cs         Placeholder post-login window
   ├─ Properties/            Assembly metadata and generated settings/resources
   ├─ Services/
   │  └─ AuthService.cs      SQLite user lookup and BCrypt verification
   ├─ UI/
   │  ├─ AppTheme.cs         Palette, fonts, icons, and drawing helpers
   │  └─ NativeMethods.cs    Win32/DWM interop (cue banner, drag, corners)
   ├─ Program.cs             Application entry point and auth wiring
   ├─ App.config             .NET Framework runtime configuration
   ├─ app.manifest           DPI awareness and OS compatibility
   └─ packages.config        NuGet dependencies
```

## Design Notes

- The login layout is built in code rather than the Visual Studio designer, so `LoginForm` appears blank in the WinForms designer; run the app to see the rendered UI.
- Colors, fonts, and drawing helpers live in `UI/AppTheme.cs`.
- `DBHelper.GetConnection()` is called once during startup. Keep the returned connection disposal pattern intact when adding data-access code.

## License

No license has been specified for this project.
