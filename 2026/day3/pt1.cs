using System.IO;

char[][] forrest = File.ReadAllLines("2026/day3/input.txt")
    .Select(line => line.Select(c => c).ToArray())
    .ToArray();


long squares = 0;
for (int i = 0; i < forrest.Length - 1; ++i)
{
    for (int j = 0; j < forrest[i].Length - 1; ++j)
    {
        if (forrest[i][j] != '#')
        {
            continue;
        }

        for (int rowIdx = j+1; rowIdx < forrest.Length; ++rowIdx)
        {
            if (forrest[i][rowIdx] != '#')
            {
                continue;
            }

            int length = rowIdx - j;

            // Not enough room left in the forrest for a square
            if (length + i >= forrest[i].Length)
            {
                break;
            }

            if (forrest[i + length][j] == '#' && forrest[i + length][rowIdx] == '#')
            {
                squares++;
            }
        }
    }
}

Console.WriteLine(squares);



