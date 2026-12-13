using Distags.Api.Contracts.Configuration;
using Distags.Core;
using Distags.Core.Commands.SetMaintenance;
using Distags.Core.Queries.Maintenance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Distags.Contracts.Constants;

namespace Distags.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ConfigurationController : ControllerBase
{
    public async Task<ActionResult<ConfigurationResponse>> GetConfiguration(
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        ConfigurationResponse configuration = new ConfigurationResponse
        {
            MaintenanceActive = await requestDispatcher.DispatchAsync(new MaintenanceQuery(), cancellationToken),
        };

        return Ok(configuration);
    }

    [HttpPatch]
    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> PatchConfiguration(
        [FromBody] PatchConfigurationRequest apiSettings,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        if (apiSettings.MaintenanceActive != null)
        {
            SetMaintenanceCommand command = new SetMaintenanceCommand
            {
                MaintenanceActive = apiSettings.MaintenanceActive.Value,
            };
            await requestDispatcher.DispatchAsync(command, cancellationToken);
        }

        return NoContent();
    }
}
