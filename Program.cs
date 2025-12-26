using System;

namespace HelloWorldApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Запрашиваем имя пользователя
            Console.Write("Введите ваше имя: ");
            string name = Console.ReadLine();

            // Запрашиваем возраст пользователя
            Console.Write("Введите ваш возраст: ");
            string age = Console.ReadLine();

            // Выводим приветственное сообщение
            Console.WriteLine($"Привет, {name}! Вам {age} лет.");

            // Задержка перед закрытием консоли
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
