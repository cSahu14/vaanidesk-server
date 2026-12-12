using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using vani_desk.Models;
using vani_desk.Options;
using vani_desk.Routes;

namespace vani_desk.Controllers;

[ApiController]
[Route(ApiRoutes.Prefix + "/health")]
public class HealthCheckController : ControllerBase
{
    private readonly AppOption _app;

    public HealthCheckController(IOptions<AppOption> option)
    {
        _app = option.Value;
    }


    [HttpGet]
    public ActionResult<HealthResponse> HealthCheck()
    {
        return Ok(new HealthResponse("Healthy", _app.Name, _app.Version, DateTime.UtcNow));
    }

}
