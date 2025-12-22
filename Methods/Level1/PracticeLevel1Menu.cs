using DotNetPractice1.Methods.Level1;
using System;

namespace DotNetPractice1.Methods.Level1
{
    public class PracticeLevel1Menu
    {
        public static void Start()
        {
            while (true)
            {
                Console.WriteLine("\n=== Programming Elements Level 1 ===");
                Console.WriteLine("1. Simple Interest");
                Console.WriteLine("2. Maximum Handshakes");
                Console.WriteLine("3. Athlete Rounds");
                Console.WriteLine("4. Check Positive / Negative / Zero");
                Console.WriteLine("5. Spring Season");
                Console.WriteLine("6. Sum of Natural Numbers");
                Console.WriteLine("7. Smallest & Largest");
                Console.WriteLine("8. Quotient & Remainder");
                Console.WriteLine("9. Wind Chill");
                Console.WriteLine("10. Trigonometric Functions");
                Console.WriteLine("0. Exit");
                Console.Write("Enter choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 0) return;

                switch (choice)
                {
                    case 1:
                        Console.Write("P : ");
                        double p = Convert.ToDouble(Console.ReadLine());
                        Console.Write("R : ");
                        double r = Convert.ToDouble(Console.ReadLine());
                        Console.Write("T : ");
                        double t = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine(
                            $"Simple Interest = {PracticeLevel1Logic.CalculateSimpleInterest(p, r, t)}");
                        break;

                    case 2:
                        Console.Write("Students: ");
                        int n = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine(
                            $"Handshakes = {PracticeLevel1Logic.CalculateHandshakes(n)}");
                        break;

                    case 3:
                        Console.Write("Sides: ");
                        double a = Convert.ToDouble(Console.ReadLine());
                        double b = Convert.ToDouble(Console.ReadLine());
                        double c = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine(
                            $"Rounds = {PracticeLevel1Logic.CalculateRounds(a, b, c)}");
                        break;

                    case 4:
                        Console.Write("Number: ");
                        int num = Convert.ToInt32(Console.ReadLine());
                        int type = PracticeLevel1Logic.CheckNumberType(num);
                        Console.WriteLine(type == 1 ? "Positive" :
                                          type == -1 ? "Negative" : "Zero");
                        break;

                    case 5:
                        Console.Write("Month Day: ");
                        int m = Convert.ToInt32(Console.ReadLine());
                        int d = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine(
                            PracticeLevel1Logic.IsSpringSeason(m, d)
                            ? "Its a Spring Season"
                            : "Not a Spring Season");
                        break;

                    case 6:
                        Console.Write("n: ");
                        int sn = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine(
                            $"Sum = {PracticeLevel1Logic.SumNaturalNumbers(sn)}");
                        break;

                    case 7:
                        Console.Write("3 numbers: ");
                        int x = Convert.ToInt32(Console.ReadLine());
                        int y = Convert.ToInt32(Console.ReadLine());
                        int z = Convert.ToInt32(Console.ReadLine());
                        var res = PracticeLevel1Logic.FindSmallestAndLargest(x, y, z);
                        Console.WriteLine($"Smallest = {res[0]}, Largest = {res[1]}");
                        break;

                    case 8:
                        Console.Write("Number Divisor: ");
                        int num1 = Convert.ToInt32(Console.ReadLine());
                        int div = Convert.ToInt32(Console.ReadLine());
                        var qr = PracticeLevel1Logic.FindRemainderAndQuotient(num1, div);
                        Console.WriteLine($"Quotient = {qr[0]}, Remainder = {qr[1]}");
                        break;

                    case 9:
                        Console.Write("Temp Wind: ");
                        double temp = Convert.ToDouble(Console.ReadLine());
                        double wind = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine(
                            $"Wind Chill = {PracticeLevel1Logic.CalculateWindChill(temp, wind)}");
                        break;

                    case 10:
                        Console.Write("Angle: ");
                        double ang = Convert.ToDouble(Console.ReadLine());
                        var trig = PracticeLevel1Logic.CalculateTrigonometry(ang);
                        Console.WriteLine($"Sin={trig[0]} Cos={trig[1]} Tan={trig[2]}");
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}
