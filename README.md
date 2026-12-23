# ExpensesTracker

A Windows desktop expense-tracking application built with **C#**, **Windows Forms**, and **.NET Framework 4.7.2**. The app features a polished custom-painted "Quiet Ledger" interface backed by a local **SQLite** database and **BCrypt** password verification. Sign-in, adding expenses, and viewing monthly expenses are implemented; some list actions and filtering are still being wired up.

## Current Status

### Implemented

#### Sign-in
- Custom borderless **980 x 640** login window with the "Quiet Ledger" design
- Responsive layout with manual DPI scaling and a DPI-aware application manifest
- Username and password fields with placeholders, focus states, validation, and Caps Lock warning
- Masked password by default with an eye button to show/hide the password
- "Keep me signed in" checkbox, loading state, inline error/info banners, and accessible labels
- Keyboard support: `Enter` submits, `Esc` closes, `Tab` moves between controls, `Space`/`Enter` toggles the password icon button
- Draggable borderless window with a close button
- Authentication wired from the login form through `SignInHandler` to `AuthService.Login`

#### Add Expense dialog
- Borderless **500 x 640** modal dialog matching the "Quiet Ledger" style
- Amount, category, date, and note inputs
- Categories loaded from `CategoryService.GetAll()` with `Name` displayed and `Id` as the value
- Inline validation: amount must be a valid number greater than zero and a category must be selected
- Successful save calls `ExpenseService.AddExpense(...)`, trims the note, and closes with `DialogResult.OK`
- Cancel button, header close button, and `Esc` close with `DialogResult.Cancel`; `Enter` saves

#### View Expenses window
- Borderless **1040 x 696** modal window with evergreen header, ivory background, and card layout
- Month picker formatted as `yyyy-MM` with up/down spinner
- Category filter populated with `All` followed by the categories from `CategoryService.GetAll()`
- Expenses grid loaded for the selected month via `ExpenseService.GetExpensesByMonth(year, month)`, showing Id, Amount, Category, Date, and Note
- Refresh reloads the category filter and month data
- Footer Close button and header close button close the window (`DialogResult.Cancel` when modal)
- Draggable header, custom-painted cards, and DWM rounded corners

#### Shared
- `MainForm` opens `ViewExpensesForm` modally when loaded
- Custom-painted controls, including a `SecondaryButton` matching `PrimaryButton`
- Local SQLite database created automatically from `Data/schema.sql`
- Seeded default expense categories and a default development user with a BCrypt-hashed password
- Data and service layers: `AuthService`, `CategoryService`, `ExpenseService`, `Category`, and `Expense`

### Not Yet Implemented

- `ViewExpensesForm` **Add** and **Delete** buttons are empty stubs; "Add expense" does not open `AddExpenseForm` yet, and `ExpenseService.removeExpense` is not wired to the grid
- The category filter selection is not yet applied to the expenses grid
- `MainForm` is a minimal host that only opens `ViewExpensesForm` on load; there is no dashboard or navigation shell
- Persistence of the "Keep me signed in" option (the value is passed to the sign-in handler but not stored yet)
- "Forgot password?" and account-creation flows
- Expense editing and reporting screens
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

1. `Program.Main` calls `DBHelper.InitiateDatabase()` to create and seed the SQLite database if needed, creates `LoginForm`, and assigns its `SignInHandler`.
2. The handler calls `AuthService.Login(username, password)`.
3. `AuthService` looks up the user by username and verifies the supplied password against the stored BCrypt hash.
4. On success, the handler returns `null`; the login dialog closes with `DialogResult.OK` and the application opens `MainForm`, which opens `ViewExpensesForm`.
5. On failure, the handler returns an error message that is displayed in the form's error banner.

`LoginForm.SignInHandler` has the signature:

```csharp
Func<string, string, bool, Task<string>>
```

The parameters are username, password, and the "Keep me signed in" value. Return `null` or an empty string for success, or a message to show in the error banner. If no handler is assigned, the form simulates loading and displays an informational banner instead of authenticating.

## Expense Screens

### Add Expense

`AddExpenseForm` is a modal dialog for recording a single expense.

