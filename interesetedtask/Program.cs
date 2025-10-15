//*******************************************************************************************************************
//*Интересное задание                                                                                               *
//* Выполнил: Абдуллаев Э.С., группа 2-ИСПд                                                                         *
//* Задание: С клавиатуры вводится два числа - порядковые номера элементов массива, которые необходимо суммировать. *
//*******************************************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace interesetedtask
{
    internal class Program
    {
        public static void InputNumbers(int[] Array)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Введите 10 чисел");
            for (int i = 0; i < Array.Length; i++)
            {
                Console.Write($"Число {i + 1}: ");
                string input1 = Console.ReadLine();
                if (!int.TryParse(input1, out int numbers))
                {
                    throw new Exception($"Ошибка в числе {i + 1}! Введите целое число");
                }
                Array[i] = numbers;
            }
        }
        public static void GenerateNumbers(int[] numbers)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Массивчик: ");
            Random rand = new Random();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rand.Next(1, 11);
                Console.WriteLine($"numbers[{i}] = {numbers[i]}");
            }
        }
        public static void DisplayMass(int[] Array)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Массивчики: ");
            for (int i = 0; i < Array.Length; i++)
            {
                Console.WriteLine($"{i + 1}|{Array[i]}");
            }
        }
        public static void SumMass(int[] numbers)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Введите первый порядковый номер массива: ");
            string firstnumber = Console.ReadLine();
            Console.Write("Введите второй порядковый номер массива: ");
            string secondnumber = Console.ReadLine();
            if (!int.TryParse(firstnumber, out int firstIndex) || !int.TryParse(secondnumber, out int secondIndex))
            {
                throw new Exception("Ошибка: введите целые числа для номеров элементов!");
            }
            if (firstIndex < 1 || firstIndex > numbers.Length || secondIndex < 1 || secondIndex > numbers.Length)
            {
                throw new Exception($"Ошибка: номера элементов должны быть от 1 до {numbers.Length}!");
            }
            int firstNumber = numbers[firstIndex - 1];
            int secondNumber = numbers[secondIndex - 1];
            int sum = firstNumber + secondNumber;
            Console.WriteLine($"Сумма элементов {firstIndex} и {secondIndex}:");
            Console.WriteLine($"{firstNumber} + {secondNumber} = {sum}");
        }
        static void Main(string[] args)
        {
            while (true) 
            {
                Console.Clear();
                Console.Title = "Интересное задание";
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Здравствуйте!");
                Console.ForegroundColor = ConsoleColor.Green;
                int[] numbers = new int[10];
                try
                {
                    Console.WriteLine("Выберите действие");
                    Console.WriteLine("1 - ввод чисел с клавиатуры");
                    Console.WriteLine("2 - генерация случайных чисел");
                    Console.Write("Ваш выбор?\n ");
                    string choise = Convert.ToString(Console.ReadLine());
                    if (choise == "1")
                    {
                        InputNumbers(numbers);
                    }
                    else if (choise == "2")
                    {
                        GenerateNumbers(numbers);
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор");
                        continue;
                    }
                    DisplayMass(numbers);
                    SumMass(numbers);
                }
                catch (IndexOutOfRangeException ORE)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка:{ORE.Message}");
                    Console.ResetColor();
                }
                catch (FormatException fEx)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка:{fEx.Message}");
                    Console.ResetColor();
                }
                catch (OverflowException oEx)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка: {oEx.Message}");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                    Console.ResetColor();
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - Новое заполнение массив");
                Console.WriteLine("0 - Выйти из программы");
                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("Новый массив...");
                        break;
                    case "0":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Программа завершена.");
                        Console.ReadKey();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неверный выбор! Программа будет продолжена.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}