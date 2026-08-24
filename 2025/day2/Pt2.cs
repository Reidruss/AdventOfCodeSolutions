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

    string double_val = $"{val_str[1..]}{val_str[..^1]}";
    
    if (double_val.Contains(val_str)) invalidIdSum += val;
  }
}
Console.WriteLine(invalidIdSum);
