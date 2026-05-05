using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("filme")]
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme>()
        {
            new Filme { Id = 1, Nome = "How to Train Your Dragon" },
            new Filme { Id = 2, Nome = "Vingadores" },
            new Filme { Id = 3, Nome = "Matrix" },
            new Filme { Id = 4, Nome = "Interestelar" },
            new Filme { Id = 5, Nome = "Bob Esponja" }
        };

        [HttpGet]
        public ActionResult<string> Get()
        {
            return Ok($"{filmes[1].Nome}, {filmes[2].Nome}, {filmes[3].Nome}");
        }
    }
}