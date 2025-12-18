using System;
namespace uppgift409

{
    class program
    {
        static void Main(string[] args)
        {
            Console.Write("Hur många X per grupp? ");
            int antalX = int.Parse(Console.ReadLine());
            Console.Write("Hur många O per grupp? ");
            int antalO = int.Parse(Console.ReadLine());
            Console.Write("Hur många O-mönster per rad? ");
            int mönsterPerRad = int.Parse(Console.ReadLine());
            Console.Write("Hur många rader? ");
            int rader = int.Parse(Console.ReadLine());
            for (int i = 0; i < rader; i++)
            {
                for (int j = 0; j < mönsterPerRad; j++)
                {
                    for (int x = 0; x < antalX; x++)
                    {
                        Console.Write("X");
                    }

                    Console.Write("-");
                    for (int o = 0; o < antalO; o++)
                    {
                        Console.Write("O");
                    }

                    Console.Write("-");
                }
                for (int x = 0; x < antalX; x++)
                {
                    Console.Write("X");
                }

                Console.WriteLine();
            }

    }
}

