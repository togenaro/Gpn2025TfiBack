using System.Collections.Generic;

namespace Backend_V02.Domain.Entities;

public class Paciente : EntityBase
{
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Dni { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? ObraSocial { get; set; }

}
