using CarDealershipApi.DTOs;
using CarDealershipApi.Models;

namespace CarDealershipApi.Repositories;

public interface ICarRepository
{
    IEnumerable<Car> GetAll();
    Car? GetById(int id);

    // Lab 4
    Car Create(CarInput input);
    Car? Update(int id, CarInput input);
    bool Delete(int id);

    // Проверка существования дилера (нужна для валидации DealerId)
    bool DealerExists(int dealerId);
}
