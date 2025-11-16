namespace UnitConversionLib;

public static class ConvertWeightExtensions
{
    private const double KgToLbFactor = 2.20462;
    private const double GramToOunceFactor = 28.3495;
    private const double KgToGramFactor = 1000;
    private const double MgToGramFactor = 1000;

    public static double KgToLb(this double kg) => kg * KgToLbFactor;

    public static double LbToKg(this double lb) => lb / KgToLbFactor;

    public static double KgToGram(this double kg) => kg * KgToGramFactor;

    public static double GramToKg(this double gram) => gram / KgToGramFactor;

    public static double GramToMg(this double gram) => gram * MgToGramFactor;

    public static double MgToGram(this double mg) => mg / MgToGramFactor;

    public static double GramToOunce(this double gram) => gram / GramToOunceFactor;

    public static double OunceToGram(this double ounce) => ounce * GramToOunceFactor;
}
