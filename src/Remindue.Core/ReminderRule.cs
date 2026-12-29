using System;
using Remindue.Core.Models;

namespace Remindue.Core;

public class ReminderRule
{
    /// <summary>The level to send today, or null when nothing is due.</summary>
    public static int? LevelToSend(Invoice invoice, DateOnly today)
    {
        if (invoice.Balance == 0 || invoice.IsPaused) return null;
        if (today.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) return null;

        var days = today.DayNumber - invoice.DueDate.DayNumber;
        var level = days >= 30 ? 3 : days >= 15 ? 2 : days >= 3 ? 1 : 0;
        var last = invoice.Reminders.Select(r => r.Level).DefaultIfEmpty(0).Max();
        return level > last ? level : null;
    }
}
