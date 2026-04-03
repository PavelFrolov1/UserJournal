namespace UserJournal.Models;

/// <summary>
/// Represents an authenticated user identified by a unique code.
/// </summary>
public class AppUser
{
    public long Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
