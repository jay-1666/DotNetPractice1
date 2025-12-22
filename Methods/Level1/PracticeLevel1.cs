using System;

namespace DotNetPractice1.Methods.Level1
{
    public class PracticeLevel1Logic
    {
        public static double CalculateSimpleInterest(double p, double r, double t)
        {
            return (p * r * t) / 100;
        }

        public static int CalculateHandshakes(int n)
        {
            return (n * (n - 1)) / 2;
        }

        public static double CalculateRounds(double a, double b, double c)
        {
            return 5000 / (a + b + c);
        }

        public static int CheckNumberType(int n)
        {
            if (n > 0) return 1;
            if (n < 0) return -1;
            return 0;
        }

        public static bool IsSpringSeason(int m, int d)
        {
            return (m == 3 && d >= 20) ||
                   (m == 4) ||
                   (m == 5) ||
                   (m == 6 && d <= 20);
        }

        public static int SumNaturalNumbers(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n; i++)
                sum += i;
            return sum;
        }

        public static int[] FindSmallestAndLargest(int a, int b, int c)
        {
            return new int[]
            {
                Math.Min(a, Math.Min(b, c)),
                Math.Max(a, Math.Max(b, c))
            };
        }

        public static int[] FindRemainderAndQuotient(int number, int divisor)
        {
            return new int[]
            {
                number / divisor,
                number % divisor
            };
        }

        public static double CalculateWindChill(double temp, double wind)
        {
            return 35.74 + 0.6215 * temp +
                   (0.4275 * temp - 35.75) * Math.Pow(wind, 0.16);
        }

        public static double[] CalculateTrigonometry(double angle)
        {
            double rad = angle * Math.PI / 180;
            return new double[]
            {
                Math.Sin(rad),
                Math.Cos(rad),
                Math.Tan(rad)
            };
        }
    }
}
