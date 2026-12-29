using Remindue.Core;
using Remindue.Core.Models;

namespace Remindue.Tests;

public class RuleTests
{
    [Theory]
    [InlineData("2027-03-01", "2027-03-03", 0, 0, false, null)]
    [InlineData("2027-03-01", "2027-03-04", 0, 0, false, 1)]
    [InlineData("2027-03-01", "2027-03-04", 1, 0, false, null)]
    [InlineData("2027-03-01", "2027-03-15", 1, 0, false, null)]
    [InlineData("2027-03-01", "2027-03-16", 1, 0, false, 2)]
    [InlineData("2027-03-01", "2027-03-31", 2, 0, false, 3)]
    [InlineData("2027-03-01", "2027-03-31", 0, 0, false, 3)]
    [InlineData("2027-03-01", "2027-04-12", 3, 0, false, null)]
    [InlineData("2027-03-01", "2027-03-04", 0, 1000, false, null)]
    [InlineData("2027-03-01", "2027-03-04", 0, 400, false, 1)]
    [InlineData("2027-03-01", "2027-03-04", 0, 0, true, null)]
    [InlineData("2027-03-03", "2027-03-06", 0, 0, false, null)]
    [InlineData("2027-03-03", "2027-03-07", 0, 0, false, null)]
    [InlineData("2027-03-03", "2027-03-08", 0, 0, false, 1)]
    public void LevelToSend_ReturnLevel_WhenInvoiceHasData(string dueDate, string today, int lastLevel, int paid, bool isPaused, int? expectedLevel)
    {
        // Arrange
        var invoice = new Invoice { Number = "INV-001", Amount = 1000, DueDate = DateOnly.Parse(dueDate), IsPaused = isPaused };

        // Act
        if (lastLevel > 0)
        {
            var reminder = new SentReminder { Level = lastLevel };
            invoice.Reminders.Add(reminder);
        }

        if (paid > 0)
        {
            var payment = new Payment { Amount = paid };
            invoice.Payments.Add(payment);
        }

        var result = ReminderRule.LevelToSend(invoice, DateOnly.Parse(today));

        // Assert
        Assert.Equal(expectedLevel, result);
    }
}
