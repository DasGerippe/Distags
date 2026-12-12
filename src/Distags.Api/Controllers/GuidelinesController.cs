using Distags.Api.Contracts.Guidelines;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Distags.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class GuidelinesController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GuidelinesResponse?>> GetContributionGuidelines(CancellationToken cancellationToken = default)
    {
        await using Stream fileStream = new FileStream("contribution-guidelines.json", FileMode.Open, FileAccess.Read);
        GuidelinesResponse? guidelinesDto = await JsonSerializer.DeserializeAsync<GuidelinesResponse>(fileStream, cancellationToken: cancellationToken);
        return Ok(guidelinesDto);
    }
}
