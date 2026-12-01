using Biblio;
using System.Text.Json;

namespace TestUnitarios;

[Trait("Category", "Unit")]
public class TestUnidadPuraPlantilla
{
    [Fact]
    public void PuntajeFecha_DeberiaSumarSoloLasPuntuacionesDeTitulares()
    {
        var plantilla = new Plantilla
        {
            detalles =
            [
                new PlantillaFutbolista
                {
                    futbolistaTitular = true,
                    futbolista = new Futbolista
                    {
                        puntuaciones = [new Puntuacion { nroFecha = 1, puntuacion = 8.4m }]
                    }
                },
                new PlantillaFutbolista
                {
                    futbolistaTitular = false,
                    futbolista = new Futbolista
                    {
                        puntuaciones = [new Puntuacion { nroFecha = 1, puntuacion = 9m }]
                    }
                },
                new PlantillaFutbolista { futbolistaTitular = true }
            ]
        };

        Assert.Equal(8.4m, plantilla.PuntajeFecha(1));
    }

    [Fact]
    public void PuntajeFecha_DeberiaSumarVariosTitularesDeLaJornadaSolicitada()
    {
        var plantilla = new Plantilla
        {
            detalles =
            [
                new PlantillaFutbolista
                {
                    futbolistaTitular = true,
                    futbolista = new Futbolista
                    {
                        puntuaciones =
                        [
                            new Puntuacion { nroFecha = 1, puntuacion = 8.4m },
                            new Puntuacion { nroFecha = 2, puntuacion = 7m }
                        ]
                    }
                },
                new PlantillaFutbolista
                {
                    futbolistaTitular = true,
                    futbolista = new Futbolista
                    {
                        puntuaciones = [new Puntuacion { nroFecha = 1, puntuacion = 6.5m }]
                    }
                }
            ]
        };

        Assert.Equal(14.9m, plantilla.PuntajeFecha(1));
    }

    [Fact]
    public void PuntajeFecha_SinDetalles_DeberiaRetornarCero()
    {
        Assert.Equal(0m, new Plantilla().PuntajeFecha(1));
    }

    [Fact]
    public void PlantillaCreacion_DeberiaInicializarYConservarSusPropiedades()
    {
        var plantilla = new PlantillaCreacion();

        Assert.Equal(string.Empty, plantilla.nombreP);
        Assert.Equal((ushort)0, plantilla.idUsuario);

        plantilla.nombreP = "Plantilla de prueba";
        plantilla.idUsuario = 2;

        Assert.Equal("Plantilla de prueba", plantilla.nombreP);
        Assert.Equal((ushort)2, plantilla.idUsuario);
        Assert.Equal((byte)20, new Plantilla().maxFutbolistas);
    }

    [Fact]
    public void PlantillaSalida_DeberiaIncluirIdSoloEnLaPlantillaYNoEnDetalles()
    {
        var salida = new PlantillaSalida
        {
            idPlantilla = 1,
            detalles =
            [
                new PlantillaFutbolistaSalida
                {
                    idFutbolista = 10,
                    futbolistaTitular = true,
                    nombreFutbolista = "Jugador"
                }
            ]
        };

        using var documento = JsonDocument.Parse(JsonSerializer.Serialize(salida));
        var plantillaJson = documento.RootElement;
        var detalleJson = plantillaJson.GetProperty("detalles")[0];

        Assert.True(plantillaJson.TryGetProperty("idPlantilla", out _));
        Assert.False(detalleJson.TryGetProperty("idPlantilla", out _));
    }
}
