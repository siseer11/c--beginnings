/*
* Sort() and Reverse()
*/

string[] pallets = ["B14", "A11", "B12", "A13"];

Array.Sort(pallets);
Console.WriteLine("Sorted:");
foreach (string pallet in pallets)
{
	Console.WriteLine(pallet);
}
Console.WriteLine("======");

Array.Reverse(pallets);
Console.WriteLine("Reversed:");
foreach (string pallet in pallets)
{
	Console.WriteLine(pallet);
}

Console.WriteLine();


/*
* Clear() and Resize()
*/

/*
 Clear just remoevs the content at specified index/length, it does not alter the length of the array.

 The Array.Clear() method enables you to eliminate the contents of specific elements in your array, replacing them with the array's default value. 
 For instance, if you clear an element in a string array, the cleared value is replaced with null. Similarly, when you clear an element in an int array, 
 the replacement is 0 (zero).
*/
string[] names = ["A1", "B0", "C1", "D11", "X2"];

Console.WriteLine($"Names length before clear, {names.Length}");
Array.Clear(names, 0, 2);
Console.WriteLine($"-> Clearing names, 2. length: {names.Length}");

foreach (string name in names)
{
	Console.WriteLine($"-- {name}");
}
Console.WriteLine();

// Resize() . Arrays are not like in JS , they have a fixed size, to add new elements we need to resize the array.
Array.Resize(ref names, 7);
Console.WriteLine($"Names length after resizing, {names.Length}");

//now we can introduce new elements at the end, there is no .push() like in JS
names[5] = "WX1";
names[6] = "WX3";
foreach (string name in names)
{
	Console.WriteLine($"==> {name}");
}
Console.WriteLine();

// Resize can also be used to "shorten arrays"
Array.Resize(ref names, 3);
Console.WriteLine($"Names length after resizing down, {names.Length}");
foreach (string name in names)
{
	Console.WriteLine($"<== {name}");
}





/*
* Split() and Join();
*/
string myName = "Dragos";
char[] splitedName = myName.ToCharArray(); // C# does not have the same .split("") use ToCharArray instead. .Split() exists but it needs somethig to split by ex: Split("-");

Array.Reverse(splitedName);
// string nameReversed = new string(splitedName);
// Console.WriteLine($"Dragos reversed is: {nameReversed}");

string nameJoined = String.Join("-", splitedName); // Join works the same way as JS .join();
Console.WriteLine($"Dragos reversed is: {nameJoined}");

// now we can use Split like in JS
string[] nameJoinedSplited = nameJoined.Split("-");
foreach (string letter in nameJoinedSplited)
{
	Console.WriteLine(letter);
}


/*
* Exercise
*/
string pangram = "The quick brown fox jumps over the lazy dog";

string[] splitedPangram = pangram.Split(" ");

for (int i = 0; i < splitedPangram.Length; i++)
{
	char[] wordChars = splitedPangram[i].ToCharArray();
	Array.Reverse(wordChars);
	splitedPangram[i] = String.Join("", wordChars);
}

Console.WriteLine(String.Join(" ", splitedPangram));