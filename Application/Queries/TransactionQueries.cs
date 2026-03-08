using MediatR;
using test_backend.Domain.Entities;
using test_backend.Domain.Interfaces;

namespace test_backend.Application.Queries;

public record GetAllTransactionsQuery : IRequest<IEnumerable<BorrowTransaction>>;

public class GetAllTransactionsHandler : IRequestHandler<GetAllTransactionsQuery, IEnumerable<BorrowTransaction>>
{
    private readonly IBorrowRepository _repository;

    public GetAllTransactionsHandler(IBorrowRepository repository) => _repository = repository;

    public async Task<IEnumerable<BorrowTransaction>> Handle(GetAllTransactionsQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllTransactionsAsync();
    }
}
