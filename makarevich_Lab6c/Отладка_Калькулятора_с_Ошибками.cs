using System;

namespace DebuggingCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ЗАДАНИЕ 5: ОТЛАДКА КАЛЬКУЛЯТОРА С ОШИБКАМИ ===\n");
            // Искусственно добавленные ошибки
            //Присваивание неверной переменной
            double result = 0;
            double number1 = 10;
            double number2 = 5;

            //используется неправильная переменная
            result = number1 * number1; // Должно быть: number1 * number2

            //Отсутствие проверки на деление на ноль
            double divisor = 0;
            double divisionResult = number1 / divisor; // Деление на ноль

            //Пропущенная обработка формата
            Console.Write("Введите число: ");
            string? input = Console.ReadLine();
            int parsedNumber = Convert.ToInt32(input);

            // Демонстрация функции с преднамеренной ошибкой для отладки
            double a = 4.5;
            double b = 2.5;
            double answer = AddWithBug(a, b); // Ошибка: умножение вместо сложения
            Console.WriteLine($"{a} + {b} = {answer}");

            Console.WriteLine("Нажмите ENTER чтобы продолжить...");
            Console.ReadLine();
        }

        // Функция с преднамеренной ошибкой для демонстрации отладки
        static double AddWithBug(double a, double b)
        {
            // ОШИБКА: умножение вместо сложения
            return a * b; // Должно быть: return a + b;
        }
    }
}
