namespace Biblio;

using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;

public class PlantillaFutbolista
{
    
    public uint idPlantilla { get; set; }
  
    public ushort idFutbolista { get; set; }
    public bool futbolistaTitular { get; set; }
    
    public string nombreFutbolista { get; set; } = string.Empty;

    // Propiedad de navegación vital para calcular el puntaje
    [JsonIgnore]
    public Futbolista? futbolista { get; set; }
}

public class PlantillaFutbolistaCreacion
{
    public JsonElement idPlantilla { get; set; }
    public JsonElement idFutbolista { get; set; }
    public JsonElement futbolistaTitular { get; set; }
    
}

public class PlantillaFutbolistaSalida
{
    public ushort idFutbolista { get; set; }
    public bool futbolistaTitular { get; set; }
    public string nombreFutbolista { get; set; } = string.Empty;
}
