using System;

class Program
{
    static void Main(string[] args)
    {
        static int ComboAttack(int DMG1, int DMG2, int DMG3)
        {
            return DMG1 + DMG2 + DMG3;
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
        Console.WriteLine(result1 + " имеет уровень мощи: " + result2);
    }
}