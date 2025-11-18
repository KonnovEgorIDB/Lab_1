using System;
 
namespace LR_ONE
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа №1. Структура консольного приложения");
            Console.WriteLine("Выполнил: Коннов Егор Владимирович");
            Console.WriteLine("Группа: ИДБ-23-01. Специальность: 09.03.01");
            Console.WriteLine("Дата рождения: 18.07.2005");
            Console.WriteLine("Город: Москва");
            Console.WriteLine("Любимый школьный предмет: информатика");
            Console.WriteLine("Увлечений, хобби, интересы: музыка, фильмы, программирование и разработка");


            int w = 5, x = 4, y = 3;
            double b = 3.2, t = 4.3;
            double Se = w * 111 + b * t - x + y * w;
            Console.WriteLine($"Se = {Se}");

        }
    }
}
