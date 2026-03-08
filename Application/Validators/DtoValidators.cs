using FluentValidation;
using test_backend.Application.DTOs;

namespace test_backend.Application.Validators;

public class CreateBookValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Author).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ISBN).NotEmpty().Matches(@"^[\d-]+$").MaximumLength(20);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TotalCopies).GreaterThan(0);
    }
}

public class UpdateBookValidator : AbstractValidator<UpdateBookDto>
{
    public UpdateBookValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Author).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ISBN).NotEmpty().Matches(@"^[\d-]+$").MaximumLength(20);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TotalCopies).GreaterThan(0);
    }
}

public class CreateMemberValidator : AbstractValidator<CreateMemberDto>
{
    public CreateMemberValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^[\d\s\-\+\(\)]+$").MaximumLength(20);
    }
}

public class BorrowBookValidator : AbstractValidator<BorrowBookDto>
{
    public BorrowBookValidator()
    {
        RuleFor(x => x.BookId).GreaterThan(0);
        RuleFor(x => x.MemberId).GreaterThan(0);
    }
}

public class ReturnBookValidator : AbstractValidator<ReturnBookDto>
{
    public ReturnBookValidator()
    {
        RuleFor(x => x.TransactionId).GreaterThan(0);
    }
}
