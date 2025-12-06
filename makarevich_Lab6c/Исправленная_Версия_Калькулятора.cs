using System;

namespace DebuggingCalculatorFixed
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ИСПРАВЛЕННАЯ ВЕРСИЯ КАЛЬКУЛЯТОРА ===\n");

            try
            {
                double result = 0;
                double number1 = 10;
                double number2 = 5;

                result = number1 * number2;
                Console.WriteLine($"{number1} * {number2} = {result}");

                double divisor = 0;
                if (divisor != 0)
                {
                    double divisionResult = number1 / divisor;
                    Console.WriteLine($"{number1} / {divisor} = {divisionResult}");
                }
                else
                {
                    Console.WriteLine("Ошибка: деление на ноль невозможно!");
                }

                Console.Write("Введите число: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int parsedNumber))
                {
                    Console.WriteLine($"Вы ввели: {parsedNumber}");
                }
                else
                {
                    Console.WriteLine("Ошибка: введите корректное число!");
                }

                double a = 4.5;
                double b = 2.5;
                double answer = AddFixed(a, b);
                Console.WriteLine($"{a} + {b} = {answer}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите ENTER чтобы выйти...");
            Console.ReadLine();
        }

        static double AddFixed(double a, double b)
        {
            return a + b;
        }
    }
}
