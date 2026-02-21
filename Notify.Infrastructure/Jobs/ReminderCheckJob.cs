using Microsoft.EntityFrameworkCore;
using Notify.Infrastructure.Persistence;
using Notify.Infrastructure.Services;

namespace Notify.Infrastructure.Jobs;

public class ReminderCheckJob
{
    private readonly NotifyDbContext _context;
    private readonly NotificationDispatcher _dispatcher;

    public ReminderCheckJob(NotifyDbContext context, NotificationDispatcher dispatcher)
    {
        _context = context;
        _dispatcher = dispatcher;
    }

    public async Task ExecuteAsync()
    {
        // Find reminders that are due and not yet confirmed
        // For "Relentless" logic, we look for reminders where StartTime <= Now
        // In a real app, you'd also check Frequency and when the last notification was sent.
        // For this MVP, we'll notify every time the job runs if it's not confirmed.
        
        var dueReminders = await _context.Reminders
            .Where(r => r.StartTime <= DateTime.UtcNow && !r.IsConfirmed)
            .ToListAsync();

        foreach (var reminder in dueReminders)
        {
            await _dispatcher.DispatchReminderAsync(reminder.Id);
        }
    }
}
