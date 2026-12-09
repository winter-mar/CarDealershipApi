using System.ComponentModel.DataAnnotations;

namespace CarDealershipApi.DTOs;

public class DealerInput
{
    [Required(ErrorMessage = "Поле Name обязательно")]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле City обязательно")]
    [StringLength(100, MinimumLength = 1)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле Address обязательно")]
    [StringLength(200, MinimumLength = 1)]
    public string Address { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Area { get; set; }

    [Range(0.0, 5.0, ErrorMessage = "Rating должен быть в диапазоне 0..5")]
    public double? Rating { get; set; }
}
