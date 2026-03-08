using Dapper;
using test_backend.Domain.Entities;
using test_backend.Domain.Interfaces;
using test_backend.Infrastructure.Data;

namespace test_backend.Infrastructure.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly IDbConnectionFactory _factory;

    public MemberRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<int> AddAsync(Member member)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.ExecuteScalarAsync<int>(
            "INSERT INTO Members (Name, Email, Phone, MembershipDate, IsActive, CreatedAt) " +
            "VALUES (@Name, @Email, @Phone, @MembershipDate, @IsActive, @CreatedAt); " +
            "SELECT CAST(SCOPE_IDENTITY() as int)", member);
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryFirstOrDefaultAsync<Member>("SELECT * FROM Members WHERE Id=@Id", new { Id = id });
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        using var conn = await _factory.CreateConnectionAsync();
        var rows = await conn.ExecuteAsync("UPDATE Members SET IsActive=0 WHERE Id=@Id", new { Id = id });
        return rows > 0;
    }

    public async Task<IEnumerable<BorrowTransaction>> GetBorrowHistoryAsync(int memberId)
    {
        using var conn = await _factory.CreateConnectionAsync();
        var sql = @"
            SELECT bt.*, b.Title as BookTitle
            FROM BorrowTransactions bt
            INNER JOIN Books b ON bt.BookId = b.Id
            WHERE bt.MemberId = @MemberId
            ORDER BY bt.BorrowDate DESC";
        
        return await conn.QueryAsync<BorrowTransaction>(sql, new { MemberId = memberId });
    }

    public async Task<IEnumerable<Member>> GetAllAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryAsync<Member>("SELECT * FROM Members ORDER BY Id");
    }
}
