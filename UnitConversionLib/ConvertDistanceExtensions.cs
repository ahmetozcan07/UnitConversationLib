namespace UnitConversionLib;

public static class ConvertDistanceExtensions
{
    private const double MeterToYardFactor = 1.0936;
    private const double MeterToFootFactor = 3.2808;
    private const double KmToMilesFactor = 0.621371;


    public static double KmToMiles(this double km) => km * KmToMilesFactor;

    public static double MilesToKm(this double miles) => miles / KmToMilesFactor;

    public static double MeterToKm(this double meter) => meter / 1000;

    public static double KmToMeter(this double km) => km * 1000;

    public static double MeterToYard(this double meter) => meter * MeterToYardFactor;

    public static double YardToMeter(this double yard) => yard / MeterToYardFactor;

    public static double MeterToFoot(this double meter) => meter * MeterToFootFactor;

    public static double FootToMeter(this double foot) => foot / MeterToFootFactor;

    public static double YardToFoot(this double yard) => yard * 3;

    public static double FootToYard(this double foot) => foot / 3;
}
