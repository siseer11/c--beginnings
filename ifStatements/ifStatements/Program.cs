Random dice = new();

int roll1 = dice.Next(1,10);
int roll2 = dice.Next(1,10);
int roll3 = dice.Next(1,10);

var total = roll1 + roll2 + roll3;

if((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
{
	if((roll1 == roll2) && (roll2 == roll3))
	{
		total+=6;
		Console.WriteLine("YOU HIT A Triple, total +6!");
	} else
	{
		total += 2;
		Console.WriteLine("YOU HIT A DOUBLE, total +2!");
	}

}


if(total > 15)
{
	Console.WriteLine("YOU WON!");
} else if (total >= 10)
{
	Console.WriteLine("YOU WON 0.0000001 dolars!");
} else 
{
	Console.WriteLine($"YOU LOST! only {total}");
}






/*

	Find out how many "o" are in a string,
	split the string, go over each char and put it back together.

*/
string str = "The quick brown fox jumps over the lazy dog.";
char[] charMessage = str.ToCharArray();
int x = 0;

foreach (char i in charMessage) 
{ 
	if (i == 'o') 
	{ 
		x++;
	} 
}

string new_message = new String(charMessage);

Console.WriteLine(new_message);
Console.WriteLine($"'o' appears {x} times.");





int[] ints = [10,20,30,40];

for(int i = 0; i < ints.Length; i++)
{
	Console.WriteLine($"Im writting from a for loop, {ints[i]}");
}

foreach(int valueInInts in ints) {
		Console.WriteLine($"Im writting from a foreach loop, {valueInInts}");
}