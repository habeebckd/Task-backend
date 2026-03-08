using test_backend.Domain.Entities;

namespace test_backend.Domain.Interfaces;

public interface IBookRepository
{
    Task<int> AddAsync(Book book);
    Task<bool> UpdateAsync(Book book);
    Task<bool> SoftDeleteAsync(int id);
    Task<Book?> GetByIdAsync(int id);
    Task<(IEnumerable<Book> Books, int Total)> SearchAsync(string? searchTerm, int page, int pageSize);
    Task<IEnumerable<(string Title, int BorrowCount)>> GetTopBorrowedBooksAsync(int count);
}

public interface IMemberRepository
{
    Task<int> AddAsync(Member member);
    Task<Member?> GetByIdAsync(int id);
    Task<bool> DeactivateAsync(int id);
    Task<IEnumerable<BorrowTransaction>> GetBorrowHistoryAsync(int memberId);
    Task<IEnumerable<Member>> GetAllAsync();
}

public interface IBorrowRepository
{
    Task<int> BorrowBookAsync(BorrowTransaction transaction);
    Task<bool> ReturnBookAsync(int transactionId, DateTime returnDate);
    Task<BorrowTransaction?> GetActiveTransactionAsync(int bookId, int memberId);
    Task<IEnumerable<BorrowTransaction>> GetOverdueTransactionsAsync();
    Task<int> GetCurrentlyBorrowedCountAsync();
    Task<int> GetOverdueCountAsync();
    Task<IEnumerable<BorrowTransaction>> GetAllTransactionsAsync();
}
