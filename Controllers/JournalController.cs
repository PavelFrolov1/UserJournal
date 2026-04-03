using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserJournal.DTO;
using UserJournal.Services;

namespace UserJournal.Controllers;

[ApiController]
[Authorize]
public class JournalController : ControllerBase
{
    private readonly JournalService _journal;

    public JournalController(JournalService journal) => _journal = journal;

    /// <summary>
    /// Returns a paginated list of journal entries.
    /// </summary>
    [HttpPost("api.user.journal.getRange")]
    public async Task<ActionResult<MRange<MJournalInfo>>> GetRange(
        [FromQuery] int skip,
        [FromQuery] int take,
        [FromBody] VJournalFilter? filter = null)
    {
        var result = await _journal.GetRangeAsync(skip, take, filter);
        return Ok(result);
    }

    /// <summary>
    /// Returns a single journal entry by EventId.
    /// </summary>
    [HttpPost("api.user.journal.getSingle")]
    public async Task<ActionResult<MJournal>> GetSingle([FromQuery] long id)
    {
        var entry = await _journal.GetSingleAsync(id);
        return entry is null ? NotFound() 
                                : Ok(entry);
    }
}
