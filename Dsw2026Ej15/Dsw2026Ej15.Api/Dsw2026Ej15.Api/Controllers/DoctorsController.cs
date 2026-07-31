using Microsoft.AspNetCore.Mvc;

namespace Dsw2026Ej15.Api.Controllers;



public class DoctorsController : ControllerBase 
{
    [HttpPost("doctors")]
    public async Task<IActionResult> CreateDoctor()
    {
        return Created(); 
    }
} 
