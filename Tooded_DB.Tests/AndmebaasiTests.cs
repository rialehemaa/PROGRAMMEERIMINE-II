using Microsoft.EntityFrameworkCore;

namespace Tooded_DB.Tests;

public class AndmebaasiTests : AndmebaasiTest
{
    [Fact]
    public void Toode_IlmaPildita_Salvestub()
    {
        var joogid = new Kategooria { Kategooria_nimetus = "Joogid" };
        Db.Kategooriatabel.Add(joogid);
        Db.SaveChanges();

        var vesi = new Toode { Toodenimetus = "Vesi", Kogus = 10, Hind = 0.99m, KategooriaId = joogid.Id };

        Db.Toodetabel.Add(vesi);
        Db.SaveChanges();

        Assert.Equal(1, Db.Toodetabel.Count());
        Assert.Null(Db.Toodetabel.Single().Pilt);
    }

    [Fact]
    public void Toode_OlematuKategooria_AnnabVea()
    {
        var toode = new Toode { Toodenimetus = "Viga", Kogus = 1, Hind = 1m, KategooriaId = 99 };
        Db.Toodetabel.Add(toode);

        // Välisvõti: kategooriat 99 ei ole
        Assert.Throws<DbUpdateException>(() => Db.SaveChanges());
    }

    [Fact]
    public void Kasutaja_SamaNimiKahesti_AnnabVea()
    {
        Db.Kasutajad.Add(new Kasutaja { Kasutajanimi = "sama", ParoolHash = "x", Roll = Rollid.Muuja });
        Db.Kasutajad.Add(new Kasutaja { Kasutajanimi = "sama", ParoolHash = "y", Roll = Rollid.Muuja });

        // Unikaalne indeks: e.HasIndex(k => k.Kasutajanimi).IsUnique()
        Assert.Throws<DbUpdateException>(() => Db.SaveChanges());
    }

    [Fact]
    public void Kategooria_Include_LaebKaTooted()
    {
        var joogid = new Kategooria { Kategooria_nimetus = "Joogid" };
        Db.Toodetabel.Add(new Toode { Toodenimetus = "Mahl", Kogus = 5, Hind = 1.50m, Kategooria = joogid });
        Db.SaveChanges();
        Db.ChangeTracker.Clear(); // unustab mälus olevad objektid, et lugeda päriselt andmebaasist

        var leitud = Db.Kategooriatabel.Include(k => k.Tooded).Single(k => k.Id == joogid.Id);

        Assert.Single(leitud.Tooded);
        Assert.Equal("Mahl", leitud.Tooded.First().Toodenimetus);
    }
}
