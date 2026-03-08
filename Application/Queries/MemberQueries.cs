using MediatR;
using test_backend.Application.DTOs;
using test_backend.Domain.Interfaces;

namespace test_backend.Application.Queries;

public record GetAllMembersQuery : IRequest<IEnumerable<MemberDto>>;

public class GetAllMembersHandler : IRequestHandler<GetAllMembersQuery, IEnumerable<MemberDto>>
{
    private readonly IMemberRepository _repository;

    public GetAllMembersHandler(IMemberRepository repository) => _repository = repository;

    public async Task<IEnumerable<MemberDto>> Handle(GetAllMembersQuery request, CancellationToken cancellationToken)
    {
        var members = await _repository.GetAllAsync();
        return members.Select(m => new MemberDto(m.Id, m.Name, m.Email, m.Phone, m.MembershipDate, m.IsActive));
    }
}
