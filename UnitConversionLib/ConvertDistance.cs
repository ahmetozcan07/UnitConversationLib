namespace UnitConversionLib;

public class ConvertDistance
{
    public static double KmToMiles(double km)
    {
        return km * 0.621371;
    }

    public static double MilesToKm(double miles)
    {
        return miles / 0.621371;
    }

    public static double MeterToKm(double meter)
    {
        return meter / 1000;
    }

    public static double KmToMeter(double km)
    {
        return km * 1000;
    }

    public static double MeterToYard(double meter)
    {
        return meter * 1.0936;
    }

    public static double YardToMeter(double yard)
    {
        return yard / 1.0936;
    }

    public static double MeterToFoot(double meter)
    {
        return meter * 3.2808;
    }

    public static double FootToMeter(double foot)
    {
        return foot / 3.2808;
    }

    public static double YardToFoot(double yard)
    {
        return yard * 3;
    }

    public static double FootToYard(double foot)
    {
        return foot / 3;
    }
}
