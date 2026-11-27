# Library Management (ASP.NET Core MVC, .NET 10)

3-layer architecture:

| Layer | Project | What's inside |
|---|---|---|
| DAL | `Library.DAL` | EF Core + Identity `ApplicationDbContext`, entities (`Book`, `Author`, `Category`, `Member`, `Loan`), soft delete + audit fields |
| BLL | `Library.BLL` | Generic Repository, Unit of Work, `CrudService<T>`, `LoanService`, `Result<T>`, `PaginatedList<T>` |
| PL  | `Library.PL`  | MVC controllers (`CrudController<T>` base), Razor views, DI setup |

## Run

1. Edit the connection string in `Library.PL/appsettings.json` (default: local SQL Server, database `LibraryDb`).
2. Create the first migration and the database:

```bash
dotnet ef migrations add InIt -p Library.DAL -s Library.PL -o Data/Migrations
dotnet ef database update -p Library.DAL -s Library.PL
```

3. Run:

```bash
dotnet run --project Library.PL
```

## Business rules
- A book can't be deleted while borrowed; an author / category can't be deleted while they still have books.
- Borrowing needs an available copy, one active loan per book per member, max 5 active loans per member.
- Returning a book gives the copy back to the stock.
- Changing a book's total copies keeps the borrowed count consistent.
