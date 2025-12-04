string filePath = Path.Combine(AppContext.BaseDirectory, "input.txt");

double count = 0;

try
{
    List<List<char>> matrex = [];
    matrex.AddRange(File.ReadLines(filePath).Select(line => line.ToCharArray().ToList()));

    while (true)
    {
        var canDoAgan = false;

        List<List<int>> indexesToRemove = [];

        for (var i = 0; i < matrex.Count; i++)
        {
            for (var j = 0; j < matrex[i].Count; j++)
            {
                var rollCount = 0;

                if (matrex[i][j] != '.')
                {
                    try
                    {
                        if (CheckUp(i, j, matrex))
                        {
                            rollCount++;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        if (CheckDiagonalUpLeft(i, j, matrex))
                        {
                            rollCount++;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        if (CheckDiagonalUpRight(i, j, matrex))
                        {
                            rollCount++;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        if (CheckDown(i, j, matrex))
                        {
                            rollCount++;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        if (CheckDiagonalDownLeft(i, j, matrex))
                        {
                            rollCount++;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        if (CheckDiagonalDownRight(i, j, matrex))
                        {
                            rollCount++;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        if (CheckLeft(i, j, matrex))
                        {
                            rollCount++;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        if (CheckRight(i, j, matrex))
                        {
                            rollCount++;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    if (rollCount < 4)
                    {
                        indexesToRemove.Add([i, j]);
                        count++;
                        canDoAgan = true;
                    }
                }
            }
        }

        Console.WriteLine("----------------------------------------------");

        DrowMitrix(matrex);

        foreach (var VARIABLE in indexesToRemove)
        {
            matrex[VARIABLE[0]][VARIABLE[1]] = '.';

            Console.WriteLine(string.Join("", VARIABLE));
        }

        if (!canDoAgan)
        {
            break;
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}

System.Console.WriteLine($"count => {count}");


static bool CheckUp(int i, int j, List<List<char>> matrex)
{
    var result = matrex[i - 1][j] == '@';
    return result;
}

static bool CheckDown(int i, int j, List<List<char>> matrex)
{
    return matrex[i + 1][j] == '@';
}

static bool CheckLeft(int i, int j, List<List<char>> matrex)
{
    return matrex[i][j - 1] == '@';
}

static bool CheckRight(int i, int j, List<List<char>> matrex)
{
    return matrex[i][j + 1] == '@';
    ;
}

static bool CheckDiagonalUpLeft(int i, int j, List<List<char>> matrex)
{
    return matrex[i - 1][j - 1] == '@';
}

static bool CheckDiagonalUpRight(int i, int j, List<List<char>> matrex)
{
    return matrex[i - 1][j + 1] == '@';
}

static bool CheckDiagonalDownLeft(int i, int j, List<List<char>> matrex)
{
    return matrex[i + 1][j - 1] == '@';
}

static bool CheckDiagonalDownRight(int i, int j, List<List<char>> matrex)
{
    return matrex[i + 1][j + 1] == '@';
}

static void DrowMitrix(List<List<char>> list)
{
    foreach (var t in list)
    {
        foreach (var t1 in t)
        {
            Console.Write(t1);
        }

        Console.WriteLine();
    }
}