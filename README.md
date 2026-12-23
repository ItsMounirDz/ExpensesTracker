# ExpensesTracker

A Windows desktop expense-tracking application built with **C#**, **Windows Forms**, and **.NET Framework 4.7.2**. The app features a polished custom-painted "Quiet Ledger" interface backed by a local **SQLite** database and **BCrypt** password verification.

**Phase 2 is complete:** sign-in, the main dashboard, adding expenses, and viewing, filtering, and deleting monthly expenses are wired end to end.

## Current Status

### Phase 2 Complete

#### Sign-in (`LoginForm`)
- Custom borderless **980 x 640** login window with the "Quiet Ledger" design
- Responsive layout with manual DPI scaling and a DPI-aware application manifest
- Username and password fields with placeholders, focus states, validation, and Caps Lock warning
- Masked password by default with an eye button to show/hide the password
- Loading state, inline error/info banners, and accessible labels
- Keyboard support: `Enter` submits, `Esc` closes, `Tab` moves between controls, `Space`/`Enter` toggles the password icon button
- Draggable borderless window with a close button
- Authentication wired from the login form through `SignInHandler` to `AuthService.Login`

#### Main dashboard (`MainForm`)
- Borderless fixed **980 x 640** "Quiet Ledger" hub with an evergreen header, ivory background, custom-painted cards, ledger-ring backdrop, and DWM rounded corners
- App icon in the title bar/taskbar and draggable header
- **Add expense** action card (`btnAddExpense`) opens `AddExpenseForm` modally
- **View expenses** action card (`btnViewExpenses`) opens `ViewExpensesForm` modally
- **Log out** (`btnLogout`) and the header close button (`btnHeaderClose`) close the dashboard
- Custom-painted add and list icon badges, descriptions, feature captions, and focusable custom buttons

#### Add Expense dialog (`AddExpenseForm`)
- Borderless **500 x 640** modal dialog matching the "Quiet Ledger" style
- Amount, category, date, and note inputs
- Categories loaded from `CategoryService.GetAll()` with `Name` displayed and `Id` as the value; Save is disabled with an inline message if no categories exist
- Inline validation: amount must be a valid number greater than zero and a category must be selected
- Successful save calls `ExpenseService.AddExpense(...)`, trims the note, and closes with `DialogResult.OK`
- Cancel button, header close button, and `Esc` close with `DialogResult.Cancel`; `Enter` saves
- Can be opened from the dashboard **Add expense** button or from **Add** inside `ViewExpensesForm`

#### View Expenses window (`ViewExpensesForm`)
- Borderless **1040 x 696** modal window with evergreen header, ivory background, and card layout
- Month picker formatted as `yyyy-MM` with an up/down spinner; changing the month reloads the grid
- Category filter populated with `All` followed by categories from `CategoryService.GetAll()`; selecting a category hides non-matching rows
- Expenses grid loaded for the selected month via `ExpenseService.GetExpensesByMonth(year, month)`, showing Id, Amount, Category, Date (`yyyy-MM-dd`), and Note
- **Add** opens `AddExpenseForm` modally and reloads the grid afterward
- **Delete** asks for confirmation, removes the selected row with `ExpenseService.removeExpense(id)`, and reloads the grid
- **Refresh** reloads both the category filter and the month's expenses
- Footer **Close** button and header close button close the window (`DialogResult.Cancel` when modal)
- Draggable header, custom-painted cards, and DWM rounded corners

#### Shared
- Custom-painted controls: `BrandPanel`, `IconButton`, `PrimaryButton`, `SecondaryButton`, `RoundedTextBox`, and `RoundedCheckBox`
- Local SQLite database created automatically from `Data/schema.sql`
- Seeded default expense categories and a default development user with a BCrypt-hashed password
- Data and service layers: `AuthService`, `CategoryService`, `ExpenseService`, `Category`, and `Expense`
- Runtime SQLite files excluded from version control by `.gitignore`

### Not Yet Implemented

