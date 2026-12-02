using Biblio;
using System.Text.Json;

namespace TestUnitarios;

[Trait("Category", "Unit")]
public class TestUnidadPuraPlantillaFutbolista
{
    [Fact]
    public void PlantillaFutbolistaCreacion_DeberiaInicializarYConservarSusPropiedades()
    {
        var detalle = new PlantillaFutbolistaCreacion();

        Assert.Equal(JsonValueKind.Undefined, detalle.idPlantilla.ValueKind);
        Assert.Equal(JsonValueKind.Undefined, detalle.idFutbolista.ValueKind);
        Assert.Equal(JsonValueKind.Undefined, detalle.futbolistaTitular.ValueKind);

        using var valores = JsonDocument.Parse("[2,3,true]");
        detalle.idPlantilla = valores.RootElement[0].Clone();
        detalle.idFutbolista = valores.RootElement[1].Clone();
        detalle.futbolistaTitular = valores.RootElement[2].Clone();

        Assert.Equal((uint)2, detalle.idPlantilla.GetUInt32());
        Assert.Equal((ushort)3, detalle.idFutbolista.GetUInt16());
        Assert.True(detalle.futbolistaTitular.GetBoolean());

        var json = JsonSerializer.Serialize(detalle, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var documento = JsonDocument.Parse(json);
        var propiedades = documento.RootElement.EnumerateObject()
            .Select(propiedad => propiedad.Name)
            .OrderBy(nombre => nombre)
            .ToArray();

        Assert.Equal(new[] { "futbolistaTitular", "idFutbolista", "idPlantilla" }, propiedades);
    }

}
