using System;
using System.Diagnostics;
using System.Linq.Expressions;

string input = await File.ReadAllTextAsync("2026/day2/input.txt");
int curIdx = 0;
long distance = 0;

Dictionary<char, int> stepOccurances = [];

// Populate our occurance dictionary
foreach (char c in input.ToCharArray())
{
    if (stepOccurances.TryGetValue(c, out int count))
    {
        stepOccurances[c] = count + 1;
    }
    else
    {
        stepOccurances[c] = 1;
    }
}


int numUniqueSteps = stepOccurances.Count;
for (int i = 0; i < numUniqueSteps; ++i)
{
    int[] optimalSteps = GetOptimalStepsByDistance(curIdx);

    int currentStepDistance = 6;
    foreach (int step in optimalSteps)
    {
        if (stepOccurances.TryGetValue(GetStepCharByIndex(step), out int count))
        {
            if (curIdx == step)
            {
                distance += 6;
            }
            else if(step < curIdx)
            {
                distance += 6 - (curIdx - step);
            }
            else
            {
                distance += step - curIdx;
            }

            distance += 6 * (count-1);
            stepOccurances.Remove(GetStepCharByIndex(step));
            curIdx = step;
            break;
        }

        currentStepDistance -= 1;
    }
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

static char GetStepCharByIndex(int index) => index switch 
{
    0 => 'r',
    1 => 'o',
    2 => 'y',
    3 => 'g',
    4 => 'b',
    5 => 'v',
    _ => throw new InvalidOperationException(),
};

static int[] GetOptimalStepsByDistance(int curIdx)
{
    if (curIdx == 0)
    {
        return [0, 5, 4, 3, 2, 1];
    }
    else if (curIdx == 1)
    {
        return [1, 0, 5, 4, 3, 2];
    }
    else if (curIdx == 2)
    {
        return [2, 1, 0, 5, 4, 3];
    }
    else if (curIdx == 3)
    {
        return [3, 2, 1, 0, 5, 4];
    }
    else if (curIdx == 4)
    {
        return [4, 3, 2, 1, 0, 5];
    }
    else
    {
        return [5, 4, 3, 2, 1, 0];
    }
}

