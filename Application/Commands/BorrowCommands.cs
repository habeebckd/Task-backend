using MediatR;
using test_backend.Application.DTOs;
using test_backend.Domain.Entities;
using test_backend.Domain.Interfaces;

namespace test_backend.Application.Commands;

public record BorrowBookCommand(BorrowBookDto Dto) : IRequest<int>;
public record ReturnBookCommand(ReturnBookDto Dto) : IRequest<(int OverdueDays, decimal Fine)>;

public class BorrowBookHandler : IRequestHandler<BorrowBookCommand, int>
{
    private readonly IBorrowRepository _borrowRepo;
    private readonly IBookRepository _bookRepo;
    private readonly IMemberRepository _memberRepo;

    public BorrowBookHandler(IBorrowRepository borrowRepo, IBookRepository bookRepo, IMemberRepository memberRepo)
    {
        _borrowRepo = borrowRepo;
        _bookRepo = bookRepo;
        _memberRepo = memberRepo;
    }

    public async Task<int> Handle(BorrowBookCommand request, CancellationToken cancellationToken)
    {
        var book = await _bookRepo.GetByIdAsync(request.Dto.BookId);
        if (book == null || book.IsDeleted) throw new InvalidOperationException("Book not found");
        if (book.AvailableCopies <= 0) throw new InvalidOperationException("No copies available");

        var member = await _memberRepo.GetByIdAsync(request.Dto.MemberId);
        if (member == null || !member.IsActive) throw new InvalidOperationException("Member not active");

        var transaction = new BorrowTransaction
        {
            BookId = request.Dto.BookId,
            MemberId = request.Dto.MemberId,
            BorrowDate = DateTime.UtcNow,
            ExpectedReturnDate = DateTime.UtcNow.AddDays(14),
            Status = "Active"
        };

        return await _borrowRepo.BorrowBookAsync(transaction);
    }
}

public class ReturnBookHandler : IRequestHandler<ReturnBookCommand, (int OverdueDays, decimal Fine)>
{
    private readonly IBorrowRepository _repository;

    public ReturnBookHandler(IBorrowRepository repository) => _repository = repository;

    public async Task<(int OverdueDays, decimal Fine)> Handle(ReturnBookCommand request, CancellationToken cancellationToken)
    {
        var returnDate = DateTime.UtcNow;
        var success = await _repository.ReturnBookAsync(request.Dto.TransactionId, returnDate);
        if (!success) throw new InvalidOperationException("Transaction not found");

        // Calculate overdue (done in stored procedure, but return for display)
        // This is a simplified return - actual calculation happens in DB
        return (0, 0); // Will be calculated in DB
    }
}
