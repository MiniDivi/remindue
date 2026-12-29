namespace Remindue.Core.Models;

public class SentReminder
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public int Level { get; set; }
    public DateOnly Date { get; set; }
    public decimal Balance { get; set; }
}
