using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend_V02.Application.Dtos;
using Backend_V02.Domain.Entities;
using Backend_V02.Domain.Interfaces;

namespace Backend_V02.Application.Services;

public class PacienteManagementService
{
    private readonly IRepository _repository;

    public PacienteManagementService(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<PacienteDto> CreatePaciente(PacienteDto dto)
    {
        var paciente = new Paciente
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Dni = dto.Dni,
            Email = dto.Email,
            Telefono = dto.Telefono,
            ObraSocial = dto.ObraSocial
        };

        await _repository.Add(paciente);
        dto.Id = paciente.Id;
        return dto;
    }

    public async Task<List<PacienteDto>> GetAllPacientes()
    {
        var pacientes = await _repository.GetAll<Paciente>();
        return pacientes?.Select(p => new PacienteDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Apellido = p.Apellido,
            Dni = p.Dni,
            Email = p.Email,
            Telefono = p.Telefono,
            ObraSocial = p.ObraSocial
        }).ToList() ?? new List<PacienteDto>();
    }

    public async Task<PacienteDto?> GetPacienteById(Guid id)
    {
        var p = await _repository.GetById<Paciente>(id);
        if (p == null) return null;

        return new PacienteDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Apellido = p.Apellido,
            Dni = p.Dni,
            Email = p.Email,
            Telefono = p.Telefono,
            ObraSocial = p.ObraSocial
        };
    }

    public async Task UpdatePaciente(Guid id, PacienteDto dto)
    {
        var paciente = await _repository.GetById<Paciente>(id);
        if (paciente != null)
        {
            paciente.Nombre = dto.Nombre;
            paciente.Apellido = dto.Apellido;
            paciente.Dni = dto.Dni;
            paciente.Email = dto.Email;
            paciente.Telefono = dto.Telefono;
            paciente.ObraSocial = dto.ObraSocial;
            await _repository.Update(paciente);
        }
    }

    public async Task DeletePaciente(Guid id)
    {
        var paciente = await _repository.GetById<Paciente>(id);
        if (paciente != null)
        {
            await _repository.Delete(paciente);
        }
    }
}
