using Biblio;
using Biblio.IRepo;
using Moq;
using Servicios;

namespace GranDTApi.Tests.Services;

public class ServiciosPlantillaTests
{
    private readonly Mock<IRepoPlantilla> _repoPlantillaMock = new();
    private readonly ServiciosPlantilla _serviciosPlantilla;

    public ServiciosPlantillaTests()
    {
        _serviciosPlantilla = new ServiciosPlantilla(_repoPlantillaMock.Object);
    }

    [Fact]
    public void Agregar_PlantillaValida_DevuelvePlantillaCreada()
    {
        var plantilla = new Plantilla
        {
            nombreP = "  Mi plantilla  ",
            presupuesto = 100m,
            cantFutbolista = 20
        };
        _repoPlantillaMock.Setup(repo => repo.Agregar(plantilla)).Returns(plantilla);

        var resultado = _serviciosPlantilla.Agregar(plantilla);

        Assert.Same(plantilla, resultado);
        Assert.Equal("Mi plantilla", plantilla.nombreP);
        _repoPlantillaMock.Verify(repo => repo.Agregar(plantilla), Times.Once);
    }

    [Fact]
    public void Agregar_NombreVacio_LanzaArgumentExceptionSinLlamarAlRepositorio()
    {
        var plantilla = new Plantilla { nombreP = " " };

        var excepcion = Assert.Throws<ArgumentException>(() => _serviciosPlantilla.Agregar(plantilla));

        Assert.StartsWith("La plantilla debe tener un nombre.", excepcion.Message);
        _repoPlantillaMock.Verify(repo => repo.Agregar(It.IsAny<Plantilla>()), Times.Never);
    }

    [Fact]
    public void Agregar_MontoNegativo_LanzaArgumentExceptionSinLlamarAlRepositorio()
    {
        var plantilla = new Plantilla
        {
            nombreP = "Mi plantilla",
            presupuesto = -1m,
            cantFutbolista = 20
        };

        var excepcion = Assert.Throws<ArgumentException>(() => _serviciosPlantilla.Agregar(plantilla));

        Assert.StartsWith("El presupuesto no puede ser negativo.", excepcion.Message);
        _repoPlantillaMock.Verify(repo => repo.Agregar(It.IsAny<Plantilla>()), Times.Never);
    }

    [Fact]
    public void Agregar_CantidadMaximaDeFutbolistasFueraDeRango_LanzaArgumentException()
    {
        var plantilla = new Plantilla
        {
            nombreP = "Mi plantilla",
            presupuesto = 100m,
            cantFutbolista = 21
        };

        var excepcion = Assert.Throws<ArgumentException>(() => _serviciosPlantilla.Agregar(plantilla));

        Assert.StartsWith("La cantidad máxima de futbolistas por plantilla debe ser entre 1 y 20.", excepcion.Message);
        _repoPlantillaMock.Verify(repo => repo.Agregar(It.IsAny<Plantilla>()), Times.Never);
    }

    [Fact]
    public void ObtenerTodos_ExistenPlantillas_DevuelveColeccionCompleta()
    {
        var plantillas = new List<Plantilla>
        {
            new() { idPlantilla = 1, nombreP = "Titulares" },
            new() { idPlantilla = 2, nombreP = "Suplentes" }
        };
        _repoPlantillaMock.Setup(repo => repo.ObtenerTodos()).Returns(plantillas);

        var resultado = _serviciosPlantilla.ObtenerTodos();

        Assert.Equal(plantillas, resultado);
        _repoPlantillaMock.Verify(repo => repo.ObtenerTodos(), Times.Once);
    }

    [Fact]
    public void ObtenerPorId_PlantillaExiste_DevuelvePlantilla()
    {
        const ushort idBuscado = 7;
        var plantilla = new Plantilla { idPlantilla = (byte)idBuscado, nombreP = "Titulares" };
        _repoPlantillaMock.Setup(repo => repo.ObtenerPorId(idBuscado)).Returns(plantilla);

        var resultado = _serviciosPlantilla.ObtenerPorId(idBuscado);

        Assert.Same(plantilla, resultado);
        _repoPlantillaMock.Verify(repo => repo.ObtenerPorId(idBuscado), Times.Once);
    }

