using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstweek1
{
    public static class Calulator
    {
        public static void Calculate()
        {
            float a, b;
            char operation;

            Console.Write("Введите первое число: ");
            while (!float.TryParse(Console.ReadLine(), out a))
            {
                Console.Write("Ошибка! Введите число: ");
            }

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
            while (!float.TryParse(Console.ReadLine(), out b))
            {
                Console.Write("Ошибка! Введите число: ");
            }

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
        }
    }
}
