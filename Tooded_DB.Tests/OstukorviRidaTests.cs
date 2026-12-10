namespace Tooded_DB.Tests;

public class OstukorviRidaTests
{
    [Fact]
    public void KogusTekst_AllaKilo_NaitabGramme()
    {
        // Arrange
        var rida = new OstukorviRida { Toode = "Juust", Uhik = "kg", Kogus = 0.25m, Hind = 12.00m };

        // Act
        string tekst = rida.KogusTekst;

        // Assert
        Assert.Equal("250 g", tekst);
    }

    [Fact]
    public void Summa_SoodusegaRida_LahutabSooduse()
    {
        // 3 × 2,00 = 6,00 (Brutto), soodus 1,00 → maksta 5,00
        var rida = new OstukorviRida { Toode = "Piim", Hind = 2.00m, Kogus = 3, Soodus = 1.00m };

        Assert.Equal(6.00m, rida.Brutto);
        Assert.Equal(5.00m, rida.Summa);
    }

    [Fact]
    public void HindTekst_Kilohind_LisabKg()
    {
        var rida = new OstukorviRida { Toode = "Juust", Uhik = "kg", Hind = 2.5m };

        Assert.Equal("2,50/kg", rida.HindTekst);
    }
}
