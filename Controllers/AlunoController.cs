using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("aluno")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno { Id = 1, Nome = "João", Idade = 20 },
            new Aluno { Id = 2, Nome = "Maria", Idade = 22 }
        };

        [HttpGet("ObterTodosOsAlunos")]
        public ActionResult<IEnumerable<Aluno>> Get()
        {
            return Ok(alunos);
        }
    }
}