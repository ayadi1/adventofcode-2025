string filePath = Path.Combine(AppContext.BaseDirectory, "input.txt");

string line = File.ReadAllText(filePath);

List<string> ranges = line.Split(",").ToList();

double count = 0;
HashSet<string> trackedAlreadyCounted = [];

ranges.ForEach(range =>
{
    string[] data = range.Split("-");

    double first = double.Parse(data[0]);
    double last = double.Parse(data[1]);

    for (double i = first; i <= last; i++)
    {
        string numberAsString = i.ToString();

        double maxSplitter = numberAsString.Length % 2 == 0 ? numberAsString.Length / 2 : (numberAsString.Length - 1) / 2;

        for (int j = 1; j <= maxSplitter; j++)
        {
            var stringPart = numberAsString.Substring(0, j);
            if (numberAsString.Equals(string.Concat(Enumerable.Repeat(stringPart, numberAsString.Length / j))) && !trackedAlreadyCounted.Contains(numberAsString))
            {
                trackedAlreadyCounted.Add(numberAsString);
                System.Console.WriteLine(string.Concat(Enumerable.Repeat(stringPart, numberAsString.Length / j)));
                count += i;
            }
        }

    }

});

System.Console.WriteLine($"count {count}");