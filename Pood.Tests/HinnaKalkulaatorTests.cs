using Pood;

namespace Pood.Tests;

public class HinnaKalkulaatorTests
{
    [Fact]
    public void ArvutaLopphind_IlmaAllahindluseta_KorrutabHinnaKogusega()
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.ArvutaLopphind(2.50m, 4);

        Assert.Equal(10.00m, tulemus);
    }

    [Fact]
    public void ArvutaLopphind_KymneProtsendiAllahindlusega_VahendabHinda()
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.ArvutaLopphind(20m, 3, 10);

        Assert.Equal(54.00m, tulemus);
    }

    [Fact]
    public void ArvutaLopphind_NegatiivneKogus_ViskabErindi()
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentException>(() => kalkulaator.ArvutaLopphind(10m, -1));
    }

    [Theory]
    [InlineData(100.0, 1, 0, 100.0)]
    [InlineData(100.0, 1, 50, 50.0)]
    [InlineData(100.0, 1, 100, 0.0)]
    [InlineData(19.99, 3, 10, 53.97)]
    public void ArvutaLopphind_ErinevadAllahindlused_ArvutabOigesti(
        double hind, int kogus, int protsent, double oodatav)
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.ArvutaLopphind((decimal)hind, kogus, protsent);

        Assert.Equal((decimal)oodatav, tulemus);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ArvutaLopphind_ProtsentValjaspoolVahemikku_ViskabErindi(int protsent)
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => kalkulaator.ArvutaLopphind(10m, 1, protsent));
    }

    [Theory]
    [InlineData(10.0, 0)]
    [InlineData(10.0, -5)]
    [InlineData(-0.01, 1)]
    [InlineData(-10.0, 3)]
    public void ArvutaLopphind_ViganeHindVoiKogus_ViskabErindi(double hind, int kogus)
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentException>(
            () => kalkulaator.ArvutaLopphind((decimal)hind, kogus));
    }

    [Fact]
    public void ArvutaLopphind_HindOnNull_OnLubatudJaTulemusOnNull()
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.ArvutaLopphind(0m, 5);

        Assert.Equal(0m, tulemus);
    }

    [Theory]
    [InlineData(100.0, 24, 124.0)]
    [InlineData(100.0, 0, 100.0)]
    [InlineData(100.0, 100, 200.0)]
    [InlineData(0.0, 24, 0.0)]
    [InlineData(9.99, 24, 12.39)]
    public void LisaKaibemaks_KehtivadSisendid_ArvutabOigesti(
        double neto, int maar, double oodatav)
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.LisaKaibemaks((decimal)neto, maar);

        Assert.Equal((decimal)oodatav, tulemus);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void LisaKaibemaks_ViganeMaar_ViskabErindi(int maar)
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => kalkulaator.LisaKaibemaks(100m, maar));
    }

    [Fact]
    public void LisaKaibemaks_NegatiivneNetohind_ViskabErindi()
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentException>(() => kalkulaator.LisaKaibemaks(-1m, 24));
    }
}
