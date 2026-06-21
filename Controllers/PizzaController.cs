using ContosoPizza.Models;
using ContosoPizza.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class PizzaController : ControllerBase
{
    private readonly ILogger<PizzaController> _logger;
    public PizzaController(ILogger<PizzaController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Pizza>> GetAllPizzas()
    {
        return PizzaService.GetAll();
    }

    [HttpGet("{id}")]
    public ActionResult<Pizza> GetPizzaById(int id)
    {
        var pizza = PizzaService.Get(id);

        if (pizza == null)
            return NotFound();

        return pizza;
    }

    [HttpPost]
    public IActionResult CreatePizza(Pizza pizzaToCreate)
    {
        PizzaService.Add(pizzaToCreate);
        
        return CreatedAtAction(nameof(GetPizzaById), new { id = pizzaToCreate.Id }, pizzaToCreate);
    }

    [HttpPut("{id}")]
    public IActionResult UpdatePizza(int id, Pizza pizza)
    {
        if (id != pizza.Id)
            return BadRequest();

        var existingPizza = PizzaService.Get(id);

        if (existingPizza is null)
            return NotFound();

        PizzaService.Update(pizza);

        return NoContent();   
    }

    [HttpDelete("{id}")]
    public IActionResult DeletePizza(int id)
    {
        var pizza = PizzaService.Get(id);

        if (pizza is null)
            return NotFound();

        PizzaService.Delete(id);

        return NoContent();
    }
}