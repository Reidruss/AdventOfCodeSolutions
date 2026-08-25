using System.IO;

string[] lines = File.ReadAllLines("input.txt");

int length = lines[0].Length;
int joltage = 0;

foreach (string line in lines)
{
  char battery1 = line[length-2];
  char battery2 = line[length-1];
  
  for (int i = length-3; i >= 0; --i)
  {
    if (line[i] >= battery1)
    {
      if (battery2 < battery1) battery2 = battery1; 
      battery1 = line[i];
    }
  }

  joltage += ((battery1 - '0') * 10) + (battery2 - '0'); 
}

Console.WriteLine(joltage);
