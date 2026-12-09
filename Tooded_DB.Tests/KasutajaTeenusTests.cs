namespace Tooded_DB.Tests;

public class KasutajaTeenusTests : AndmebaasiTest
{
    private readonly KasutajaTeenus _teenus;

    public KasutajaTeenusTests()
    {
        Db.Kasutajad.Add(new Kasutaja
        {
            Kasutajanimi = "test",
            ParoolHash = PasswordHelper.Hash("salajane"),
            Roll = Rollid.Omanik
        });
        Db.SaveChanges();

        _teenus = new KasutajaTeenus(Db);
    }

    [Fact]
    public void LogiSisse_OigedAndmed_TagastabKasutaja()
    {
        var kasutaja = _teenus.LogiSisse("test", "salajane");

        Assert.NotNull(kasutaja);
        Assert.Equal(Rollid.Omanik, kasutaja.Roll);
    }

    [Fact]
    public void LogiSisse_ValeParool_TagastabNull()
    {
        Assert.Null(_teenus.LogiSisse("test", "vale"));
    }

    [Fact]
    public void LogiSisse_TundmatuKasutaja_TagastabNull()
    {
        Assert.Null(_teenus.LogiSisse("keegi", "salajane"));
    }

    [Fact]
    public void LogiSisse_SuuredTahedJaTuhikud_TootabKa()
    {
        var kasutaja = _teenus.LogiSisse(" TEST ", "salajane");

        Assert.NotNull(kasutaja);
    }
}
