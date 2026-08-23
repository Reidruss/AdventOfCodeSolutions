using System.IO;
using System;

string[] lines = File.ReadAllLines("input.txt");

int currentPos = 50;

int password = 0;

foreach(string line in lines)
{
  int rotation = line.StartsWith("L")
    ? -(int.Parse(line[1..]))
    : (int.Parse(line[1..]));
  
  password += rotation > 0
    ? (currentPos + rotation) / 100
    : (Math.Abs(rotation) + (100 - currentPos) % 100) / 100;

  currentPos = ((currentPos + rotation) % 100 + 100) % 100;

}
Console.WriteLine(password);
