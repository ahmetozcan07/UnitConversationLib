namespace UnitConversionLib;

public class ConvertDistance
{
    private const double MeterToYardFactor = 1.0936;
    private const double MeterToFootFactor = 3.2808;
    private const double KmToMilesFactor = 0.621371;


    public static double KmToMiles(double km) => km * KmToMilesFactor;

    public static double MilesToKm(double miles) => miles / KmToMilesFactor;

    public static double MeterToKm(double meter) => meter / 1000;

    public static double KmToMeter(double km) => km * 1000;

    public static double MeterToYard(double meter) => meter * MeterToYardFactor;

    public static double YardToMeter(double yard) => yard / MeterToYardFactor;

    public static double MeterToFoot(double meter) => meter * MeterToFootFactor;

    public static double FootToMeter(double foot) => foot / MeterToFootFactor;

    public static double YardToFoot(double yard) => yard * 3;

    public static double FootToYard(double foot) => foot / 3;
}
