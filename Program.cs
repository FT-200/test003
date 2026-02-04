using System;

class Program
{
    static void Main(string[] args)
    {
        Test(100);
        Test(88);
        Test(104);
        Test(112);
    }

    static double ToCelsius(double f)
    {
        return 5.0 / 9.0 * (f - 32);
    }
    static void Test(double f)
    {
        double c = Math.Round(ToCelsius(f), 2);
        Console.WriteLine(f + " градусов по Фаренгейту — это " + c + " градусов по Цельсию");
    }
}