using System;

class Program
{
    static void Main()
    {
        // Начальные переменные
        int totalWater;
        int totalMilk;
        int americanoCount = 0;
        int latteCount = 0;
        int totalEarnings = 0;

        // Запрос у пользователя, сколько всего воды и молока
        Console.WriteLine("Введите количество воды (мл):");
        totalWater = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите количество молока (мл):");
        totalMilk = int.Parse(Console.ReadLine());

        while (true)
        {
            Console.WriteLine("\nКакой напиток хотите заказать? (1 - Американо, 2 - Латте, 0 - Выход)");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 0)
            {
                break; // Прекращаем работу программы
            }

            switch (choice)
            {
                case 1: // Американо
                    if (totalWater >= 300)
                    {
                        totalWater -= 300;
                        americanoCount++;
                        totalEarnings += 150;
                        Console.WriteLine("Ваш напиток готов.");
                    }
                    else
                    {
                        Console.WriteLine("Не хватает воды.");
                    }
                    break;

                case 2: // Латте
                    if (totalWater >= 30 && totalMilk >= 270)
                    {
                        totalWater -= 30;
                        totalMilk -= 270;
                        latteCount++;
                        totalEarnings += 170;
                        Console.WriteLine("Ваш напиток готов.");
                    }
                    else if (totalWater < 30)
                    {
                        Console.WriteLine("Не хватает воды.");
                    }
                    else
                    {
                        Console.WriteLine("Не хватает молока.");
                    }
                    break;

                default:
                    Console.WriteLine("Некорректный выбор. Пожалуйста, выберите 1 или 2.");
                    break;
            }

            // Проверяем, хватает ли еще ингредиентов
            if (totalWater < 30 && totalMilk < 270)
            {
                // Если не хватает ни воды, ни молока, заканчиваем работу программы
                break;
            }
            else if (totalWater < 300 && totalMilk < 270 && totalWater < 30)
            {
                break;
            }
        }

        // Отчет по итогам работы аппарата
        Console.WriteLine("\nОтчет:");
        Console.WriteLine($"Остаток воды: {totalWater} мл");
        Console.WriteLine($"Остаток молока: {totalMilk} мл");
        Console.WriteLine($"Всего приготовлено Американо: {americanoCount}");
        Console.WriteLine($"Всего приготовлено Латте: {latteCount}");
        Console.WriteLine($"Итоговый заработок: {totalEarnings} рублей");
        Console.WriteLine("Ингредиенты подошли к концу. Программа завершена.");
    }
}
