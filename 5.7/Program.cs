using System;
namespace _5._7
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] länder = { "Indien", "Kina", "USA", "Indonesien", "Pakistan" };

            for (int i = 0; i < länder.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {länder[i]}");
            }
            Console.WriteLine("Vilka länder vill du se igen?");
            string igen = Console.ReadLine();
            string[] länder2 = igen.Split(' ');

            for (int i = 0; i< igen.Length; i++)
            {
                int tal = int.Parse(länder2[i]);
                Console.WriteLine($"{tal}. {länder[tal - 1]}");
            }
        }
    }
}