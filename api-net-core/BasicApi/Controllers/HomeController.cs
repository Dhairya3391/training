using BasicApi.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BasicApi.Controllers;

/// <summary>Conventional routing: /, /Home and /Home/Index all reach this action.</summary>
public sealed class HomeController(IHostEnvironment environment) : Controller
{
    public IActionResult Index() => Json(new AppInfo(
        "Appraisal Portal API (.NET Core)",
        environment.EnvironmentName,
        "/openapi/v1.json",
        "/scalar/v1",
        "POST /api/v1/auth/login (jr, sr, tl, pl — pass123)"));
}
