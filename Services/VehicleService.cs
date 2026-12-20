
using TollService.API.Data;
using TollService.API.DTOs;
using TollService.API.Interfaces;
using TollService.API.Models;

namespace TollService.API.Services;

public class VehicleService : IVehicleService
{
    private readonly ApplicationDbContext _context;

    public VehicleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public Vehicle? RegisterVehicle(Vehicle vehicle)
    {
        vehicle.Plate = vehicle.Plate.Trim().ToUpperInvariant();

        bool plateExists = _context.Vehicles.Any(v =>
            v.Plate == vehicle.Plate
        );

        if (plateExists)
            return null;

        _context.Vehicles.Add(vehicle);
        _context.SaveChanges();

        return vehicle;
    }

    public List<Vehicle> GetAllVehicles()
    {
        return _context.Vehicles.ToList();
    }

    public Vehicle? GetVehicleById(int id)
    {
        return _context.Vehicles.FirstOrDefault(v => v.Id == id);
    }

    public Vehicle? UpdateVehicle(int id, UpdateVehicleDto dto)
    {
        var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == id);

        if (vehicle == null)
            return null;

        string newPlate = dto.Plate.Trim().ToUpperInvariant();

        bool plateExists = _context.Vehicles.Any(v =>
            v.Id != id && v.Plate == newPlate
        );

        if (plateExists)
            return null;

        vehicle.Plate = newPlate;
        vehicle.Model = dto.Model;
        vehicle.Category = dto.Category;

        _context.SaveChanges();

        return vehicle;
    }

    public bool DeleteVehicle(int id)
    {
        var vehicle = _context.Vehicles.FirstOrDefault(v => v.Id == id);

        if (vehicle == null)
            return false;

        _context.Vehicles.Remove(vehicle);
        _context.SaveChanges();

        return true;
    }
}
