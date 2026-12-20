
using TollService.API.DTOs;
using TollService.API.Models;

namespace TollService.API.Interfaces;

public interface IVehicleService
{
    Vehicle? RegisterVehicle(Vehicle vehicle);

    List<Vehicle> GetAllVehicles();

    Vehicle? GetVehicleById(int id);

    Vehicle? UpdateVehicle(int id, UpdateVehicleDto dto);

    bool DeleteVehicle(int id);
}