using System;

class Program
{
    static void Main(string[] args)
    {
        // Ввод чисел M (числитель) и N (знаменатель)
        Console.Write("Введите числитель (M): ");
        int M = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите знаменатель (N): ");
        int N = Convert.ToInt32(Console.ReadLine());

        // Проверка на ноль в знаменателе
        if (N == 0)
        {
            Console.WriteLine("Знаменатель не может быть равен нулю.");
            return;
        }

        // Получение НОД
        int gcd = GCD(M, N);

        // Сокращение дроби
        int reducedM = M / gcd;
        int reducedN = N / gcd;

        // Вывод результата
        Console.WriteLine($"Несократимая дробь: {reducedM}/{reducedN}");
    }

    // Метод для вычисления НОД
    static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return Math.Abs(a); // Возвращаем модуль, если числа отрицательные
    }
}
