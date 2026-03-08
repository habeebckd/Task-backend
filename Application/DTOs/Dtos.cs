namespace test_backend.Application.DTOs;

public record BookDto(int Id, string Title, string Author, string ISBN, string Category, int TotalCopies, int AvailableCopies);
public record CreateBookDto(string Title, string Author, string ISBN, string Category, int TotalCopies);
public record UpdateBookDto(int Id, string Title, string Author, string ISBN, string Category, int TotalCopies);
public record SearchBooksDto(string? SearchTerm, int Page = 1, int PageSize = 10);
public record PagedResult<T>(IEnumerable<T> Items, int Total, int Page, int PageSize);

public record MemberDto(int Id, string Name, string Email, string Phone, DateTime MembershipDate, bool IsActive);
public record CreateMemberDto(string Name, string Email, string Phone);
public record BorrowHistoryDto(int Id, string BookTitle, DateTime BorrowDate, DateTime ExpectedReturnDate, DateTime? ActualReturnDate, string Status, int OverdueDays, decimal Fine);

public record BorrowBookDto(int BookId, int MemberId);
public record ReturnBookDto(int TransactionId);

public record DashboardDto(int TotalBooks, int TotalMembers, int CurrentlyBorrowed, int OverdueCount, IEnumerable<TopBookDto> TopBooks, IEnumerable<OverdueDto> OverdueBooks);
public record TopBookDto(string Title, int BorrowCount);
public record OverdueDto(int TransactionId, string BookTitle, string MemberName, string MemberEmail, string MemberPhone, int OverdueDays, decimal Fine);
