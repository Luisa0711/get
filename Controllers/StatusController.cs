using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("status")]

    public class StatusController : ControllerBase
    {  
        [HttpGet]
        public ActionResult Get()
        {
            return Ok("API Online");
        }
    }
}