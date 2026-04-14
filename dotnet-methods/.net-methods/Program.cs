using System.Diagnostics.Metrics;

Random dice = new();
int roll = dice.Next(101);
Console.WriteLine(roll);




int firstValue = 500;
int secondValue = 600;
int largerValue = System.Math.Max(firstValue,secondValue);

Console.WriteLine(largerValue);

Console.WriteLine(System.Math.Pow(3,3));