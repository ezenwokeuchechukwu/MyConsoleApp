using Microsoft.AspNetCore.Mvc;
using PizzaApi.Models;

namespace PizzaApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PizzaController : ControllerBase
    {
        private static List<Pizza> Pizzas = new()
        {
            new Pizza { Id = 1, Name = "Classic Italian", IsGlutenFree = false },
            new Pizza { Id = 2, Name = "Veggie", IsGlutenFree = true },
            new Pizza { Id = 3, Name = "Hawaiian", IsGlutenFree = false },

            // ✅ REQUIRED EXTRA RECORD
            new Pizza { Id = 4, Name = "Pepperoni", IsGlutenFree = false }
        };

        [HttpGet]
        public IEnumerable<Pizza> Get()
        {
            return Pizzas;
        }
    }
}
