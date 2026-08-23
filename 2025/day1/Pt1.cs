using System.IO;

string[] lines = File.ReadAllLines("input.txt");

int currentPos = 50;

int password = 0;

foreach(string line in lines)
{
  int rotation = line.StartsWith("L")
    ? -(int.Parse(line[1..]))
    : (int.Parse(line[1..]));

  currentPos = ((currentPos + rotation) % 100 + 100) % 100;

  if (currentPos == 0) password++;
}

Console.WriteLine(password);
