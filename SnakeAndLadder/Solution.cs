using System;

namespace DotNetPractice1.SnakeAndLadder
{
    public class Solution
    {
        public static void SALSol()
        {
            
            Random random = new();
            int count = 0;
            int game = 0;

            while (game < 100)
            {
                int dice = random.Next(1, 7);
                int play = random.Next(3);

                count++;
                if (play == 0)
                {
                    Console.WriteLine($"pos:{game}");
                }
                else if (play == 1)
                {
                    if (game+dice <= 100)
                    {
                        game += dice;
                    }
                    Console.WriteLine($"pos:{game}");
                }
                else if (play == 2)
                {
                    if (game - dice >= 0)
                    {
                        game -= dice;
                    }
                    Console.WriteLine($"pos:{game}");
                }
            }
            Console.WriteLine($"the no of turns required is {count}");
        }
    }
}