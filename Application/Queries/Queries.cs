using MediatR;
using test_backend.Application.DTOs;
using test_backend.Domain.Interfaces;

namespace test_backend.Application.Queries;

public record SearchBooksQuery(SearchBooksDto Dto) : IRequest<PagedResult<BookDto>>;
public record GetMemberHistoryQuery(int MemberId) : IRequest<IEnumerable<BorrowHistoryDto>>;
public record GetDashboardQuery : IRequest<DashboardDto>;

public class SearchBooksHandler : IRequestHandler<SearchBooksQuery, PagedResult<BookDto>>
{
    private readonly IBookRepository _repository;

    public SearchBooksHandler(IBookRepository repository) => _repository = repository;

    public async Task<PagedResult<BookDto>> Handle(SearchBooksQuery request, CancellationToken cancellationToken)
    {
        var (books, total) = await _repository.SearchAsync(request.Dto.SearchTerm, request.Dto.Page, request.Dto.PageSize);
        var items = books.Select(b => new BookDto(b.Id, b.Title, b.Author, b.ISBN, b.Category, b.TotalCopies, b.AvailableCopies));
        return new PagedResult<BookDto>(items, total, request.Dto.Page, request.Dto.PageSize);
    }
}

public class GetMemberHistoryHandler : IRequestHandler<GetMemberHistoryQuery, IEnumerable<BorrowHistoryDto>>
{
    private readonly IMemberRepository _repository;

    public GetMemberHistoryHandler(IMemberRepository repository) => _repository = repository;

    public async Task<IEnumerable<BorrowHistoryDto>> Handle(GetMemberHistoryQuery request, CancellationToken cancellationToken)
    {
        var history = await _repository.GetBorrowHistoryAsync(request.MemberId);
        return history.Select(h => new BorrowHistoryDto(h.Id, "", h.BorrowDate, h.ExpectedReturnDate, h.ActualReturnDate, h.Status, h.OverdueDays, h.Fine));
    }
}

public class GetDashboardHandler : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private readonly IBookRepository _bookRepo;
    private readonly IBorrowRepository _borrowRepo;

    public GetDashboardHandler(IBookRepository bookRepo, IBorrowRepository borrowRepo)
    {
        _bookRepo = bookRepo;
        _borrowRepo = borrowRepo;
    }

    public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var topBooks = await _bookRepo.GetTopBorrowedBooksAsync(5);
        var overdueTransactions = await _borrowRepo.GetOverdueTransactionsAsync();
        var currentlyBorrowed = await _borrowRepo.GetCurrentlyBorrowedCountAsync();
        var overdueCount = await _borrowRepo.GetOverdueCountAsync();

        var topBookDtos = topBooks.Select(b => new TopBookDto(b.Title, b.BorrowCount));
        var overdueDtos = overdueTransactions.Select(t => new OverdueDto(t.Id, "", "", "", "", t.OverdueDays, t.Fine));

        return new DashboardDto(0, 0, currentlyBorrowed, overdueCount, topBookDtos, overdueDtos);
    }
}
