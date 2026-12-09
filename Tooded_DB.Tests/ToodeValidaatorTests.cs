namespace Tooded_DB.Tests;

public class ToodeValidaatorTests
{
    // ---------- Hind ----------
    [Theory]
    [InlineData("2,50", 2.50)]
    [InlineData("2.50", 2.50)]
    [InlineData("0", 0)]
    [InlineData(" 10 ", 10)]
    public void LoeHind_KorrektneArv_Onnestub(string tekst, double oodatud)
    {
        bool onnestus = ToodeValidaator.LoeHind(tekst, out decimal hind);

        Assert.True(onnestus);
        Assert.Equal((decimal)oodatud, hind);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("-1")]
    [InlineData(null)]
    public void LoeHind_ValeSisend_Ebaonnestub(string? tekst)
    {
        bool onnestus = ToodeValidaator.LoeHind(tekst, out _);

        Assert.False(onnestus);
    }

    // ---------- Kogus ----------
    // Selles projektis on kogus decimal (kg-tooted), seega "2,5" on õige kogus
    [Theory]
    [InlineData("0", 0)]
    [InlineData("5", 5)]
    [InlineData("1000", 1000)]
    [InlineData("2,5", 2.5)]
    public void LoeKogus_Arv_Onnestub(string tekst, double oodatud)
    {
        Assert.True(ToodeValidaator.LoeKogus(tekst, out decimal kogus));
        Assert.Equal((decimal)oodatud, kogus);
    }

    [Theory]
    [InlineData("-3")]
    [InlineData("kolm")]
    [InlineData("")]
    public void LoeKogus_ValeSisend_Ebaonnestub(string tekst)
    {
        Assert.False(ToodeValidaator.LoeKogus(tekst, out _));
    }

    // ---------- Nimi ----------
    [Theory]
    [InlineData("Piim", true)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData(null, false)]
    public void OnKorrektneNimi_EriSisendid_AnnabOigeVastuse(string? nimi, bool oodatud)
    {
        Assert.Equal(oodatud, ToodeValidaator.OnKorrektneNimi(nimi));
    }
}
