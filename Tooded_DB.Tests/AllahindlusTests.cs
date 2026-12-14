namespace Tooded_DB.Tests;

public class AllahindlusTests
{
    private static readonly DateTime Eile = DateTime.Today.AddDays(-1);
    private static readonly DateTime Homme = DateTime.Today.AddDays(1);

    // ---- toote protsentsoodus ----

    [Fact]
    public void HindPraegu_SoodusKehtib_AnnabAlandatudHinna()
    {
        var toode = new Toode { Toodenimetus = "Piim", Hind = 2.00m, Soodus = 25, SoodusAlates = Eile, SoodusKuni = Homme };

        decimal hind = Allahindlus.HindPraegu(toode);

        Assert.Equal(1.50m, hind);
    }

    [Fact]
    public void HindPraegu_SoodusAegunud_AnnabTavahinna()
    {
        var toode = new Toode { Toodenimetus = "Piim", Hind = 2.00m, Soodus = 25, SoodusKuni = Eile };

        Assert.Equal(2.00m, Allahindlus.HindPraegu(toode));
    }

    [Fact]
    public void SoodusKehtib_SoodusAlgabHomme_False()
    {
        var toode = new Toode { Toodenimetus = "Piim", Hind = 2.00m, Soodus = 25, SoodusAlates = Homme };

        Assert.False(Allahindlus.SoodusKehtib(toode));
    }

    // ---- komplektid (Arvuta) ----

    private static OstukorviRida Rida(int toodeId, string nimi, decimal hind, decimal kogus) =>
        new OstukorviRida { ToodeId = toodeId, Toode = nimi, Hind = hind, HindSoodus = hind, Kogus = kogus };

    [Fact]
    public void Arvuta_Osta2Saa1Tasuta_AnnabUheTasuta()
    {
        // 3 tk × 2,00; pakkumine "osta 2, saa 1 tasuta" → 1 tk tasuta = 2,00 soodust
        var read = new List<OstukorviRida> { Rida(1, "Sai", 2.00m, 3) };
        var pakkumine = new Pakkumine { Tuup = PakkumiseTuubid.OstaSaaTasuta, ToodeId = 1, Kogus = 2, Tasuta = 1, Alates = Eile, Kuni = Homme };

        Allahindlus.Arvuta(read, new[] { pakkumine });

        Assert.Equal(2.00m, read[0].Soodus);
        Assert.Equal(4.00m, read[0].Summa);
    }

    [Fact]
    public void Arvuta_KomplektHind_3tk5Euroga()
    {
        // 3 tk × 2,00 = 6,00; komplekt "3 tk hinnaga 5 €" → soodus 1,00
        var read = new List<OstukorviRida> { Rida(1, "Jogurt", 2.00m, 3) };
        var pakkumine = new Pakkumine { Tuup = PakkumiseTuubid.KomplektHind, ToodeId = 1, Kogus = 3, KomplektHind = 5.00m, Alates = Eile, Kuni = Homme };

        Allahindlus.Arvuta(read, new[] { pakkumine });

        Assert.Equal(1.00m, read[0].Soodus);
    }

    [Fact]
    public void Arvuta_TeineToodeProtsendiga()
    {
        // ostad toote A (Id 1) → toode B (Id 2) −50 %: 2,00 × 50 % = 1,00
        var read = new List<OstukorviRida> { Rida(1, "Kohv", 3.00m, 1), Rida(2, "Küpsised", 2.00m, 1) };
        var pakkumine = new Pakkumine
        {
            Tuup = PakkumiseTuubid.TeineProtsent, ToodeId = 1, Toode = new Toode { Toodenimetus = "Kohv" },
            Toode2Id = 2, Protsent = 50, Alates = Eile, Kuni = Homme
        };

        Allahindlus.Arvuta(read, new[] { pakkumine });

        Assert.Equal(0m, read[0].Soodus);     // A ise soodust ei saa
        Assert.Equal(1.00m, read[1].Soodus);  // B −50 %
    }

    [Fact]
    public void Arvuta_AegunudPakkumine_EiAnnaSoodust()
    {
        var read = new List<OstukorviRida> { Rida(1, "Jogurt", 2.00m, 3) };
        var pakkumine = new Pakkumine
        {
            Tuup = PakkumiseTuubid.KomplektHind, ToodeId = 1, Kogus = 3, KomplektHind = 5.00m,
            Alates = DateTime.Today.AddDays(-10), Kuni = Eile
        };

        Allahindlus.Arvuta(read, new[] { pakkumine });

        Assert.Equal(0m, read[0].Soodus);
    }
}
