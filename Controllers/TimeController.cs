using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;


namespace _05._05.Controllers
{
        [ApiController]
    [Route("time")]
    public class TimeController : ControllerBase
    {
      
        private static List<Time> Times = new List<Time>()
        {
            new Time { Id = 1, Nome = "Grêmio"},
            new Time { Id = 2, Nome = "Internacional"},
            new Time { Id = 3, Nome = "Juventude"},
            new Time { Id = 4, Nome = "caxias"}
        };

    [HttpGet]
    public ActionResult<string> Get()
    {
    return Ok($"{Times[0].Nome}, {Times[1].Nome}, {Times[2].Nome}");
    }
    }
}
