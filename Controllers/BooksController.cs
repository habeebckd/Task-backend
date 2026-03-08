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
public class BooksController : ControllerBase
{
    private readonly IMediator _mediator;

    public BooksController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
    {
        var id = await _mediator.Send(new CreateBookCommand(dto));
        return CreatedAtAction(nameof(Search), new { id }, new { id });
    }

    [HttpPut]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update([FromBody] UpdateBookDto dto)
    {
        await _mediator.Send(new UpdateBookCommand(dto));
        return NoContent();
    }

    [HttpDelete("{id}")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteBookCommand(id));
        return NoContent();
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? searchTerm, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(new SearchBooksQuery(new SearchBooksDto(searchTerm, page, pageSize)));
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new SearchBooksQuery(new SearchBooksDto(null, 1, 1000)));
        return Ok(result.Items);
    }
}
