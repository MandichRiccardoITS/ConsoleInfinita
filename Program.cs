using System;
namespace ConsoleInfinita
{
    class Program
    {
        static void Main(string[] args)
        {
            int countdown = 4;
            while (countdown>0)
            {
                Console.WriteLine("siamo arrivari a " + countdown);
                countdown--;
                Thread.Sleep(1000);
            }
            Console.WriteLine("Fine del countdown!");
            Console.WriteLine("BOOOOM");
        }
    }
}