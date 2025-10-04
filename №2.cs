using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите шестизначный номер билета:");
        int ticketNumber = int.Parse(Console.ReadLine());

        // Убедимся, что номер билета является шестизначным
        if (ticketNumber < 100000 || ticketNumber > 999999)
        {
            Console.WriteLine("Ошибка: номер билета должен быть шестизначным.");
            return;
        }

        int firstHalf = ticketNumber / 1000; // Берем первые три цифры
        int secondHalf = ticketNumber % 1000; // Берем последние три цифры

        // Вычисляем суммы
        int sumFirstHalf = (firstHalf / 100) + (firstHalf / 10 % 10) + (firstHalf % 10);
        int sumSecondHalf = (secondHalf / 100) + (secondHalf / 10 % 10) + (secondHalf % 10);

        // Проверяем, счастливый ли билет
        if (sumFirstHalf == sumSecondHalf)
        {
            Console.WriteLine("Билет счастливый!");
        }
        else
        {
            Console.WriteLine("Билет не счастливый.");
        }
    }
}