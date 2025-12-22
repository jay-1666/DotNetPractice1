using System;

namespace DotNetPractice1.Arrays.Level2
{
    public class Practice7
    {
        //1
        public static void Q1_EmployeeBonus()
        {
            int employees = 10;
            double[,] data = new double[employees, 2];
            double[] bonus = new double[employees];
            double[] newSalary = new double[employees];
            double totalOldSalary = 0;
            double totalBonus = 0;
            double totalNewSalary = 0;

            for (int i = 0; i < employees; i++)
            {
                Console.WriteLine($"\nEnter details for Employee {i + 1}");

                Console.Write("Enter salary: ");
                double salary = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter years of service: ");
                double years = Convert.ToDouble(Console.ReadLine());

                if (salary <= 0 || years < 0)
                {
                    Console.WriteLine("Invalid input. Please re-enter.");
                    i--;
                    continue;
                }

                data[i, 0] = salary;
                data[i, 1] = years;
            }

            for (int i = 0; i < employees; i++)
            {
                double salary = data[i, 0];
                double years = data[i, 1];

                if (years > 5)
                    bonus[i] = salary * 0.05;
                else
                    bonus[i] = salary * 0.02;

                newSalary[i] = salary + bonus[i];

                totalOldSalary += salary;
                totalBonus += bonus[i];
                totalNewSalary += newSalary[i];
            }

            Console.WriteLine("\n----- Employee Salary Details -----");
            for (int i = 0; i < employees; i++)
            {
                Console.WriteLine(
                    $"Employee {i + 1}: Old Salary = {data[i, 0]}, " +
                    $"Bonus = {bonus[i]}, New Salary = {newSalary[i]}"
                );
            }

            Console.WriteLine("\n----- Company Summary -----");
            Console.WriteLine($"Total Old Salary  : {totalOldSalary}");
            Console.WriteLine($"Total Bonus Paid : {totalBonus}");
            Console.WriteLine($"Total New Salary : {totalNewSalary}");
        }

        //2
}
}