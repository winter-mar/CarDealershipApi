using CarDealershipApi.DTOs;
using CarDealershipApi.Models;
using CarDealershipApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CarDealershipApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly ICarRepository _carRepository;

    public CarsController(ICarRepository carRepository) => _carRepository = carRepository;

    // GET: api/cars
    [HttpGet]
    public ActionResult<IEnumerable<Car>> GetAll() => Ok(_carRepository.GetAll());

    // GET: api/cars/5
    [HttpGet("{id:int}")]
    public ActionResult<Car> GetById(int id)
    {
        var car = _carRepository.GetById(id);
        return car is null ? NotFound() : Ok(car);
    }

    // POST: api/cars
    [HttpPost]
    public ActionResult<Car> Create([FromBody] CarInput input)
    {
        // Проверка ссылки на дилера
        if (input.DealerId.HasValue && !_carRepository.DealerExists(input.DealerId.Value))
        {
            ModelState.AddModelError(nameof(input.DealerId),
                $"Дилер с id={input.DealerId} не существует");
            return ValidationProblem(ModelState);
        }

        var created = _carRepository.Create(input);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/cars/5
    [HttpPut("{id:int}")]
    public ActionResult<Car> Update(int id, [FromBody] CarInput input)
    {
        if (input.DealerId.HasValue && !_carRepository.DealerExists(input.DealerId.Value))
        {
            ModelState.AddModelError(nameof(input.DealerId),
                $"Дилер с id={input.DealerId} не существует");
            return ValidationProblem(ModelState);
        }

        var updated = _carRepository.Update(id, input);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE: api/cars/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var ok = _carRepository.Delete(id);
        return ok ? NoContent() : NotFound();
    }
}
