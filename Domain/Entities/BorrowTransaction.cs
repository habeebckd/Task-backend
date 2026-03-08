namespace test_backend.Domain.Entities;

public class BorrowTransaction
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime ExpectedReturnDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public int OverdueDays { get; set; }
    public decimal Fine { get; set; }
    public string Status { get; set; } = "Active"; // Active, Returned, Overdue
}
