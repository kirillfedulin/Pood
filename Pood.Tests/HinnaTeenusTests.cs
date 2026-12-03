using Moq;
using Pood;

namespace Pood.Tests;

public class HinnaTeenusTests
{
    [Fact]
    public void HindValuutas_USD_KasutabTeenuseAntudKurssi()
    {
        var mock = new Mock<IValuutaTeenus>();
        mock.Setup(t => t.KysiKurss("USD")).Returns(1.10m);
        var teenus = new HinnaTeenus(mock.Object);

        decimal tulemus = teenus.HindValuutas(100m, "USD");

        Assert.Equal(110.00m, tulemus);
        mock.Verify(t => t.KysiKurss("USD"), Times.Once);
    }

    [Fact]
    public void HindValuutas_EUR_EiPoorduTeenusePoole()
    {
        var mock = new Mock<IValuutaTeenus>();
        var teenus = new HinnaTeenus(mock.Object);

        decimal tulemus = teenus.HindValuutas(100m, "EUR");

        Assert.Equal(100m, tulemus);
        mock.Verify(t => t.KysiKurss(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void HindValuutas_KurssOnNull_ViskabErindi()
    {
        var mock = new Mock<IValuutaTeenus>();
        mock.Setup(t => t.KysiKurss(It.IsAny<string>())).Returns(0m);
        var teenus = new HinnaTeenus(mock.Object);

        Assert.Throws<InvalidOperationException>(() => teenus.HindValuutas(100m, "GBP"));
    }

    [Fact]
    public void HindValuutas_TeenusEiVasta_ErindJouabValjakutsujani()
    {
        var mock = new Mock<IValuutaTeenus>();
        mock.Setup(t => t.KysiKurss("USD"))
            .Throws(new HttpRequestException("Võrguühendus puudub"));
        var teenus = new HinnaTeenus(mock.Object);

        Assert.Throws<HttpRequestException>(() => teenus.HindValuutas(100m, "USD"));
    }
}
