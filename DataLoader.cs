using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace TotoAnalyzer;

public class DataLoader
{
    private const string SiteUrl = "https://info.toto.bg/statistika/6x49";
    private readonly HttpClient _client = new();

    public async Task<IEnumerable<Draw>> LoadAllDrawsAsync()
    {
        string html = await _client.GetStringAsync(SiteUrl);
        var links = GetFileLinks(html);

        List<Draw> allDraws = new();

        foreach (var link in links)
        {
            try
            {
                Console.WriteLine($"Изтегляне на данни за {link.Year} г.");

                byte[] data = await _client.GetByteArrayAsync(link.Url);

                string text = link.Url.EndsWith(".docx", StringComparison.OrdinalIgnoreCase)
                    ? ReadDocxText(data)
                    : ReadTextFile(data);

                var draws = ParseDraws(text, link.Year);
                allDraws.AddRange(draws);
            }
            catch
            {
                Console.WriteLine($"Грешка при зареждане на {link.Year} г.");
            }
        }

        return allDraws;
    }

    private List<(int Year, string Url)> GetFileLinks(string html)
    {
        List<(int Year, string Url)> result = new();

        var matches = Regex.Matches(
            html,
            @"href=""(?<url>[^""]+\.(txt|docx))""[^>]*>\s*(?<year>19\d{2}|20\d{2})",
            RegexOptions.IgnoreCase);

        foreach (Match match in matches)
        {
            string url = match.Groups["url"].Value;
            int year = int.Parse(match.Groups["year"].Value);

            if (url.StartsWith("/"))
                url = "https://info.toto.bg" + url;

            result.Add((year, url));
        }

        return result
            .GroupBy(x => x.Year)
            .Select(g => g.First())
            .OrderBy(x => x.Year)
            .ToList();
    }

    private string ReadTextFile(byte[] data)
    {
        string text = Encoding.UTF8.GetString(data);

        if (text.Contains('�'))
            text = Encoding.GetEncoding(1251).GetString(data);

        return text;
    }

    private string ReadDocxText(byte[] data)
    {
        using MemoryStream stream = new(data);
        using ZipArchive archive = new(stream);

        var entry = archive.GetEntry("word/document.xml");

        if (entry == null)
            return "";

        using StreamReader reader = new(entry.Open());
        string xml = reader.ReadToEnd();

        XDocument document = XDocument.Parse(xml);

        return string.Join(Environment.NewLine,
            document.Descendants()
                .Where(x => x.Name.LocalName == "t")
                .Select(x => x.Value));
    }

    private IEnumerable<Draw> ParseDraws(string text, int year)
    {
        List<Draw> result = new();

        string[] lines = text.Split('\n');

        foreach (string line in lines)
        {
            var numbers = Regex.Matches(line, @"\d+")
                .Select(m => int.Parse(m.Value))
                .ToList();

            if (numbers.Count < 7)
                continue;

            int drawNumber = numbers[0];

            var winningNumbers = numbers
                .Skip(1)
                .Where(n => n >= 1 && n <= 49)
                .Take(6)
                .ToList();

            if (winningNumbers.Count == 6)
            {
                result.Add(new Draw
                {
                    Year = year,
                    DrawNumber = drawNumber,
                    Numbers = winningNumbers
                });
            }
        }

        return result;
    }
}
