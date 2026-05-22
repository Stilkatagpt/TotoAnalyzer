namespace TotoAnalyzer;

public class Statistics
{
    private readonly IEnumerable<Draw> _draws;

    public Statistics(IEnumerable<Draw> draws)
    {
        _draws = draws;
    }

    public Dictionary<int, int> GetTopNumbers(int n)
    {
        return _draws
            .SelectMany(d => d.Numbers)
            .GroupBy(number => number)
            .OrderByDescending(g => g.Count())
            .Take(n)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public List<(int Number1, int Number2, int Count)> GetHotPairs(int n)
    {
        return _draws
            .SelectMany(draw =>
                from a in draw.Numbers
                from b in draw.Numbers
                where a < b
                select new { A = a, B = b })
            .GroupBy(pair => new { pair.A, pair.B })
            .OrderByDescending(g => g.Count())
            .Take(n)
            .Select(g => (g.Key.A, g.Key.B, g.Count()))
            .ToList();
    }

    public Dictionary<string, int> GetDistributionByTens()
    {
        return _draws
            .SelectMany(d => d.Numbers)
            .GroupBy(n =>
            {
                if (n <= 10) return "1-10";
                if (n <= 20) return "11-20";
                if (n <= 30) return "21-30";
                if (n <= 40) return "31-40";
                return "41-49";
            })
            .ToDictionary(g => g.Key, g => g.Count());
    }
}
