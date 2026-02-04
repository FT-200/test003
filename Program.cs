namespace test003
{
    public class Program
    {
        Test(100);
        Test(500);
        Test(1000);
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

//Зачем так длинно называть, не проще просто написать "Комбо Атака"?

