using Microsoft.EntityFrameworkCore;
using UserJournal.Data;
using UserJournal.DTO;
using UserJournal.Models;

namespace UserJournal.Services;

public class JournalService
{
    private readonly AppDbContext _db;

    public JournalService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Persists an exception to the journal and returns the generated EventId.
    /// </summary>
    public async Task<long> LogAsync(Exception ex, string queryParameters)
    {
        var eventId = DateTime.UtcNow.Ticks;

        var entry = new JournalEntry
        {
            EventId = eventId,
            CreatedAt = DateTime.UtcNow,
            Text = BuildText(ex),
            QueryParameters = queryParameters
        };

        _db.JournalEntries.Add(entry);
        await _db.SaveChangesAsync();

        return eventId;
    }

    public async Task<MRange<MJournalInfo>> GetRangeAsync(int skip, int take, VJournalFilter? filter)
    {
        IQueryable<JournalEntry> q = _db.JournalEntries.OrderByDescending(j => j.CreatedAt);

        if (filter is not null)
        {
            if (filter.From.HasValue)
                q = q.Where(j => j.CreatedAt >= filter.From.Value);

            if (filter.To.HasValue)
                q = q.Where(j => j.CreatedAt <= filter.To.Value);

            if (!string.IsNullOrWhiteSpace(filter.Search))
                q = q.Where(j => j.Text.Contains(filter.Search));
        }

        var count = await q.CountAsync();

        var items = await q
            .Skip(skip)
            .Take(take)
            .Select(j => new MJournalInfo(j.Id, j.EventId, j.CreatedAt))
            .ToListAsync();

        return new MRange<MJournalInfo>(skip, count, items);
    }

    public async Task<MJournal?> GetSingleAsync(long id)
    {
        var j = await _db.JournalEntries.FirstOrDefaultAsync(e => e.EventId == id);
        return j is null ? null 
                        : new MJournal(j.Id, j.EventId, j.CreatedAt, j.Text);
    }


    private static string BuildText(Exception ex)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"[{ex.GetType().FullName}] {ex.Message}");
        sb.AppendLine(ex.StackTrace);

        if (ex.InnerException is not null)
        {
            sb.AppendLine("--- Inner exception ---");
            sb.AppendLine($"[{ex.InnerException.GetType().FullName}] {ex.InnerException.Message}");
            sb.AppendLine(ex.InnerException.StackTrace);
        }

        return sb.ToString();
    }
}
