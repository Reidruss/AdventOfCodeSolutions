using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

var ids = new Dictionary<int, int>();

string[] lines = await File.ReadAllLinesAsync("input.txt");

// 1. Count the occurrences of each ID in the input file
foreach (string line in lines)
{
    var id = int.Parse(line);

    if (ids.TryGetValue(id, out int count))
    {
        ids[id] = count + 1;
    }
    else
    {
        ids[id] = 1;
    }
}


// 2. Sort and grab the 3 most populated IDs
IEnumerable<int> topThreeIds = ids.OrderByDescending(kvp => kvp.Value)
    .Take(3)
    .Select(kvp => kvp.Key);

// 3. Calculate the product of the 3 most populated IDs
long product = topThreeIds.Aggregate(1L, (acc, id) => acc * id);
Console.WriteLine($"The product of the 3 most populated IDs is: {product}");