using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserJournal.DTO;
using UserJournal.Services;

namespace UserJournal.Controllers;

[ApiController]
[Authorize]
public class TreeController : ControllerBase
{
    private readonly TreeService _tree;

    public TreeController(TreeService tree) => _tree = tree;

    /// <summary>
    /// Returns the named tree. Creates it automatically if it does not exist.
    /// </summary>
    [HttpPost("api.user.tree.get")]
    public async Task<ActionResult<MNode>> GetTree([FromQuery] string treeName)
    {
        var tree = await _tree.GetOrCreateTreeAsync(treeName);
        return Ok(tree);
    }

    /// <summary>
    /// Creates a new node in the tree.
    /// </summary>
    [HttpPost("api.user.tree.node.create")]
    public async Task<IActionResult> CreateNode(
        [FromQuery] string treeName,
        [FromQuery] long? parentNodeId,
        [FromQuery] string nodeName)
    {
        await _tree.CreateNodeAsync(treeName, parentNodeId, nodeName);
        return Ok();
    }

    /// <summary>
    /// Deletes a leaf node (no children allowed).
    /// </summary>
    [HttpPost("api.user.tree.node.delete")]
    public async Task<IActionResult> DeleteNode([FromQuery] long nodeId)
    {
        await _tree.DeleteNodeAsync(nodeId);
        return Ok();
    }

    /// <summary>
    /// Renames an existing node.
    /// </summary>
    [HttpPost("api.user.tree.node.rename")]
    public async Task<IActionResult> RenameNode(
        [FromQuery] long nodeId,
        [FromQuery] string newNodeName)
    {
        await _tree.RenameNodeAsync(nodeId, newNodeName);
        return Ok();
    }
}
