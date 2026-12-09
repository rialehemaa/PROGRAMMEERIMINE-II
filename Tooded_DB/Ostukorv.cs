using System.ComponentModel;

namespace Tooded_DB;

// Ostukorv: loogika on vormist (KassaForm) välja tõstetud, et seda saaks testida
public static class Ostukorv
{
    public static BindingList<OstukorviRida> Ridad { get; } = new BindingList<OstukorviRida>();

    public static decimal Kokku => Ridad.Sum(r => r.Summa);

    // Sama toode lisatakse olemasolevale reale, uus toode tuleb uue reana
    public static void Lisa(Toode t, decimal kogus)
    {
        var rida = Ridad.FirstOrDefault(r => r.ToodeId == t.Id);
        if (rida != null)
        {
            rida.Kogus += kogus;
            return;
        }

        Ridad.Add(new OstukorviRida
        {
            ToodeId = t.Id,
            Toode = t.Toodenimetus,
            Kogus = kogus,
            Uhik = t.Uhik ?? "tk",
            TukiKaal = t.TukiKaal,
            Hind = Math.Round((decimal)t.Hind, 2),
            HindSoodus = Allahindlus.HindPraegu(t),
            OnTort = t.Kategooria?.Kategooria_nimetus == Allahindlus.TortideKategooria,
            Laos = t.Kogus
        });
    }

    public static void Tyhjenda() => Ridad.Clear();
}
