using Microsoft.AspNetCore.Mvc;

namespace QrBot.Controllers;

[Route("/{action}")]
public class MainController : Controller
{
    public async Task<IActionResult> Generate200()
    {
        return Ok();
    }
}