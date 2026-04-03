namespace UserJournal.DTO;

public record MJournalInfo(long Id, long EventId, DateTime CreatedAt);

public record MJournal(long Id, long EventId, DateTime CreatedAt, string Text);

public record MRange<T>(int Skip, int Count, IReadOnlyList<T> Items);

public class VJournalFilter
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? Search { get; set; }
}
