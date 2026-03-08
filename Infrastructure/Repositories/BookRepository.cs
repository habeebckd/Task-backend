using Dapper;
using test_backend.Domain.Entities;
using test_backend.Domain.Interfaces;
using test_backend.Infrastructure.Data;

namespace test_backend.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly IDbConnectionFactory _factory;

    public BookRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<int> AddAsync(Book book)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.ExecuteScalarAsync<int>(
            "INSERT INTO Books (Title, Author, ISBN, Category, TotalCopies, AvailableCopies, IsDeleted, CreatedAt) " +
            "VALUES (@Title, @Author, @ISBN, @Category, @TotalCopies, @AvailableCopies, 0, @CreatedAt); " +
            "SELECT CAST(SCOPE_IDENTITY() as int)", book);
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        using var conn = await _factory.CreateConnectionAsync();
        var rows = await conn.ExecuteAsync(
            "UPDATE Books SET Title=@Title, Author=@Author, ISBN=@ISBN, Category=@Category, TotalCopies=@TotalCopies WHERE Id=@Id AND IsDeleted=0", book);
        return rows > 0;
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        using var conn = await _factory.CreateConnectionAsync();
        var rows = await conn.ExecuteAsync("UPDATE Books SET IsDeleted=1 WHERE Id=@Id", new { Id = id });
        return rows > 0;
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryFirstOrDefaultAsync<Book>("SELECT * FROM Books WHERE Id=@Id AND IsDeleted=0", new { Id = id });
    }

    public async Task<(IEnumerable<Book> Books, int Total)> SearchAsync(string? searchTerm, int page, int pageSize)
    {
        using var conn = await _factory.CreateConnectionAsync();
        var offset = (page - 1) * pageSize;
        
        var sql = @"
            SELECT * FROM Books 
            WHERE IsDeleted=0 AND (@Search IS NULL OR Title LIKE '%'+@Search+'%' OR Author LIKE '%'+@Search+'%' OR ISBN LIKE '%'+@Search+'%')
            ORDER BY Id
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            
            SELECT COUNT(*) FROM Books 
            WHERE IsDeleted=0 AND (@Search IS NULL OR Title LIKE '%'+@Search+'%' OR Author LIKE '%'+@Search+'%' OR ISBN LIKE '%'+@Search+'%')";

        using var multi = await conn.QueryMultipleAsync(sql, new { Search = searchTerm, Offset = offset, PageSize = pageSize });
        var books = await multi.ReadAsync<Book>();
        var total = await multi.ReadSingleAsync<int>();
        
        return (books, total);
    }

    public async Task<IEnumerable<(string Title, int BorrowCount)>> GetTopBorrowedBooksAsync(int count)
    {
        using var conn = await _factory.CreateConnectionAsync();
        var sql = @"
            SELECT TOP (@Count) b.Title, COUNT(bt.Id) as BorrowCount
            FROM Books b
            INNER JOIN BorrowTransactions bt ON b.Id = bt.BookId
            WHERE bt.BorrowDate >= DATEADD(MONTH, -1, GETDATE())
            GROUP BY b.Title
            ORDER BY BorrowCount DESC";
        
        return await conn.QueryAsync<(string, int)>(sql, new { Count = count });
    }
}
