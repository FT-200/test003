using System;

class Program
{
    static void Main(string[] args)
    {
        Test("Frodo Baggins", 5);
        Test("Bilbo Baggins", 10);
        Test("Gandalf The Grey", 9000);
    }

    static (string, int) BecomeWarrior(string fullName, int power)
    {
        string title = $"{fullName} the warrior";

        int newPower = power + 1;

        return (title, newPower);
    }

    static void Test(string input1, int input2)
    {
        var (result1, result2) = BecomeWarrior(input1, input2);
        Console.WriteLine(result1 + " имеет уровень силы: " + result2);
    }
}