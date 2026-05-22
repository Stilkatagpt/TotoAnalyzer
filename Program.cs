using System.Text;
using TotoAnalyzer;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Зареждане на данни от Спорт Тото...");

DataLoader loader = new();
IEnumerable<Draw> allDraws = await loader.LoadAllDrawsAsync();

Console.WriteLine();
Console.WriteLine($"Общо заредени тиражи: {allDraws.Count()}");
Console.WriteLine("Натисни клавиш за меню...");
Console.ReadKey();

IEnumerable<Draw>? selectedDraws = null;

while (true)
{
    Console.Clear();

    Console.WriteLine("============================================");
    Console.WriteLine("              ТОТО АНАЛИЗАТОР");
    Console.WriteLine("============================================");
    Console.WriteLine(" [1] Избери период");
    Console.WriteLine(" [2] Топ N най-чести числа");
    Console.WriteLine(" [3] Горещи двойки");
    Console.WriteLine(" [4] Разпределение по десетици");
    Console.WriteLine(" [5] Топлинна карта 7x7");
    Console.WriteLine();
    Console.WriteLine(" [0] Изход");
    Console.WriteLine("============================================");
    Console.Write("Избор: ");

    string? choice = Console.ReadLine();

    if (choice == "0")
        break;

    if (choice == "1")
    {
        int fromYear = ReadInt("От година: ");
        int toYear = ReadInt("До година: ");

        selectedDraws = allDraws
            .Where(d => d.Year >= fromYear && d.Year <= toYear)
            .ToList();

        Console.WriteLine($"Избрани тиражи: {selectedDraws.Count()}");
        Wait();
    }
    else
    {
        if (selectedDraws == null)
        {
            Console.WriteLine("Първо избери период с опция [1].");
            Wait();
            continue;
        }

        Statistics statistics = new(selectedDraws);

        if (choice == "2")
        {
            int n = ReadInt("Въведи N: ");

            Console.WriteLine();
            Console.WriteLine("Това са най-често изтегляните числа за избрания период:");

            var topNumbers = statistics.GetTopNumbers(n);
            Visualizer.ShowBarChart(topNumbers);

            Wait();
        }
        else if (choice == "3")
        {
            int n = ReadInt("Въведи N: ");

            Console.WriteLine();
            Console.WriteLine("Това са двойките числа, които най-често се появяват заедно:");

            var pairs = statistics.GetHotPairs(n);

            foreach (var pair in pairs)
                Console.WriteLine($"{pair.Number1,2} и {pair.Number2,2} -> {pair.Count} пъти");

            Wait();
        }
        else if (choice == "4")
        {
            Console.WriteLine();
            Console.WriteLine("Разпределение на всички изтеглени числа по диапазони:");

            var distribution = statistics.GetDistributionByTens();

            foreach (var item in distribution)
                Console.WriteLine($"{item.Key} -> {item.Value}");

            Wait();
        }
        else if (choice == "5")
        {
            Console.WriteLine();
            Console.WriteLine("Топлинна карта 7x7:");
            Console.WriteLine("Червено = горещи, жълто = средни, синьо = студени");
            Console.WriteLine();

            var frequencies = selectedDraws
                .SelectMany(d => d.Numbers)
                .GroupBy(n => n)
                .ToDictionary(g => g.Key, g => g.Count());

            Visualizer.ShowHeatMap(frequencies);

            Wait();
        }
        else
        {
            Console.WriteLine("Невалиден избор.");
            Wait();
        }
    }
}

static int ReadInt(string message)
{
    while (true)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int number))
            return number;

        Console.WriteLine("Моля, въведи валидно цяло число.");
    }
}

static void Wait()
{
    Console.WriteLine();
    Console.WriteLine("Натисни клавиш за продължение...");
    Console.ReadKey();
}
