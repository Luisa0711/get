using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private static List<Usuario> usuarios = new List<Usuario>()
        {
            new Usuario { Nome = "Thiago", Idade = 30 }
        };

        [HttpGet("ObterTodosOsUsuarios")]
        public ActionResult<IEnumerable<Usuario>> GetTodos()
        {
            return Ok(usuarios);
        }
    }
}