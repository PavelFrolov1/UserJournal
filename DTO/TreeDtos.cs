namespace UserJournal.DTO;

public record MNode(long Id, string Name, IReadOnlyList<MNode> Children);
