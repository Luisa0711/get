using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("livro")]
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>()
        {
            new Livro { Id = 1, Nome = "Clean Code" },
            new Livro { Id = 2, Nome = "Dom Casmurro" },
            new Livro { Id = 3, Nome = "O Hobbit" },
            new Livro { Id = 4, Nome = "a empregada" },
            new Livro { Id = 5, Nome = "noiva" }
        };

        [HttpGet]
        public ActionResult<string> Get()
        {
            return Ok($"{livros[1].Nome}, {livros[2].Nome}, {livros[3].Nome}");
        }
    }
}