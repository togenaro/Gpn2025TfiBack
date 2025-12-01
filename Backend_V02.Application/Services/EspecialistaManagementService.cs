using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend_V02.Application.Dtos;
using Backend_V02.Domain.Entities;
using Backend_V02.Domain.Interfaces;

namespace Backend_V02.Application.Services;

public class EspecialistaManagementService
{
    private readonly IRepository _repository;

    public EspecialistaManagementService(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<EspecialistaDto> CreateEspecialista(EspecialistaDto dto)
    {
        var especialista = new Especialista
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Especialidad = dto.Especialidad,
            Matricula = dto.Matricula
        };

        await _repository.Add(especialista);
        dto.Id = especialista.Id;
        return dto;
    }

    public async Task<List<EspecialistaDto>> GetAllEspecialistas()
    {
        var especialistas = await _repository.GetAll<Especialista>();
        return especialistas?.Select(e => new EspecialistaDto
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Apellido = e.Apellido,
            Especialidad = e.Especialidad,
            Matricula = e.Matricula
        }).ToList() ?? new List<EspecialistaDto>();
    }

    public async Task<EspecialistaDto?> GetEspecialistaById(Guid id)
    {
        var e = await _repository.GetById<Especialista>(id);
        if (e == null) return null;

        return new EspecialistaDto
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Apellido = e.Apellido,
            Especialidad = e.Especialidad,
            Matricula = e.Matricula
        };
    }

    public async Task UpdateEspecialista(Guid id, EspecialistaDto dto)
    {
        var especialista = await _repository.GetById<Especialista>(id);
        if (especialista != null)
        {
            especialista.Nombre = dto.Nombre;
            especialista.Apellido = dto.Apellido;
            especialista.Especialidad = dto.Especialidad;
            especialista.Matricula = dto.Matricula;
            await _repository.Update(especialista);
        }
    }

    public async Task DeleteEspecialista(Guid id)
    {
        var especialista = await _repository.GetById<Especialista>(id);
        if (especialista != null)
        {
            await _repository.Delete(especialista);
        }
    }
}
