using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Data;

namespace PlusWebApi.Controllers;

[ApiController]
[Route("api/billing-users")]
public sealed class BillingUsersController(PlusDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> FindUsers([FromQuery] string? search, CancellationToken token)
    {
        var query = search?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(query)) return Ok(Array.Empty<object>());
        if (query.Length > 80) return BadRequest(new ProblemDetails { Title = "Enter a shorter user search." });

        var users = await dbContext.TUsers.AsNoTracking()
            .Where(user => user.FUserId != "" &&
                (user.FUserId.ToUpper().Contains(query) || user.FUserName.ToUpper().Contains(query)))
            .OrderByDescending(user => user.FUserId.ToUpper() == query)
            .ThenBy(user => user.FUserName).ThenBy(user => user.FUserId)
            .Select(user => new { id = user.FUserId.Trim(), name = user.FUserName.Trim() })
            .Take(12).ToListAsync(token);
        return Ok(users);
    }
}
