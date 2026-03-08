using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using test_backend.Application.Commands;
using test_backend.Application.DTOs;
using test_backend.Application.Queries;

namespace test_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class MembersController : ControllerBase
{
    private readonly IMediator _mediator;

    public MembersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    //[Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Register([FromBody] CreateMemberDto dto)
    {
        var id = await _mediator.Send(new CreateMemberCommand(dto));
        return CreatedAtAction(nameof(GetHistory), new { id }, new { id });
    }

    [HttpPost("{id}/deactivate")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _mediator.Send(new DeactivateMemberCommand(id));
        return NoContent();
    }

    [HttpGet("{id}/history")]
    public async Task<IActionResult> GetHistory(int id)
    {
        var history = await _mediator.Send(new GetMemberHistoryQuery(id));
        return Ok(history);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var members = await _mediator.Send(new GetAllMembersQuery());
        return Ok(members);
    }
}
