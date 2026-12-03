namespace Pood;

public interface IValuutaTeenus
{
    decimal KysiKurss(string valuuta);
}

public class HinnaTeenus
{
    private readonly IValuutaTeenus _valuutaTeenus;

    public HinnaTeenus(IValuutaTeenus valuutaTeenus)
    {
        _valuutaTeenus = valuutaTeenus;
    }

    public decimal HindValuutas(decimal hindEurodes, string valuuta)
    {
        if (valuuta == "EUR")
            return hindEurodes;

        decimal kurss = _valuutaTeenus.KysiKurss(valuuta);
        if (kurss <= 0)
            throw new InvalidOperationException("Vigane valuutakurss.");

        return Math.Round(hindEurodes * kurss, 2);
    }
}
