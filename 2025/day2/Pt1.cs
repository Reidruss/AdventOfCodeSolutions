using System.IO;

string content = File.ReadAllText("input.txt");
string[] ranges = content.Split(',');

long invalidIdSum = 0;

foreach (string range in ranges)
{
  string[] parts = range.Split('-');

  long start = long.Parse(parts[0]);
  long end = long.Parse(parts[1]);
  
  for (long val = start; val <= end; ++val)
  {
    string val_str = val.ToString();

    if (val_str.Length % 2 != 0) continue;

    int half = val_str.Length / 2;
    if (val_str[..half] == val_str[half..]) invalidIdSum += val;
  }
}
Console.WriteLine(invalidIdSum);
