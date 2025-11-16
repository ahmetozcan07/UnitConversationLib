


namespace UnitConversionLib;
public static class ConvertWeight
{
    public static double KgToLb(double kg)
    {
        return kg * 2.20462;
    }

    public static double LbToKg(double lb)
    {
        return lb / 2.20462;
    }

    public static double KgToGram(double kg)
    {
        return kg * 1000;
    }

    public static double GramToKg(double gram)
    {
        return gram / 1000;
    }

    public static double GramToOunce(double gram)
    {
        return gram / 28.3495;
    }

    public static double OunceToGram(double ounce)
    {
        return ounce * 28.3495;
    }
}
