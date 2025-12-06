using System;

namespace ErrorHandlingCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА №6 ===");
            Console.WriteLine("=== КОНСОЛЬНЫЙ КАЛЬКУЛЯТОР С ОБРАБОТКОЙ ОШИБОК ===\n");

            CalculatorWithErrorHandling();

            SafeDivision();

            InputValidation();

            DemonstrateOtherFeatures();
        }

        static void CalculatorWithErrorHandling()
        {
            Console.WriteLine("\n--- ЗАДАНИЕ 1: КАЛЬКУЛЯТОР ---");

            while (true)
            {
                try
                {
                    Console.WriteLine("\nВведите 'exit' для выхода или любую клавишу для продолжения...");
                    string? input = Console.ReadLine();

                    if (input?.ToLower() == "exit")
                    {
                        Console.WriteLine("Выход из калькулятора.");
                        break;
                    }

                    Console.Write("Введите первое число: ");
                    string? input1 = Console.ReadLine();
                    double number1 = Convert.ToDouble(input1);

                    Console.Write("Введите второе число: ");
                    string? input2 = Console.ReadLine();
                    double number2 = Convert.ToDouble(input2);

                    Console.Write("Введите операцию (+, -, *, /, ^): ");
                    string? op = Console.ReadLine();

                    double result = 0;
                    bool operationSuccessful = true;

                    switch (op)
                    {
                        case "+":
                            result = Add(number1, number2);
                            break;
                        case "-":
                            result = Subtract(number1, number2);
                            break;
                        case "*":
                            result = Multiply(number1, number2);
                            break;
                        case "/":
                            if (number2 == 0)
                                throw new DivideByZeroException("Нельзя делить на ноль!");
                            result = Divide(number1, number2);
                            break;
                        case "^":
                            result = Power(number1, number2);
                            break;
                        default:
                            Console.WriteLine("Неизвестная операция!");
                            operationSuccessful = false;
                            break;
                    }

                    if (operationSuccessful)
                    {
                        Console.WriteLine($"Результат: {number1} {op} {number2} = {result}");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка ввода! Введите корректные числа.");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: слишком большое или маленькое число!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("--- Конец операции ---");
                }
            }
        }

        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;
        static double Divide(double a, double b) => a / b;
        static double Power(double a, double b) => Math.Pow(a, b);

        static void SafeDivision()
        {
            Console.WriteLine("\n--- ЗАДАНИЕ 3: БЕЗОПАСНОЕ ДЕЛЕНИЕ ---");

            try
            {
                Console.Write("Введите делимое: ");
                double dividend = GetValidNumber();

                double divisor;
                while (true)
                {
                    Console.Write("Введите делитель: ");
                    divisor = GetValidNumber();

                    if (divisor == 0)
                    {
                        Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя:");
                    }
                    else
                    {
                        break;
                    }
                }

                double result = dividend / divisor;
                Console.WriteLine($"Результат деления: {dividend} / {divisor} = {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void InputValidation()
        {
            Console.WriteLine("\n--- ЗАДАНИЕ 4: ПРОВЕРКА КОРРЕКТНОСТИ ВВОДА ---");

            double number = 0;
            bool isValid = false;

            while (!isValid)
            {
                try
                {
                    Console.Write("Введите число: ");
                    string? input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        throw new FormatException("Ввод не может быть пустым!");
                    }

                    number = double.Parse(input);
                    isValid = true;
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Некорректный ввод: {ex.Message}");
                    Console.WriteLine("Пожалуйста, введите корректное число.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Число слишком большое или слишком маленькое!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                }
            }

            Console.WriteLine($"Вы ввели корректное число: {number}");
        }

        static double GetValidNumber()
        {
            while (true)
            {
                try
                {
                    string? input = Console.ReadLine();
                    return Convert.ToDouble(input);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введите корректное число!");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: число слишком большое или маленькое!");
                }
            }
        }

        static void DemonstrateOtherFeatures()
        {
            Console.WriteLine("\n--- ДОПОЛНИТЕЛЬНЫЕ ВОЗМОЖНОСТИ ---");

            Console.WriteLine("\n1. Преобразование значений:");
            int number = 12;
            Console.WriteLine(number.ToString());
            bool boolean = true;
            Console.WriteLine(boolean.ToString());
            DateTime now = DateTime.Now;
            Console.WriteLine(now.ToString());
            object me = new object();
            Console.WriteLine(me.ToString());

            Console.WriteLine("\n2. Использование TryParse:");
            Console.Write("Введите количество баллов: ");
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int count))
            {
                Console.WriteLine($"Это {count} баллов.");
            }
            else
            {
                Console.WriteLine("Некорректный ввод.");
            }

            Console.WriteLine("\n3. Перехват с помощью фильтров:");
            Console.Write("Введите сумму: ");
            string? amount = Console.ReadLine();
            try
            {
                decimal amountValue = decimal.Parse(amount);
                Console.WriteLine($"Сумма: {amountValue}");
            }
            catch (FormatException) when (amount.Contains("$"))
            {
                Console.WriteLine("В суммах нельзя использовать знак доллара!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Суммы должны содержать только цифры!");
            }

            Console.WriteLine("\n4. Проверка переполнения:");
            try
            {
                checked
                {
                    int x = int.MaxValue - 1;
                    Console.WriteLine($"Начальное значение: {x}");
                    x++;
                    Console.WriteLine($"После увеличения: {x}");
                    x++;
                    Console.WriteLine($"После увеличения: {x}");
                    x++;
                    Console.WriteLine($"После увеличения: {x}");
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Обнаружено переполнение, но исключение перехвачено!");
            }
        }
    }
}
