using CarDealershipApi.DTOs;
using CarDealershipApi.Models;
using CarDealershipApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CarDealershipApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DealersController : ControllerBase
{
    private readonly IDealerRepository _dealerRepository;

    public DealersController(IDealerRepository dealerRepository) => _dealerRepository = dealerRepository;

    // GET: api/dealers
    [HttpGet]
    public ActionResult<IEnumerable<Dealer>> GetAll() => Ok(_dealerRepository.GetAll());

    // GET: api/dealers/5
    [HttpGet("{id:int}")]
    public ActionResult<Dealer> GetById(int id)
    {
        var dealer = _dealerRepository.GetById(id);
        return dealer is null ? NotFound() : Ok(dealer);
    }

    // POST: api/dealers
    [HttpPost]
    public ActionResult<Dealer> Create([FromBody] DealerInput input)
    {
        var created = _dealerRepository.Create(input);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/dealers/5
    [HttpPut("{id:int}")]
    public ActionResult<Dealer> Update(int id, [FromBody] DealerInput input)
    {
        var updated = _dealerRepository.Update(id, input);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE: api/dealers/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        // 1) Если дилера нет — 404
        var dealer = _dealerRepository.GetById(id);
        if (dealer is null) return NotFound();

        // 2) Если у дилера есть машины — 409 Conflict (обоснование в отчёте)
        if (_dealerRepository.HasCars(id))
        {
            return Conflict(new
            {
                error = "Нельзя удалить дилера, у которого есть автомобили",
                dealerId = id,
                suggestion = "Сначала перепривяжите или удалите машины этого дилера"
            });
        }

        // 3) Иначе — удаляем
        _dealerRepository.Delete(id);
        return NoContent();
    }
}
