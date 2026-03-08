using MediatR;
using test_backend.Application.DTOs;
using test_backend.Domain.Entities;
using test_backend.Domain.Interfaces;

namespace test_backend.Application.Commands;

public record CreateMemberCommand(CreateMemberDto Dto) : IRequest<int>;
public record DeactivateMemberCommand(int Id) : IRequest<bool>;

public class CreateMemberHandler : IRequestHandler<CreateMemberCommand, int>
{
    private readonly IMemberRepository _repository;

    public CreateMemberHandler(IMemberRepository repository) => _repository = repository;

    public async Task<int> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
    {
        var member = new Member
        {
            Name = request.Dto.Name,
            Email = request.Dto.Email,
            Phone = request.Dto.Phone,
            MembershipDate = DateTime.UtcNow,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        return await _repository.AddAsync(member);
    }
}

public class DeactivateMemberHandler : IRequestHandler<DeactivateMemberCommand, bool>
{
    private readonly IMemberRepository _repository;

    public DeactivateMemberHandler(IMemberRepository repository) => _repository = repository;

    public async Task<bool> Handle(DeactivateMemberCommand request, CancellationToken cancellationToken)
    {
        return await _repository.DeactivateAsync(request.Id);
    }
}
