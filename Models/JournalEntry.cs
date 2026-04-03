namespace UserJournal.Models;

/// <summary>
/// Persisted exception journal record.
/// </summary>
public class JournalEntry
{
    public long Id { get; set; }

    /// <summary>Unique event id (used in client-facing responses).</summary>
    public long EventId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Full exception text including stack trace.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Serialised query / body parameters snapshot.</summary>
    public string QueryParameters { get; set; } = string.Empty;
}
