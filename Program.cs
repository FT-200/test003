using System;

class Program
{
    static string GetTitle(string firstName, string lastName, string job)
    {
        string title = firstName + " " + lastName + " the " + job;
        return title;
    }
    static void Test(string firstName, string lastName, string job)
    {
        string title = GetTitle(firstName, lastName, job);

        Console.WriteLine("Имя: " + firstName);
        Console.WriteLine("Фамилия: " + lastName);
        Console.WriteLine("Работа: " + job);
        Console.WriteLine("Титул: " + title);
        Console.WriteLine();
    }

    static void Main()
    {
        Test("Frodo", "Baggins", "warrior");
        Test("Bilbo", "Baggins", "thief");
        Test("Gandalf", "The Grey", "wizard");
        Test("Aragorn", "Son of Arathorn", "ranger");
    }
}
