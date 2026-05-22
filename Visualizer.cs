namespace TotoAnalyzer;

public static class Visualizer
{
    public static void ShowBarChart(Dictionary<int, int> data)
    {
        if (data.Count == 0)
        {
            Console.WriteLine("Няма данни.");
            return;
        }

        int max = data.Values.Max();

        foreach (var item in data)
        {
            int barLength = item.Value * 40 / max;
            string bar = new string('#', barLength);

            Console.WriteLine($"{item.Key,2} | {bar,-40} {item.Value}");
        }
    }

    public static void ShowHeatMap(Dictionary<int, int> frequencies)
    {
        if (frequencies.Count == 0)
        {
            Console.WriteLine("Няма данни.");
            return;
        }

        var ordered = frequencies
            .OrderByDescending(x => x.Value)
            .ToList();

        int hotLimit = (int)(ordered.Count * 0.30);
        int coldStart = (int)(ordered.Count * 0.70);

        for (int number = 1; number <= 49; number++)
        {
            int index = ordered.FindIndex(x => x.Key == number);

            if (index < hotLimit)
                Console.ForegroundColor = ConsoleColor.Red;
            else if (index >= coldStart)
                Console.ForegroundColor = ConsoleColor.Cyan;
            else
                Console.ForegroundColor = ConsoleColor.Yellow;

            Console.Write($"{number,3}");
            Console.ResetColor();

            if (number % 7 == 0)
                Console.WriteLine();
        }
    }
}
