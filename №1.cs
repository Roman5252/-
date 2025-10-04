using System;

class Program
{
    // Функция для вычисления факториала
    static double Factorial(int n)
    {
        if (n == 0)
            return 1;
        double result = 1;
        for (int i = 1; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }

    // Функция для вычисления значения e^x с заданной точностью
    static double CalculateExponential(double x, double e)
    {
        double sum = 0.0;
        int n = 0;
        double term;

        do
        {
            term = Math.Pow(x, n) / Factorial(n);
            sum += term;
            n++;
        }
        while (Math.Abs(term) > e);

        return sum;
    }

    // Функция для вычисления n-го члена ряда
    static double CalculateNthTerm(int n, double x)
    {
        return Math.Pow(x, n) / Factorial(n);
    }

    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите точность e (e < 0.01): ");
        double e = Convert.ToDouble(Console.ReadLine());

        if (e >= 0.01)
        {
            Console.WriteLine("Ошибка: точность e должна быть меньше 0.01");
            return;
        }

        double result = CalculateExponential(x, e);
        Console.WriteLine($"Результат e^x с точностью {e}: {result}");

        Console.Write("Введите значение n для нахождения n-го члена ряда: ");
        int n = Convert.ToInt32(Console.ReadLine());

        double nthTerm = CalculateNthTerm(n, x);
        Console.WriteLine($"n-й член ряда (n={n}): {nthTerm}");
    }
}