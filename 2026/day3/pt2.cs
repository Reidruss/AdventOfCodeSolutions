using System.ComponentModel;
using System.IO;

char[][] forrest = File.ReadAllLines("day3/input.txt")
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

        for (int i2 = i; i2 < forrest.Length; ++i2)
        {
            for (int j2 = j+1; j2 < forrest[i].Length; ++j2)
            {
                if (forrest[i2][j2] != '#')
                {
                    continue;
                }

                int di = i2 - i;
                int dj = j2 - j;
                
                int ibl = i + dj;
                int jbl = j - di;
                int ibr = ibl + di;
                int jbr = jbl + dj;

                if (ibl >= forrest.Length 
                    || jbl < 0
                    || ibr >= forrest.Length
                    || jbr < 0)
                {
                    continue;
                }

                if (forrest[ibl][jbl] == '#' 
                    && forrest[ibr][jbr] == '#')
                {
                    squares++;
                }
            }
        }
    }
}

Console.WriteLine(squares);