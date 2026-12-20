
using System.ComponentModel.DataAnnotations;

namespace TollService.API.DTOs;

public class UpdateVehicleDto
{
    [Required(ErrorMessage = "A placa é obrigatória.")]
    [RegularExpression(
    @"^[A-Za-z]{3}[0-9][A-Za-z0-9][0-9]{2}$",
    ErrorMessage = "A placa deve estar em um formato válido."
)]
    public string Plate { get; set; } = string.Empty;

    [Required(ErrorMessage = "O modelo é obrigatório.")]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = "A categoria é obrigatória.")]
    public string Category { get; set; } = string.Empty;
}
