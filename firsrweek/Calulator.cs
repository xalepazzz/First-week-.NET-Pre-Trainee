using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace firstweek1
{
    public static class Calulator
    {
        public static float GetNumber(string num) 

        {
            CultureInfo culture = new CultureInfo("ru-RU");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            float result;
          
            while (!float.TryParse(num.Replace(".", ","), out result ))
            {
                Console.Write("Ошибка! Введите число: ");
                num = Console.ReadLine();
            }

            return result;

        }

        public static void Calculate()
        {
            Console.WriteLine("Калькулятор запущен:");

            while (true)
            {
               

                float a, b;
                char operation;

                Console.Write("Введите первое число: ");
                a = GetNumber(Console.ReadLine());

                Console.Write("Введите действие (+, -, *, / ): ");
                while (true)
                {
                    string input = Console.ReadLine();
                    if (input == "+" || input == "-" || input == "*" || input == "/")
                    {
                        operation = Convert.ToChar(input);
                        break;
                    }
                    else
                    {
                        Console.Write("Ошибка! Введите действие: ");
                    }
                }

                Console.Write("Введите второе число: ");
                b = GetNumber(Console.ReadLine());

                switch (operation)
                {
                    case '+': Console.WriteLine(a + b); break;
                    case '-': Console.WriteLine(a - b); break;
                    case '*': Console.WriteLine(a * b); break;
                    case '/':
                        if (b != 0)
                            Console.WriteLine(a / b);
                        else
                            Console.WriteLine("На ноль делить нельзя");
                        break;
                    default:
                        Console.WriteLine("Неизвестная операция");
                        break;
                }
                Console.WriteLine("\nНажмите ESC для выхода либо любую другую клавишу для проделжения");
                if (Console.ReadKey(true).Key == ConsoleKey.Escape)
                {
                    Console.WriteLine("\nВыход из калькулятора...");
                    break;
                }
            }
        }
    }
}