1. On load it fetches categories with `CategoryService.GetAll()` and binds them to `cmbCategory` using `DisplayMember = "Name"` and `ValueMember = "Id"`. If no categories are available, Save is disabled and an inline error is shown.
2. On Save, the amount is parsed with the current or invariant culture and must be greater than zero; a category must be selected (otherwise `lblError` shows "Choose a category.").
3. `ExpenseService.AddExpense(amount, categoryId, date, note)` inserts the row, the note is trimmed, and the dialog closes with `DialogResult.OK`.
4. Validation errors or save failures are shown inline in `lblError` and the dialog stays open. Editing a field clears the previous error.

The dialog is not yet opened from `ViewExpensesForm`; the Add button there is still a stub.

### View Expenses

`ViewExpensesForm` lists expenses for a chosen month.

- `dtpMonth` selects the month (`yyyy-MM`) and `cmbCategoryFilter` starts with `All` plus every category.
- On load, `LoadCategoriesFilter()` populates the filter and `LoadExpenses()` queries `ExpenseService.GetExpensesByMonth(year, month)` and adds the rows to `dgvExpenses` with Id, Amount, Category, Date (`yyyy-MM-dd`), and Note.
- `btnRefresh` clears the filter and grid, then reloads both.
- `btnClose` and the header close button close the window; `DialogResult.Cancel` is returned when shown modally.
- The filter selection is populated but not yet used to filter the grid, and Add/Delete are stubs.

## Database

- **Runtime file:** `Data/expenses.db`, relative to the application's working directory. When launched from the build output this resolves to `ExpensesTracker/bin/Debug/Data/expenses.db`.
- **Schema:** `ExpensesTracker/Data/schema.sql` creates the `users`, `categories`, and `expenses` tables, including foreign keys and constraints.
- **First launch:** `DBHelper.InitiateDatabase()` creates the database file if it does not exist, executes the schema, seeds nine default categories, and seeds the `admin` user with a BCrypt password hash.
- **Later launches:** `InitiateDatabase()` leaves an existing database untouched. `DBHelper.GetConnection()` returns a new open connection per call with `PRAGMA foreign_keys = ON`, and the seed routines also skip data that already exists.
- **Runtime files ignored:** `*.db`, `*.db-journal`, `*.db-shm`, and `*.db-wal` are excluded from version control by `.gitignore`.

## Project Structure

```text
ExpensesTracker/
├─ ExpensesTracker.slnx
└─ ExpensesTracker/
   ├─ Controls/              Custom-painted UI controls
   │  ├─ BrandPanel.cs       Evergreen brand/artwork panel
   │  ├─ IconButton.cs       Close button and password/eye button
   │  ├─ PrimaryButton.cs    Primary button (sign-in, save, add)
   │  ├─ RoundedCheckBox.cs  "Keep me signed in" checkbox
   │  ├─ RoundedTextBox.cs   Text field, validation, password toggle
   │  └─ SecondaryButton.cs  Secondary outlined button (cancel, delete, close)
   ├─ Data/
   │  ├─ DBHelper.cs         Connection creation and database seeding
   │  └─ schema.sql          SQLite schema (copied to build output)
   ├─ Forms/
   │  ├─ LoginForm.cs        Login window and sign-in flow
   │  ├─ AddExpenseForm.cs   Add-expense dialog and validation
   │  ├─ ViewExpensesForm.cs Expense list window, month/category loading
   │  └─ MainForm.cs         Minimal host that opens ViewExpensesForm
   ├─ Models/
   │  ├─ Category.cs         Category model (Id, Name)
   │  └─ Expense.cs          Expense model (Id, Amount, Category_id, Date, Note)
   ├─ Properties/            Assembly metadata and generated settings/resources
   ├─ Services/
   │  ├─ AuthService.cs      SQLite user lookup and BCrypt verification
   │  ├─ CategoryService.cs  Category queries
   │  └─ ExpenseService.cs   Add, delete, and monthly expense queries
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
- `AddExpenseForm` and `ViewExpensesForm` use designer files for their control layout plus custom-painted backgrounds, shadows, and header artwork in the code-behind. The WinForms designer only shows a partial preview; run the app to see the final look.
- Colors, fonts, and drawing helpers live in `UI/AppTheme.cs`. Borderless forms use DWM rounded corners and `CS_DROPSHADOW` where supported.
- `DBHelper.InitiateDatabase()` runs once at startup before any service call. `DBHelper.GetConnection()` opens a new connection per call; services dispose their connections with `using`.

## License

No license has been specified for this project.
