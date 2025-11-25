using System;

namespace lab3_isp231
{
    internal class Program
    {
        
        enum TrafficLight { Red, Yellow, Green }
        enum OrderStatus { New, Processing, Shipped, Delivered }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

           
            TrafficLight current = TrafficLight.Green;
            TrafficLight next = (TrafficLight)(((int)current + 1) % 3);
            Console.WriteLine(next);

            OrderStatus status = OrderStatus.Processing;
            bool canCancel = status == OrderStatus.New || status == OrderStatus.Processing;
            Console.WriteLine(canCancel);

            
            for (int i = 10; i >= 1; i--)
            {
                Console.WriteLine(i);
            }

            int number = 5;
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} x {i} = {number * i}");
            }

            string message = "Запомни: всего одна ошибка и ты ошибся.";
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(message);
            }

            Console.Write("Введите число: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i <= n; i++)
            {
                Console.WriteLine($"Квадрат числа {i} равен {i * i}");
            }

            Console.Write("Введите предложение: ");
            string text = Console.ReadLine();
            Console.Write("Введите количество повторений: ");
            int repeat = int.Parse(Console.ReadLine());
            for (int i = 0; i < repeat; i++)
            {
                Console.WriteLine(text);
            }

            bool allEven = true;
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Введите число {i + 1}: ");
                int num = int.Parse(Console.ReadLine());
                if (num % 2 != 0)
                {
                    allEven = false;
                }
            }
            Console.WriteLine(allEven ? "YES" : "NO");

            Console.WriteLine("Добро пожаловать на стрельбище!");
            Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");
            int shots = 0;
            for (int i = 0; ; i++)
            {
                Console.Write("Нажмите Enter для выстрела: ");
                string input = Console.ReadLine();
                if (input == "Стоп")
                {
                    break;
                }
                Console.WriteLine("Выстрел совершен.");
                shots++;
            }
            Console.WriteLine($"Стрельба завершена. Израсходовано боеприпасов: {shots}");
        }
    }
}