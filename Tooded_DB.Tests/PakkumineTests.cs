namespace Tooded_DB.Tests;

public class PakkumineTests
{
    [Fact]
    public void Kehtib_TanaVahemikus_True()
    {
        // Arrange: pakkumine algas eile ja lõpeb homme
        var pakkumine = new Pakkumine
        {
            Tuup = PakkumiseTuubid.OstaSaaTasuta,
            Alates = DateTime.Today.AddDays(-1),
            Kuni = DateTime.Today.AddDays(1)
        };

        // Act + Assert
        Assert.True(pakkumine.Kehtib);
    }

    [Fact]
    public void Kehtib_Moodunud_False()
    {
        // pakkumine lõppes eile
        var pakkumine = new Pakkumine
        {
            Tuup = PakkumiseTuubid.OstaSaaTasuta,
            Alates = DateTime.Today.AddDays(-10),
            Kuni = DateTime.Today.AddDays(-1)
        };

        Assert.False(pakkumine.Kehtib);
    }
}