    [Fact]
    public void ObtenerValidez_Composicion4x4x2Completa_DevuelvePresupuestoYValida()
    {
        var plantilla = new Plantilla
        {
            idPlantilla = 13,
            presupuesto = 50000000m,
            detalles =
            [
                CrearDetalle(1, true, 1000000m),
                .. Enumerable.Repeat(0, 4).Select(_ => CrearDetalle(2, true, 1000000m)),
                .. Enumerable.Repeat(0, 4).Select(_ => CrearDetalle(3, true, 1000000m)),
                .. Enumerable.Repeat(0, 2).Select(_ => CrearDetalle(4, true, 1000000m)),
                CrearDetalle(4, false, 1000000m)
            ]
        };
        _repoPlantillaMock.Setup(repo => repo.ObtenerPorId(13)).Returns(plantilla);

        var resultado = _serviciosPlantilla.ObtenerValidez(13);

        Assert.NotNull(resultado);
        Assert.True(resultado.esValida);
        Assert.Empty(resultado.errores);
        Assert.Equal(50000000m, resultado.presupuestoDisponible);
        Assert.Equal(12000000m, resultado.presupuestoConsumido);
        Assert.Equal(12, resultado.cantidadFutbolistas);
        Assert.Equal(11, resultado.cantidadTitulares);
        Assert.Equal(1, resultado.arqueros);
        Assert.Equal(4, resultado.defensores);
        Assert.Equal(4, resultado.mediocampistas);
        Assert.Equal(2, resultado.delanteros);
    }

    [Fact]
    public void ObtenerValidez_ComposicionIncompleta_DevuelveErrores()
    {
        var plantilla = new Plantilla
        {
            idPlantilla = 13,
            detalles = [CrearDetalle(1, true, 100m)]
        };
        _repoPlantillaMock.Setup(repo => repo.ObtenerPorId(13)).Returns(plantilla);

        var resultado = _serviciosPlantilla.ObtenerValidez(13);

        Assert.NotNull(resultado);
        Assert.False(resultado.esValida);
        Assert.Equal(3, resultado.errores.Count);
    }

    private static PlantillaFutbolista CrearDetalle(byte tipo, bool titular, decimal cotizacion) =>
        new()
        {
            futbolistaTitular = titular,
            futbolista = new Futbolista
            {
                idTipoFutbolista = tipo,
                cotizacion = cotizacion
            }
        };

    [Fact]
    public void ObtenerPuntajeFecha_IdYFechaValidos_DevuelvePuntajeDelRepositorio()
    {
        _repoPlantillaMock.Setup(repo => repo.ObtenerPuntajeFecha(7, 3)).Returns(18.5m);

        var resultado = _serviciosPlantilla.ObtenerPuntajeFecha(7, 3);

        Assert.Equal(18.5m, resultado);
    }

    [Fact]
    public void ObtenerPuntajeFecha_IdPlantillaInexistente_DevuelveNull()
    {
        _repoPlantillaMock.Setup(repo => repo.ObtenerPuntajeFecha(999, 3)).Returns((decimal?)null);

        var resultado = _serviciosPlantilla.ObtenerPuntajeFecha(999, 3);

        Assert.Null(resultado);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(7, 0)]
    [InlineData(7, 51)]
    public void ObtenerPuntajeFecha_ParametrosFueraDeRango_LanzaArgumentOutOfRangeException(
        uint idPlantilla,
        byte nroFecha)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _serviciosPlantilla.ObtenerPuntajeFecha(idPlantilla, nroFecha));
        _repoPlantillaMock.Verify(
            repo => repo.ObtenerPuntajeFecha(It.IsAny<uint>(), It.IsAny<byte>()),
            Times.Never);
    }

    [Fact]
    public void ObtenerTodoDelUsuario_PlantillaExiste_DevuelvePlantilla()
    {
        const ushort idUsuario = 7;
        var plantilla = new Plantilla { idPlantilla = 1, idUsuario = idUsuario, nombreP = "Titulares" };
        _repoPlantillaMock.Setup(repo => repo.ObtenerTodoDelUsuario(idUsuario)).Returns(plantilla);

        var resultado = _serviciosPlantilla.ObtenerTodoDelUsuario(idUsuario);

        Assert.Same(plantilla, resultado);
        _repoPlantillaMock.Verify(repo => repo.ObtenerTodoDelUsuario(idUsuario), Times.Once);
    }

    [Fact]
    public void Eliminar_IdValido_DevuelveResultadoDelRepositorio()
    {
        const ushort idAEliminar = 15;
        _repoPlantillaMock.Setup(repo => repo.Eliminar(idAEliminar)).Returns(true);

        var resultado = _serviciosPlantilla.Eliminar(idAEliminar);

        Assert.True(resultado);
        _repoPlantillaMock.Verify(repo => repo.Eliminar(idAEliminar), Times.Once);
    }

}
