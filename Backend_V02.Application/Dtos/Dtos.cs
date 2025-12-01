using System;
using Backend_V02.Domain.Entities;

namespace Backend_V02.Application.Dtos;

public class TurnoDto
{
    public Guid Id { get; set; }
    public Guid PacienteId { get; set; }
    public Guid EspecialistaId { get; set; }
    public DateTime FechaHora { get; set; }
    public EstadoTurno Estado { get; set; }
}

public class PacienteDto
{
    public Guid Id { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Dni { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? ObraSocial { get; set; }
}

public class EspecialistaDto
{
    public Guid Id { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public Estudio Especialidad { get; set; }
    public string? Matricula { get; set; }
}
