# Library Management System

A Clean Architecture implementation of a Library Management System using ASP.NET Core 8, Dapper, and SQL Server.

## Architecture

### Clean Architecture Layers

```
├── Domain/                    # Core business entities and interfaces
│   ├── Entities/             # Book, Member, BorrowTransaction
│   └── Interfaces/           # Repository interfaces
├── Application/              # Business logic and CQRS handlers
│   ├── Commands/             # MediatR command handlers
│   ├── Queries/              # MediatR query handlers
│   ├── DTOs/                 # Data transfer objects
│   └── Validators/           # FluentValidation validators
├── Infrastructure/           # Data access implementation
│   ├── Repositories/         # Dapper repository implementations
│   └── Data/                 # SQL connection factory
├── Controllers/              # Thin API controllers
└── Middleware/               # Global exception handling

```

## Features

### Book Management
- ✅ Add, edit, and soft-delete books
- ✅ Search by title, author, or ISBN with pagination
- ✅ Real-time available vs. borrowed copy counts

### Member Management
- ✅ Register members with contact information
- ✅ View borrowing history with status badges
- ✅ Deactivate members (prevents new borrows)

### Borrow & Return Transactions
- ✅ Issue books with 14-day return period
- ✅ Process returns with automatic overdue calculation
- ✅ Fine calculation: 5 EGP per overdue day

### Dashboard
- ✅ KPI cards: Total Books, Members, Currently Borrowed, Overdue Count
- ✅ Top 5 most borrowed books (last month)
- ✅ Overdue transactions with member contact info

## Technical Stack

- **Framework**: ASP.NET Core 8 (.NET 10)
- **Database**: SQL Server with Dapper ORM
- **Authentication**: JWT Bearer tokens
- **Validation**: FluentValidation
- **CQRS**: MediatR
- **API Documentation**: Swagger/OpenAPI

## Setup Instructions

### Prerequisites
- .NET 10 SDK
- SQL Server (LocalDB or full instance)

### Database Setup

1. Create the database:
```sql
CREATE DATABASE LibraryManagement;
```

2. Run the schema script:
```bash
sqlcmd -S localhost -d LibraryManagement -i db/schema.sql
```

Or execute the `db/schema.sql` file in SQL Server Management Studio.

### Application Configuration

Update `appsettings.json` with your SQL Server connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Run the Application

```bash
dotnet run
```

The API will be available at: `https://localhost:5001` (or check console output)

## Authentication

### Default Users

| Username   | Password | Role      |
|------------|----------|-----------|
| admin      | admin123 | Admin     |
| librarian  | lib123   | Librarian |

### Get JWT Token

```bash
POST /api/auth/login
{
  "username": "admin",
  "password": "admin123"
}
```

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

Use the token in Swagger by clicking "Authorize" and entering: `Bearer {token}`

## API Endpoints

### Books
- `POST /api/books` - Create book (Admin only)
- `PUT /api/books` - Update book (Admin only)
- `DELETE /api/books/{id}` - Soft delete book (Admin only)
- `GET /api/books/search?searchTerm=clean&page=1&pageSize=10` - Search books

### Members
- `POST /api/members` - Register member (Admin/Librarian)
- `POST /api/members/{id}/deactivate` - Deactivate member (Admin only)
- `GET /api/members/{id}/history` - Get borrowing history

### Transactions
- `POST /api/transactions/borrow` - Borrow a book (Admin/Librarian)
- `POST /api/transactions/return` - Return a book (Admin/Librarian)

### Dashboard
- `GET /api/dashboard` - Get dashboard data with KPIs

## Example Requests

### Create Book
```json
POST /api/books
{
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "isbn": "978-0132350884",
  "category": "Programming",
  "totalCopies": 5
}
```

### Borrow Book
```json
POST /api/transactions/borrow
{
  "bookId": 1,
  "memberId": 1
}
```

### Return Book
```json
POST /api/transactions/return
{
  "transactionId": 1
}
```

Response:
```json
{
  "overdueDays": 3,
  "fine": 15.00,
  "message": "Book returned with 15 EGP fine"
}
```

## Error Handling

All errors follow RFC 7807 Problem Details format:

```json
{
  "status": 404,
  "title": "Resource not found",
  "detail": "Book not found",
  "instance": "/api/books/999"
}
```

## Database Indexes

Optimized indexes on:
- `Books.ISBN`, `Books.Title`, `Books.Author`
- `Members.Email`
- `BorrowTransactions.BookId`, `BorrowTransactions.MemberId`, `BorrowTransactions.BorrowDate`

## Security

- JWT-based authentication with role-based authorization
- Parameterized queries to prevent SQL injection
- Input validation with FluentValidation
- HTTPS enforcement

## Testing with Swagger

1. Navigate to `https://localhost:5001/swagger`
2. Click "Authorize" button
3. Login via `/api/auth/login` to get token
4. Enter `Bearer {your-token}` in the authorization dialog
5. Test all endpoints interactively

## Project Structure Highlights

- **Thin Controllers**: All business logic in Application layer
- **CQRS Pattern**: Separate commands and queries with MediatR
- **Repository Pattern**: Clean separation of data access
- **Dependency Injection**: All dependencies injected via DI container
- **Global Exception Handling**: Consistent error responses

## License

For interview purposes only - Confidential
