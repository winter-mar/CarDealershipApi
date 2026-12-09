using System.ComponentModel.DataAnnotations;

namespace CarDealershipApi.DTOs;

public class CarInput
{
    [Required(ErrorMessage = "Поле Firm обязательно")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Firm: от 1 до 50 символов")]
    public string Firm { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле Model обязательно")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Model: от 1 до 50 символов")]
    public string Model { get; set; } = string.Empty;

    // Год: разумный диапазон для автомобилей
    [Range(1900, 2100, ErrorMessage = "Year должен быть в диапазоне 1900..2100")]
    public int Year { get; set; }

    // Мощность: от 1 до 2000 л.с.
    [Range(1, 2000, ErrorMessage = "Power должен быть в диапазоне 1..2000")]
    public int Power { get; set; }

    [Required(ErrorMessage = "Поле Color обязательно")]
    [StringLength(30, MinimumLength = 1, ErrorMessage = "Color: от 1 до 30 символов")]
    public string Color { get; set; } = string.Empty;

    // Цена: от 1 до 100 000 000 (защита от опечаток вроде 3 000 000 000)
    [Range(1, 100_000_000, ErrorMessage = "Price должен быть в диапазоне 1..100000000")]
    public int Price { get; set; }

    // Ссылка на дилера — необязательная, но если задана, должна существовать
    public int? DealerId { get; set; }
}
