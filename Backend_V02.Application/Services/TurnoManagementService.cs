using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend_V02.Application.Dtos;
using Backend_V02.Domain.Entities;
using Backend_V02.Domain.Interfaces;

namespace Backend_V02.Application.Services;

public class TurnoManagementService
{
    private readonly IRepository _repository;

    public TurnoManagementService(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<TurnoDto> CreateTurno(TurnoDto dto)
    {
        var turno = new Turno
        {
            PacienteId = dto.PacienteId,
            EspecialistaId = dto.EspecialistaId,
            FechaHora = dto.FechaHora,
            Estado = dto.Estado
        };

        await _repository.Add(turno);
        dto.Id = turno.Id;
        return dto;
    }

    public async Task<List<TurnoDto>> GetAllTurnos()
    {
        var turnos = await _repository.GetAll<Turno>();
        return turnos?.Select(t => new TurnoDto
        {
            Id = t.Id,
            PacienteId = t.PacienteId,
            EspecialistaId = t.EspecialistaId,
            FechaHora = t.FechaHora,
            Estado = t.Estado
        }).ToList() ?? new List<TurnoDto>();
    }

    public async Task<TurnoDto?> GetTurnoById(Guid id)
    {
        var t = await _repository.GetById<Turno>(id);
        if (t == null) return null;

        return new TurnoDto
        {
            Id = t.Id,
            PacienteId = t.PacienteId,
            EspecialistaId = t.EspecialistaId,
            FechaHora = t.FechaHora,
            Estado = t.Estado
        };
    }

    public async Task UpdateTurno(Guid id, TurnoDto dto)
    {
        var turno = await _repository.GetById<Turno>(id);
        if (turno != null)
        {
            turno.FechaHora = dto.FechaHora;
            turno.Estado = dto.Estado;
            // Update other fields as necessary
            await _repository.Update(turno);
        }
    }

    public async Task DeleteTurno(Guid id)
    {
        var turno = await _repository.GetById<Turno>(id);
        if (turno != null)
        {
            await _repository.Delete(turno);
        }
    }
}
