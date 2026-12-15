// Module: HomeController
// Purpose: serves API and environment information.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using Microsoft.AspNetCore.Mvc;

namespace BasicApi.Controllers;

public sealed class HomeController(IHostEnvironment environment) : Controller
{
    public IActionResult Index() => Json(new
    {
        name = "Appraisal Portal API",
        environment = environment.EnvironmentName,
        openApi = "/openapi/v1.json",
        documentation = "/scalar/v1"
    });
}
