
namespace TollService.API.Models;

public class Vehicle
{
    public int Id { get; set; }

    public string Plate { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;
}
