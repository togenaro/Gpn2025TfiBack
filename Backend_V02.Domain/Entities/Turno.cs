using System;

namespace Backend_V02.Domain.Entities;

public class Turno : EntityBase
{
    public Guid PacienteId { get; set; }
    public Guid EspecialistaId { get; set; }
    public DateTime FechaHora { get; set; }
    public EstadoTurno Estado { get; set; }

}
