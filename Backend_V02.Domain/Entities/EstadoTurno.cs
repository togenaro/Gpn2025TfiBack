using System.Text.Json.Serialization;

namespace Backend_V02.Domain.Entities;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EstadoTurno
{
    Pendiente,
    Realizado
}
