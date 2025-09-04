
using System;

namespace ConsoleApp1
{
    class Program
    {
        //Базовый 30 баллов
        //Функция, которая принимает имя и выводит приветствие
        static void PrintName(string name)
        {
            Console.WriteLine("Привет, " + name + "!");
        }
        //Функция, которая принимает число и возвращает его квадрат
        static int Square(int number)
        {
            return number * number;
        }
        //Вызов функций в Main
        static void Main()
        {
            Console.WriteLine("Введите имя:");
            string name = Console.ReadLine();
            PrintName(name);

            Console.WriteLine("Введите число:");
            int num = int.Parse(Console.ReadLine()); // сразу преобразуем в число
            int result = Square(num);
            Console.WriteLine("Квадрат числа: " + result);
        }     
    }
}


//using System;

//namespace ConsoleApp1
//{
//    class Program
//    {
//        //средний уровень
//        //Функция, возвращающая большее из двух чисел
//        static int MaxNumber(int a, int b)
//        {
//            if (a > b)
//                return a;
//            else
//                return b;
//        }
//        //Функция, проверяющая, чётное ли число
//        static bool IsEven(int n)
//        {
//            return n % 2 == 0;
//        }
//        // Вызов функций из Main
//        static void Main()
//        {
//            Console.WriteLine("Введите первое число:");
//            int num1 = int.Parse(Console.ReadLine());

//            Console.WriteLine("Введите второе число:");
//            int num2 = int.Parse(Console.ReadLine());

//            int max = MaxNumber(num1, num2);
//            Console.WriteLine("Большее число: " + max);

//            Console.WriteLine("Введите число для проверки на чётность:");
//            int n = int.Parse(Console.ReadLine());

//            bool even = IsEven(n);
//            Console.WriteLine("Число чётное? " + even);
//        }
//    }
//}


//using System;

//namespace ConsoleApp1
//{
//    class Program
//    {
//        //продвинутый уровень
//        //Функция для вычисления факториала
//        static int Factorial(int n)
//        {
//            int result = 1;   //начинает с 1, так как умножение
//            for (int i = 1; i <= n; i++)
//            {
//                result = result * i;  // умножает по очереди все числа
//            }
//            return result;  // возвращает итог
//        }

//        //Вызов функции и вывод результата
//        static void Main()
//        {
//            Console.WriteLine("Введите число:");
//            int num = int.Parse(Console.ReadLine());

//            int fact = Factorial(num);  // вызывает функцию
//            Console.WriteLine("Факториал числа " + num + " = " + fact);
//        }
//    }
//}
