using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("mensagem")]
    public class MensagemController : ControllerBase
    {
  
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Bem-vindo à API .NET 8.");
        }
    }
}