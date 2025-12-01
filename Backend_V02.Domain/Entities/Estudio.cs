using System.Text.Json.Serialization;

namespace Backend_V02.Domain.Entities;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Estudio
{
    EcoDopplerColor,
    Ecografia5D,
    EcografiaGeneral,
    MamografiaDigital,
    MedicinaNuclear,
    RadiologiaDigital,
    ResonanciaMagnetica,
    TomografiaMulticorte
}
