using System;

class Program
{
    static void Main(string[] args)
    {
        Test(10);
        Test(1);
        Test(25);
        Test(100);
        Test(33);
    }

    static int HoursToSeconds(int hours)
    {
        return hours * 60 * 60;
    }
    static void Test(int hours)
    {
        int secs = HoursToSeconds(hours);
        Console.WriteLine(hours + " часов — это " + secs + " секунд");
    }
}