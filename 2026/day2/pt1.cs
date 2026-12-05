using System;

string input = await File.ReadAllTextAsync("input.txt");
int curIdx = 0;
long distance = 0;

foreach (char c in input.ToCharArray())
{
    int destIndex = GetStepIndex(c);
    
    if (curIdx == destIndex)
    {
        distance += 6;
    }
    else if(destIndex < curIdx)
    {
        distance += 6 - (curIdx - destIndex);
    }
    else
    {
        distance += destIndex - curIdx;
    }

    curIdx = destIndex;
}

Console.WriteLine(distance);

static int GetStepIndex(char c) => c switch 
{
    'r' => 0,
    'o' => 1,
    'y' => 2,
    'g' => 3,
    'b' => 4,
    'v' => 5,
    _ => throw new InvalidOperationException(),
};

