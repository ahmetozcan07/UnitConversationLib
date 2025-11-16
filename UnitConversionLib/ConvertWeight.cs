namespace UnitConversionLib;

public class ConvertWeight
{
    private const double KgToLbFactor = 2.20462;
    private const double GramToOunceFactor = 28.3495;
    private const double KgToGramFactor = 1000;
    private const double MgToGramFactor = 1000;

    public static double KgToLb(double kg) => kg * KgToLbFactor;

    public static double LbToKg(double lb) => lb / KgToLbFactor;

    public static double KgToGram(double kg) => kg * KgToGramFactor;

    public static double GramToKg(double gram) => gram / KgToGramFactor;

    public static double GramToMg(double gram) => gram * MgToGramFactor;

    public static double MgToGram(double mg) => mg / MgToGramFactor;

    public static double GramToOunce(double gram) => gram / GramToOunceFactor;

    public static double OunceToGram(double ounce) => ounce * GramToOunceFactor;
}
