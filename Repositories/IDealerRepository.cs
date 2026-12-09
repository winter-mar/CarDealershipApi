using CarDealershipApi.DTOs;
using CarDealershipApi.Models;

namespace CarDealershipApi.Repositories;

public interface IDealerRepository
{
    IEnumerable<Dealer> GetAll();
    Dealer? GetById(int id);

    Dealer Create(DealerInput input);
    Dealer? Update(int id, DealerInput input);

    // Возвращает (успех, код причины):
    //   успех=true  — удалено
    //   успех=false — не найдено ИЛИ есть машины (второй случай отличаем через HasCars)
    bool Delete(int id);

    // Есть ли у дилера машины?
    bool HasCars(int dealerId);
}
