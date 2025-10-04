using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Загадайте число от 0 до 63 (включительно), а я постараюсь его угадать за 7 вопросов.");
        
        int low = 0;
        int high = 63;

        for (int i = 0; i < 7; i++)
        {
            int mid = (low + high) / 2;
            Console.WriteLine($"Ваше число больше чем {mid}? (введите 1 для 'да' или 0 для 'нет')");
            
            int response;
            while (!int.TryParse(Console.ReadLine(), out response) || (response != 0 && response != 1))
            {
                Console.WriteLine("Пожалуйста, введите 1 (да) или 0 (нет).");
            }

            if (response == 1)
            {
                low = mid + 1; // Искусственно устанавливаем нижнюю границу
            }
            else
            {
                high = mid; // Искусственно устанавливаем верхнюю границу
            }

            // Проверяем, угадали ли мы число
            if (low == high)
            {
                Console.WriteLine($"Ваше число: {low}");
                return;
            }
        }

        Console.WriteLine($"ошиюка.");
    }
}
