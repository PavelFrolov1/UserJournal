using Microsoft.EntityFrameworkCore;
using UserJournal.Data;
using UserJournal.DTO;
using UserJournal.Exceptions;
using UserJournal.Models;

namespace UserJournal.Services;

public class TreeService
{
    private readonly AppDbContext _db;

    public TreeService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Returns the entire tree (all nodes) for <paramref name="treeName"/>.
    /// Creates a root node automatically if the tree does not exist yet.
    /// </summary>
    public async Task<MNode> GetOrCreateTreeAsync(string treeName)
    {
        // Fetch all nodes that belong to this tree in one round-trip.
        var all = await _db.Nodes
            .Where(n => n.TreeName == treeName)
            .ToListAsync();

        if (all.Count == 0)
        {
            // Auto-create a root node for the tree.
            var root = new Node { Name = treeName, TreeName = treeName, ParentId = null };
            _db.Nodes.Add(root);
            await _db.SaveChangesAsync();
            all.Add(root);
        }

        return BuildTree(all);
    }

    /// <summary>
    /// Creates a new node. Parent must belong to the same tree.
    /// </summary>
    public async Task CreateNodeAsync(string treeName, long? parentNodeId, string nodeName)
    {
        // Verify tree exists (at least a root node).
        bool treeExists = await _db.Nodes.AnyAsync(n => n.TreeName == treeName);
        if (!treeExists)
            throw new SecureException($"Tree '{treeName}' does not exist. Call tree.get first to create it.");

        // Verify parent belongs to the tree.
        if (parentNodeId.HasValue)
        {
            var parent = await _db.Nodes.FindAsync(parentNodeId.Value)
                ?? throw new SecureException($"Parent node {parentNodeId} not found.");

            if (parent.TreeName != treeName)
                throw new SecureException($"Parent node {parentNodeId} does not belong to tree '{treeName}'.");
        }

        // Check sibling uniqueness.
        bool duplicate = await _db.Nodes.AnyAsync(n =>
            n.TreeName == treeName &&
            n.ParentId == parentNodeId &&
            n.Name == nodeName);

        if (duplicate)
            throw new SecureException($"A node named '{nodeName}' already exists under the same parent.");

        _db.Nodes.Add(new Node { Name = nodeName, TreeName = treeName, ParentId = parentNodeId });
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes a node. Node must not have children.
    /// </summary>
    public async Task DeleteNodeAsync(long nodeId)
    {
        var node = await _db.Nodes
            .Include(n => n.Children)
            .FirstOrDefaultAsync(n => n.Id == nodeId)
            ?? throw new SecureException($"Node {nodeId} not found.");

        if (node.Children.Any())
            throw new SecureException("You have to delete all children nodes first.");

        _db.Nodes.Remove(node);
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Renames a node; new name must be unique among siblings.
    /// </summary>
    public async Task RenameNodeAsync(long nodeId, string newName)
    {
        var node = await _db.Nodes.FindAsync(nodeId)
            ?? throw new SecureException($"Node {nodeId} not found.");

        bool duplicate = await _db.Nodes.AnyAsync(n =>
            n.TreeName == node.TreeName &&
            n.ParentId == node.ParentId &&
            n.Name == newName &&
            n.Id != nodeId);

        if (duplicate)
            throw new SecureException($"A sibling node named '{newName}' already exists.");

        node.Name = newName;
        await _db.SaveChangesAsync();
    }

    private static MNode BuildTree(List<Node> all)
    {
        var lookup = all.ToDictionary(n => n.Id);
        var roots = new List<Node>();

        foreach (var n in all)
        {
            if (n.ParentId is null)
                roots.Add(n);
        }

        // There should be exactly one root for a named tree.
        var rootNode = roots.Count == 1
            ? roots[0]
            : roots.OrderBy(r => r.Id).First();

        return ToDto(rootNode, lookup);
    }

    private static MNode ToDto(Node node, Dictionary<long, Node> lookup)
    {
        var children = lookup.Values
            .Where(n => n.ParentId == node.Id)
            .OrderBy(n => n.Name)
            .Select(n => ToDto(n, lookup))
            .ToList();

        return new MNode(node.Id, node.Name, children);
    }
}
