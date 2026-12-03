namespace Pood;

public interface IEpostiTeenus
{
    void Saada(string aadress, string sisu);
}

public class TellimuseTeenus
{
    private readonly IEpostiTeenus _epostiTeenus;

    public TellimuseTeenus(IEpostiTeenus epostiTeenus)
    {
        _epostiTeenus = epostiTeenus;
    }

    public void Kinnita(string aadress, decimal summa)
    {
        if (summa <= 0)
            return;

        _epostiTeenus.Saada(aadress, $"Teie tellimus summas {summa:0.00} EUR on kinnitatud.");
    }
}
