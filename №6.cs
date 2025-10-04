using System;

class Program
{
    static void Main()
    {
        // Ввод данных
        Console.Write("Введите количество модулей (n): ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Введите ширину модуля (a): ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите высоту модуля (b): ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Введите высоту поля (h): ");
        int h = int.Parse(Console.ReadLine());

        Console.Write("Введите ширину поля (w): ");
        int w = int.Parse(Console.ReadLine());

        // Начинаем анализ для нахождения максимальной толщины защиты d
        int maxD = 0;

        // Итерация по допустимым значениям толщины d
        while (true)
        {
            // Рассчитываем размеры модуля с защитой
            int moduleWidth = a + 2 * maxD;
            int moduleHeight = b + 2 * maxD;

            // Проверяем, можем ли мы разместить n модулей на поле h x w
            int modulesPerRow = w / moduleWidth;
            int rowsAvailable = h / moduleHeight;

            // Общее количество модулей, которые можно разместить
            int totalModules = rowsAvailable * modulesPerRow;

            // Если мы можем разместить все n модулей, увеличиваем d
            if (totalModules >= n)
            {
                maxD++;
            }
            else
            {
                break; // Прекращаем, если уже не можем разместить все модули
            }
        }

        // Вывод результата
        Console.WriteLine($"Максимальная толщина слоя дополнительной защиты d: {maxD - 1} метров");
    }
}
