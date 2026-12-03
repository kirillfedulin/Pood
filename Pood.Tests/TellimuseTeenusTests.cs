using Moq;
using Pood;

namespace Pood.Tests;

public class TellimuseTeenusTests
{
    [Fact]
    public void Kinnita_PositiivneSumma_SaadabKirjiTapselUksKord()
    {
        var mock = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(mock.Object);

        teenus.Kinnita("mari@example.com", 25.50m);

        mock.Verify(e => e.Saada("mari@example.com", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void Kinnita_PositiivneSumma_KirjaSisaldabSummat()
    {
        var mock = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(mock.Object);

        teenus.Kinnita("mari@example.com", 25.50m);

        mock.Verify(
            e => e.Saada(It.IsAny<string>(), It.Is<string>(s => s.Contains("25"))),
            Times.Once);
    }

    [Fact]
    public void Kinnita_SummaOnNull_EiSaadaKirjaKordagi()
    {
        var mock = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(mock.Object);

        teenus.Kinnita("mari@example.com", 0m);

        mock.Verify(e => e.Saada(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Kinnita_NegatiivneSumma_EiSaadaKirjaKordagi()
    {
        var mock = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(mock.Object);

        teenus.Kinnita("mari@example.com", -5m);

        mock.Verify(e => e.Saada(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}
