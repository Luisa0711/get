using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("cidade")]
    public class CidadeController : ControllerBase
    {
        private static List<Cidade> cidades = new List<Cidade>()
        {
            new Cidade { Id = 1, Nome = "Caxias do Sul" },
            new Cidade { Id = 2, Nome = "Flores da Cunha" },
            new Cidade { Id = 3, Nome = "São Francisco" },
            new Cidade { Id = 4, Nome = "Los Angeles" },
            new Cidade { Id = 5, Nome = "Gramado" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Cidade>> Get()
        {
            return Ok(cidades[0].Nome);
        }
    }
}