- "Keep me signed in" persistence — the checkbox is currently commented out on `LoginForm`
- "Forgot password?" and account-creation flows
- Editing existing expenses and reporting/export screens
- Returning directly to the login screen after **Log out** — it currently closes the dashboard (and exits the app)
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
4. Sign in with the default development account below to reach the dashboard.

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
4. On success, the handler returns `null`; the login dialog closes with `DialogResult.OK` and the application opens `MainForm` (the dashboard).
5. On failure, the handler returns an error message that is displayed in the form's error banner.

`LoginForm.SignInHandler` has the signature:

```csharp
Func<string, string, Task<string>>
```

The parameters are username and password. Return `null` or an empty string for success, or a message to show in the error banner. If no handler is assigned, the form simulates loading and displays an informational banner instead of authenticating.

## Expense Screens

### Main Dashboard

`MainForm` is the hub shown after sign-in. Its buttons are wired in `MainForm.cs`:

- **Add expense** opens `AddExpenseForm` with `ShowDialog()`.
- **View expenses** opens `ViewExpensesForm` with `ShowDialog()`.
- **Log out** and the header close button call `Close()` on the dashboard.
- `MainForm_Load` is currently a no-op (the earlier auto-open of `ViewExpensesForm` is commented out).

### Add Expense

`AddExpenseForm` is a modal dialog for recording a single expense.

1. On load it fetches categories with `CategoryService.GetAll()` and binds them to `cmbCategory` using `DisplayMember = "Name"` and `ValueMember = "Id"`. If no categories are available, Save is disabled and an inline error is shown.
2. On Save, the amount is parsed with the current or invariant culture and must be greater than zero; a category must be selected (otherwise `lblError` shows "Choose a category.").
3. `ExpenseService.AddExpense(amount, categoryId, date, note)` inserts the row, the note is trimmed, and the dialog closes with `DialogResult.OK`.
4. Validation errors or save failures are shown inline in `lblError` and the dialog stays open. Editing a field clears the previous error.

### View Expenses

`ViewExpensesForm` lists expenses for a chosen month and provides add, delete, and refresh actions.

- On load, `LoadCategoriesFilter()` populates `cmbCategoryFilter` with `All` plus every category, and `LoadExpenses()` queries `ExpenseService.GetExpensesByMonth(year, month)` and adds rows to `dgvExpenses` with Id, Amount, Category, Date (`yyyy-MM-dd`), and Note.
- Changing `dtpMonth` reloads the grid for the new month.
- Choosing a category in `cmbCategoryFilter` shows only rows whose Category cell matches; `All` shows every row.
- `btnAdd` opens `AddExpenseForm` modally and reloads the expenses afterward.
- `btnDelete` prompts for confirmation and, if confirmed, deletes the selected row via `ExpenseService.removeExpense(id)` and reloads.
- `btnRefresh` reloads the category filter and the month's expenses.
- `btnClose` and the header close button close the window; `DialogResult.Cancel` is returned when shown modally.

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
   │  ├─ RoundedCheckBox.cs  Custom checkbox control (currently unused on login)
   │  ├─ RoundedTextBox.cs   Text field, validation, password toggle
   │  └─ SecondaryButton.cs  Secondary outlined button (cancel, delete, view, logout)
   ├─ Data/
   │  ├─ DBHelper.cs         Connection creation and database seeding
   │  └─ schema.sql          SQLite schema (copied to build output)
   ├─ Forms/
   │  ├─ LoginForm.cs        Login window and sign-in flow
   │  ├─ MainForm.cs         Dashboard hub (add, view, logout)
   │  ├─ AddExpenseForm.cs   Add-expense dialog and validation
   │  └─ ViewExpensesForm.cs Expense list, month/category filtering, add/delete/refresh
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
- `MainForm`, `AddExpenseForm`, and `ViewExpensesForm` use designer files for their control layout plus custom-painted backgrounds, shadows, icon badges, and header artwork in the code-behind. The WinForms designer only shows a partial preview; run the app to see the final look.
- Colors, fonts, and drawing helpers live in `UI/AppTheme.cs`. Borderless forms use DWM rounded corners and `CS_DROPSHADOW` where supported.
- `DBHelper.InitiateDatabase()` runs once at startup before any service call. `DBHelper.GetConnection()` opens a new connection per call; services dispose their connections with `using`.

## License

No license has been specified for this project.
