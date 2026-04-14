/*
string[] myArray = new string[3];

myArray[0] = "Abz";
myArray[1] = "PP2";
myArray[2] = "Px1";

Console.WriteLine($"First: {myArray[0]}");
*/

string[] myArray = ["AB2", "AB1", "AB0"];

myArray[0] = "AB1000";
Console.WriteLine($"First: {myArray[0]}");

Console.WriteLine($"The array length is: {myArray.Length}");

// foreach

foreach (string element in myArray)
{
	Console.WriteLine(element);
}


// old way of init an array;
int[] inventory = {200, 450, 700, 175, 250};
int sum = 0;
int bin = 0;

foreach (int items in inventory)
{
	sum+=items;
	bin++;
	Console.WriteLine($"Bin {bin} = {items} items (Running total: {sum})");
}

Console.WriteLine($"There are {sum} in inventory");





/*
* Exercise - Complete a challenge activity for nested iteration and selection statements
*/

string [] elements = ["B123","C234","A345","C15","B177","G3003","C235","B179"];

foreach (string element in elements)
{
	if(element.StartsWith('B'))
	{
		Console.WriteLine(element);
	}
}