using MediatR;
using test_backend.Application.DTOs;
using test_backend.Domain.Entities;
using test_backend.Domain.Interfaces;

namespace test_backend.Application.Commands;

public record CreateBookCommand(CreateBookDto Dto) : IRequest<int>;
public record UpdateBookCommand(UpdateBookDto Dto) : IRequest<bool>;
public record DeleteBookCommand(int Id) : IRequest<bool>;

public class CreateBookHandler : IRequestHandler<CreateBookCommand, int>
{
    private readonly IBookRepository _repository;

    public CreateBookHandler(IBookRepository repository) => _repository = repository;

    public async Task<int> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var book = new Book
        {
            Title = request.Dto.Title,
            Author = request.Dto.Author,
            ISBN = request.Dto.ISBN,
            Category = request.Dto.Category,
            TotalCopies = request.Dto.TotalCopies,
            AvailableCopies = request.Dto.TotalCopies,
            CreatedAt = DateTime.UtcNow
        };
        return await _repository.AddAsync(book);
    }
}

public class UpdateBookHandler : IRequestHandler<UpdateBookCommand, bool>
{
    private readonly IBookRepository _repository;

    public UpdateBookHandler(IBookRepository repository) => _repository = repository;

    public async Task<bool> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(request.Dto.Id);
        if (existing == null) throw new KeyNotFoundException("Book not found");

        existing.Title = request.Dto.Title;
        existing.Author = request.Dto.Author;
        existing.ISBN = request.Dto.ISBN;
        existing.Category = request.Dto.Category;
        existing.TotalCopies = request.Dto.TotalCopies;

        return await _repository.UpdateAsync(existing);
    }
}

public class DeleteBookHandler : IRequestHandler<DeleteBookCommand, bool>
{
    private readonly IBookRepository _repository;

    public DeleteBookHandler(IBookRepository repository) => _repository = repository;

    public async Task<bool> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
    {
        return await _repository.SoftDeleteAsync(request.Id);
    }
}
