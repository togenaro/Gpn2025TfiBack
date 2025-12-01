using System.Collections.Generic;

namespace Backend_V02.Domain.Entities;

public class Especialista : EntityBase
{
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public Estudio Especialidad { get; set; }
    public string? Matricula { get; set; }

}
