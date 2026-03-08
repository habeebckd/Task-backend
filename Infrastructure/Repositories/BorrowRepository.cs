using Dapper;
using test_backend.Domain.Entities;
using test_backend.Domain.Interfaces;
using test_backend.Infrastructure.Data;

namespace test_backend.Infrastructure.Repositories;

public class BorrowRepository : IBorrowRepository
{
    private readonly IDbConnectionFactory _factory;

    public BorrowRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<int> BorrowBookAsync(BorrowTransaction transaction)
    {
        using var conn = await _factory.CreateConnectionAsync();
        using var txn = conn.BeginTransaction();
        
        try
        {
            var id = await conn.ExecuteScalarAsync<int>(
                "INSERT INTO BorrowTransactions (BookId, MemberId, BorrowDate, ExpectedReturnDate, Status) " +
                "VALUES (@BookId, @MemberId, @BorrowDate, @ExpectedReturnDate, @Status); " +
                "SELECT CAST(SCOPE_IDENTITY() as int)", transaction, txn);

            await conn.ExecuteAsync(
                "UPDATE Books SET AvailableCopies = AvailableCopies - 1 WHERE Id = @BookId", 
                new { transaction.BookId }, txn);

            txn.Commit();
            return id;
        }
        catch
        {
            txn.Rollback();
            throw;
        }
    }

    public async Task<bool> ReturnBookAsync(int transactionId, DateTime returnDate)
    {
        using var conn = await _factory.CreateConnectionAsync();
        using var txn = conn.BeginTransaction();
        
        try
        {
            var transaction = await conn.QueryFirstOrDefaultAsync<BorrowTransaction>(
                "SELECT * FROM BorrowTransactions WHERE Id=@Id", new { Id = transactionId }, txn);
            
            if (transaction == null) return false;

            var overdueDays = Math.Max(0, (returnDate - transaction.ExpectedReturnDate).Days);
            var fine = overdueDays * 5m;
            var status = overdueDays > 0 ? "Overdue" : "Returned";

            await conn.ExecuteAsync(
                "UPDATE BorrowTransactions SET ActualReturnDate=@ReturnDate, OverdueDays=@OverdueDays, Fine=@Fine, Status=@Status WHERE Id=@Id",
                new { Id = transactionId, ReturnDate = returnDate, OverdueDays = overdueDays, Fine = fine, Status = status }, txn);

            await conn.ExecuteAsync(
                "UPDATE Books SET AvailableCopies = AvailableCopies + 1 WHERE Id = @BookId",
                new { transaction.BookId }, txn);

            txn.Commit();
            return true;
        }
        catch
        {
            txn.Rollback();
            throw;
        }
    }

    public async Task<BorrowTransaction?> GetActiveTransactionAsync(int bookId, int memberId)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryFirstOrDefaultAsync<BorrowTransaction>(
            "SELECT * FROM BorrowTransactions WHERE BookId=@BookId AND MemberId=@MemberId AND Status='Active'",
            new { BookId = bookId, MemberId = memberId });
    }

    public async Task<IEnumerable<BorrowTransaction>> GetOverdueTransactionsAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        var sql = @"
            SELECT bt.*, b.Title as BookTitle, m.Name as MemberName, m.Email as MemberEmail, m.Phone as MemberPhone
            FROM BorrowTransactions bt
            INNER JOIN Books b ON bt.BookId = b.Id
            INNER JOIN Members m ON bt.MemberId = m.Id
            WHERE bt.Status = 'Active' AND bt.ExpectedReturnDate < GETDATE()";
        
        return await conn.QueryAsync<BorrowTransaction>(sql);
    }

    public async Task<int> GetCurrentlyBorrowedCountAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM BorrowTransactions WHERE Status='Active'");
    }

    public async Task<int> GetOverdueCountAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM BorrowTransactions WHERE Status='Active' AND ExpectedReturnDate < GETDATE()");
    }

    public async Task<IEnumerable<BorrowTransaction>> GetAllTransactionsAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryAsync<BorrowTransaction>("SELECT * FROM BorrowTransactions ORDER BY BorrowDate DESC");
    }
}
