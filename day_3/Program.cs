string filePath = Path.Combine(AppContext.BaseDirectory, "input.txt");

double count = 0;

try
{
    foreach (string line in File.ReadLines(filePath))
    {
        List<int> ints = [.. line.ToArray().ToList().Select(e => int.Parse(e.ToString()))];

        double max = FindMax(ints);
        count += max;

    }
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}

System.Console.WriteLine($"count => {count}");

static double FindMax(List<int> numbers)
{
    List<int> result = [];
    int pointer = 0;

    int lastIndex = 0;
    for (int i = 0; i < numbers.Count; i++)
    {

        int maxIndex = Math.Min(numbers.Count - 11 + pointer, numbers.Count);
        if (i==maxIndex)
        {
            continue;
        }

        List<int> arrayToCompare = numbers[i..maxIndex];

        if (numbers[i] == arrayToCompare.Max() && result.Count < 12)
        {
            lastIndex = i;
            result.Add(numbers[i]);
            pointer++;
        }
    }

    string concat = string.Join("", result.Select(e => e.ToString()));

    return double.Parse(concat);
}

static void PrintListOfInts(List<int> l, string Message) => System.Console.WriteLine(Message + " => " + string.Join("", l));
static void PrintListOfChars(List<char> l, string Message) => System.Console.WriteLine(Message + " => " + string.Join("", l));