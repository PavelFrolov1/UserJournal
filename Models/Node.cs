namespace UserJournal.Models;

/// <summary>
/// Represents a node inside an independent named tree.
/// </summary>
public class Node
{
    public long Id { get; set; }

    /// <summary>Display name; must be unique among siblings.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The tree this node belongs to. All descendants share the same value.</summary>
    public string TreeName { get; set; } = string.Empty;

    public long? ParentId { get; set; }
    public Node? Parent { get; set; }

    public ICollection<Node> Children { get; set; } = new List<Node>();
}
