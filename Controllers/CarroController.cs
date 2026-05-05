using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;


namespace _05._05.Controllers
{
        [ApiController]
    [Route("carro")]
    public class CarroController : ControllerBase
    {
      
        private static List<Carro> carros = new List<Carro>()
        {
            new Carro { Id = 1, Marca = "civic", Ano = 2020 },
            new Carro { Id = 2, Marca = "Byd", Ano = 2026 },
            new Carro { Id = 3, Marca = "celta", Ano = 2018 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Carro>> Get()
        {
            return Ok(carros);
        }
    }
}
