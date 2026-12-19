using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestAPI.Models;
using RestAPI.Data;

namespace RestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PageController : ControllerBase
{
    [HttpGet("/User")]
    public IActionResult getUser()
    {
        var data = DbDataReader();
    }
}
