using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProdutoController: ControllerBase
    {
        private static List<Produtos> produtos = new List<Produtos>()
    {
       new Produtos{Id=1, Nome=" Notebook ", Preco=3500},
       new Produtos{Id=2, Nome=" Mouse ", Preco=50},
    };
    [HttpGet("ObterTodosOsProdutos")]
    public ActionResult<IEnumerable<Produtos>> GetTodos()
        {
            return Ok(produtos);
        }
}
}