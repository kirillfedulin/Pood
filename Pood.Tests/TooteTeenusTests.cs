using Microsoft.EntityFrameworkCore;
using Pood;

namespace Pood.Tests;

public class TooteTeenusTests
{
    private static PoodDbContext LooKontekst(string andmebaasiNimi)
    {
        var options = new DbContextOptionsBuilder<PoodDbContext>()
            .UseInMemoryDatabase(andmebaasiNimi)
            .Options;
        return new PoodDbContext(options);
    }

    [Fact]
    public async Task LisaAsync_KehtivToode_SalvestubAndmebaasi()
    {
        using var kontekst = LooKontekst(Guid.NewGuid().ToString());
        var teenus = new TooteTeenus(kontekst);

        Toode toode = await teenus.LisaAsync("  Pliiats ", 0.50m, 100);

        Assert.Equal(1, await kontekst.Tooted.CountAsync());
        Assert.Equal("Pliiats", toode.Nimetus);
        Assert.NotEqual(0, toode.Id);
    }

    [Fact]
    public async Task LisaAsync_TyhiNimetus_ViskabErindiJaEiSalvesta()
    {
        using var kontekst = LooKontekst(Guid.NewGuid().ToString());
        var teenus = new TooteTeenus(kontekst);

        await Assert.ThrowsAsync<ArgumentException>(() => teenus.LisaAsync("   ", 1m, 1));
        Assert.Equal(0, await kontekst.Tooted.CountAsync());
    }

    [Fact]
    public async Task LeiaOdavamadKuiAsync_TagastabAinultOdavamadHinnaJargi()
    {
        using var kontekst = LooKontekst(Guid.NewGuid().ToString());
        kontekst.Tooted.AddRange(
            new Toode { Nimetus = "Vihik", Hind = 1.20m },
            new Toode { Nimetus = "Kalkulaator", Hind = 15.00m },
            new Toode { Nimetus = "Pliiats", Hind = 0.50m });
        await kontekst.SaveChangesAsync();
        var teenus = new TooteTeenus(kontekst);

        List<Toode> tulemus = await teenus.LeiaOdavamadKuiAsync(5m);

        Assert.Equal(new[] { "Pliiats", "Vihik" }, tulemus.Select(t => t.Nimetus));
    }

    [Fact]
    public async Task MuuAsync_PiisavLaoseis_VahendabLaoseisu()
    {
        string nimi = Guid.NewGuid().ToString();
        int id;
        using (var kontekst = LooKontekst(nimi))
        {
            var toode = new Toode { Nimetus = "Vihik", Hind = 1.20m, Laoseis = 10 };
            kontekst.Tooted.Add(toode);
            await kontekst.SaveChangesAsync();
            id = toode.Id;

            await new TooteTeenus(kontekst).MuuAsync(id, 3);
        }

        using var kontroll = LooKontekst(nimi);
        Toode? salvestatud = await kontroll.Tooted.FindAsync(id);
        Assert.Equal(7, salvestatud!.Laoseis);
    }

    [Fact]
    public async Task MuuAsync_LiigaSuurKogus_ViskabErindiJaLaoseisEiMuutu()
    {
        using var kontekst = LooKontekst(Guid.NewGuid().ToString());
        var toode = new Toode { Nimetus = "Vihik", Hind = 1.20m, Laoseis = 2 };
        kontekst.Tooted.Add(toode);
        await kontekst.SaveChangesAsync();
        var teenus = new TooteTeenus(kontekst);

        await Assert.ThrowsAsync<InvalidOperationException>(() => teenus.MuuAsync(toode.Id, 5));
        Assert.Equal(2, toode.Laoseis);
    }

    [Fact]
    public async Task KustutaAsync_OlemasolevToode_EemaldabToodeAndmebaasist()
    {
        string nimi = Guid.NewGuid().ToString();
        int id;
        using (var kontekst = LooKontekst(nimi))
        {
            var toode = new Toode { Nimetus = "Vihik", Hind = 1.20m, Laoseis = 10 };
            kontekst.Tooted.Add(toode);
            await kontekst.SaveChangesAsync();
            id = toode.Id;

            await new TooteTeenus(kontekst).KustutaAsync(id);
        }

        using var kontroll = LooKontekst(nimi);
        Assert.Null(await kontroll.Tooted.FindAsync(id));
        Assert.Equal(0, await kontroll.Tooted.CountAsync());
    }

    [Fact]
    public async Task KustutaAsync_OlematuId_ViskabKeyNotFoundExceptioni()
    {
        using var kontekst = LooKontekst(Guid.NewGuid().ToString());
        var teenus = new TooteTeenus(kontekst);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => teenus.KustutaAsync(9999));
    }
}
