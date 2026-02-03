namespace test003
{
    public class Program
    {
        static int ComboAttack(int DMG1, int DMG2, int DMG3)
        {
            return DMG1 + DMG2 + DMG3;
        }

        static void Main()
        {
            int ATK1 = 2;
            int ATK2 = 4;
            int ATK3 = 3;

            int Combo1 = ComboAttack(ATK1, ATK2, ATK3);z
            Console.WriteLine($"Урона нанесено: {Combo1} ");

            int ATK4 = -1;
            int ATK5 = 10;
            int ATK6 = 5;

            int Combo2 = ComboAttack(ATK4, ATK5, ATK6);
            Console.WriteLine($"{Combo2} очков урона нанесено!");
        }
    }
}

//Зачем так длинно называть, не проще просто написать "Комбо Атака"?

