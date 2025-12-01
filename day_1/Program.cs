string filePath = Path.Combine(AppContext.BaseDirectory, "input.txt");

int[] GEAR = [];
int currantPosition = 50;
int count = 0;

for (int i = 0; i < 100; i++)
{
    GEAR.Append(i);
}

try
{
    foreach (string line in File.ReadLines(filePath))
    {
        // Process each line here
        string direction = line.Substring(0, 1);
        int amount = int.Parse(line.Substring(1, line.Length - 1));

        (int nextPosition, int passThrow0Count) = GetNextPosition(direction, amount, currantPosition);

        currantPosition = nextPosition;

        if (currantPosition == 0)
        {
            count++;
        }

        count += passThrow0Count;

        ///
        System.Console.WriteLine($"line {line}");
        System.Console.WriteLine($"nextPosition {nextPosition}");
        System.Console.WriteLine($"passThrow0Count {passThrow0Count}");
        System.Console.WriteLine("-------------------------------");
    }

    System.Console.WriteLine(count);
}
catch (FileNotFoundException)
{
    Console.WriteLine($"Error: File not found at '{filePath}'");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}

static (int nextPosition, int passThrow0Count) GetNextPosition(string direction, int amount, int currantPosition)
{

    int nextPosition = currantPosition;
    int passThrow0Count = 0;

    for (int i = 1; i <= amount; i++)
    {
        if (direction == "R")
        {
            if (nextPosition + 1 > 99)
            {
                nextPosition = 0;
            }
            else
            {
                nextPosition++;
            }
        }
        else
        {
            if (nextPosition - 1 < 0)
            {
                nextPosition = 99;
            }
            else
            {
                nextPosition--;
            }
        }

        if (nextPosition == 0 && i!=amount)
        {
            passThrow0Count++;
        }
    }

    return (nextPosition, passThrow0Count);
}