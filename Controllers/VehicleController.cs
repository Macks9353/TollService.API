using Microsoft.AspNetCore.Mvc;
using TollService.API.DTOs;
using TollService.API.Interfaces;
using TollService.API.Models;

namespace TollService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehicleController : ControllerBase
{
    private readonly IVehicleService _vehicleService;

    public VehicleController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    [HttpPost]
    public IActionResult Register(CreateVehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            Plate = dto.Plate,
            Model = dto.Model,
            Category = dto.Category
        };

        var registeredVehicle =
            _vehicleService.RegisterVehicle(vehicle);

        if (registeredVehicle == null)
        {
            return Problem(
                title: "Conflito no cadastro.",
                detail: "Já existe um veículo cadastrado com essa placa.",
                statusCode: StatusCodes.Status409Conflict
            );
        }

        return CreatedAtAction(
            nameof(GetAll),
            registeredVehicle
        );
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var vehicles = _vehicleService.GetAllVehicles();

        return Ok(vehicles);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var vehicle = _vehicleService.GetVehicleById(id);

        if (vehicle == null)
        {
            return Problem(
                title: "Veículo não encontrado.",
                detail: $"Não existe veículo cadastrado com o ID {id}.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        return Ok(vehicle);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateVehicleDto dto)
    {
        var updatedVehicle = _vehicleService.UpdateVehicle(id, dto);

        if (updatedVehicle == null)
        {
            var vehicleExists = _vehicleService.GetVehicleById(id);

            if (vehicleExists == null)
            {
                return NotFound(new
                {
                    message = "Veículo não encontrado."
                });
            }

            return Conflict(new
            {
                message = "Já existe outro veículo cadastrado com essa placa."
            });
        }

        return Ok(updatedVehicle);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _vehicleService.DeleteVehicle(id);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Veículo não encontrado."
            });
        }

        return NoContent();
    }
}
