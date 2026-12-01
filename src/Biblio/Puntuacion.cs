namespace Biblio;

public class Puntuacion
{
    public uint idPuntuacion { get; set; }
    public ushort idFutbolista { get; set; }
    public decimal? puntuacion { get; set; }
    public byte? nroFecha { get; set; }

    
}

public class PuntuacionCreacion
{
    public decimal? puntuacion { get; set; }
    public byte? nroFecha { get; set; }
}

public class puntuacionSalida
{
    public ushort idFutbolista { get; set; }
    public decimal? puntuacion { get; set; }
    public byte? nroFecha { get; set; }
}