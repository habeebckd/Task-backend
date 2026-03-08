using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using test_backend.Application.Commands;
using test_backend.Application.DTOs;
using test_backend.Application.Queries;

namespace test_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize(Roles = "Admin,Librarian")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TransactionsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("borrow")]
    public async Task<IActionResult> Borrow([FromBody] BorrowBookDto dto)
    {
        var id = await _mediator.Send(new BorrowBookCommand(dto));
        return Ok(new { transactionId = id, message = "Book borrowed successfully. Return by 14 days." });
    }

    [HttpPost("return")]
    public async Task<IActionResult> Return([FromBody] ReturnBookDto dto)
    {
        var (overdueDays, fine) = await _mediator.Send(new ReturnBookCommand(dto));
        return Ok(new { overdueDays, fine, message = fine > 0 ? $"Book returned with {fine} EGP fine" : "Book returned on time" });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var transactions = await _mediator.Send(new GetAllTransactionsQuery());
        return Ok(transactions);
    }
}
