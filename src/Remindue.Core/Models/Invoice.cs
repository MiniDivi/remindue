namespace Remindue.Core.Models;

public class Invoice
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public required string Number { get; set; }
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsPaused { get; set; }
    public List<Payment> Payments { get; set; } = [];
    public List<SentReminder> Reminders { get; set; } = [];
    public decimal Balance => Amount - Payments.Sum(p => p.Amount);

    public InvoiceStatus StatusOn(DateOnly today) => Balance switch
    {
        0 => InvoiceStatus.Paid,
        _ when IsPaused => InvoiceStatus.Paused,
        _ when today > DueDate => InvoiceStatus.Overdue,
        _ => InvoiceStatus.Open
    };
}