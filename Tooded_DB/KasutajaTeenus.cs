namespace Tooded_DB;

public class KasutajaTeenus
{
    private readonly ToodedContext _db;

    public KasutajaTeenus(ToodedContext db) => _db = db;

    // Tagastab kasutaja või null, kui kasutajanimi või parool on vale
    public Kasutaja LogiSisse(string kasutajanimi, string parool)
    {
        string puhas = kasutajanimi.Trim().ToLower();
        var kasutaja = _db.Kasutajad.FirstOrDefault(k => k.Kasutajanimi == puhas);

        if (kasutaja == null || !PasswordHelper.Verify(parool, kasutaja.ParoolHash))
            return null;

        return kasutaja;
    }
}
