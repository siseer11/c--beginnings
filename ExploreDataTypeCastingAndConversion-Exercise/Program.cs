int n = 10;
string myString = "4";

string result = myString + n;
Console.WriteLine(result); // 410



/*
* the compiler does the conversion automaticly, because:
* "When you know you're performing a widening conversion, you can rely on implicit conversion. The compiler handles implicit conversions."
*/
int myInt = 10;
Console.WriteLine($"int: {myInt}"); // 10
decimal myDecimal = myInt;
Console.WriteLine($"decimal: {myDecimal}"); // 10


/*
* Cast "explicit conversion" (in this cae its a narrowing conversion)
*/
decimal myDecimal2 = 3.14m;
Console.WriteLine($"decimal: {myDecimal}"); //3.14

int myInt2 = (int)myDecimal2;
Console.WriteLine($"int: {myInt}"); // 3



/*
* Convert to new type
*/

// ToString();

int a = 10;
int b = 11;

Console.WriteLine(a.ToString() + b.ToString()); // 1011;

// Parse();
string x = "11";
string y = "2";

Console.WriteLine(int.Parse(x) + int.Parse(y)); // 13

// Convert
string p = "12";
string g = "4";
Console.WriteLine(Convert.ToInt32(p) + Convert.ToInt32(g)); // 16

// Convert will round the value, while casting will truncate;
int value = (int)1.5m; // casting truncates
Console.WriteLine(value);

int valueNew = Convert.ToInt32(1.5m); // converting rounds up
Console.WriteLine(valueNew);


// TryParse, to make sure that the string is a number, use the TryParse instead of Parse, which will generate a runtime error in case the string is not a valid number ex Parse("5x");
// There is also decimal.TryParse and so on
string myNumberString = "11";
int numberResult;


if (int.TryParse(myNumberString, out numberResult))
{
	Console.WriteLine($"The parse went well, here is your number: {numberResult}");
}
else
{
	Console.WriteLine("The input is not a valid number");
}




/*
* Exercises:
*/
string[] values = { "12,3", "45", "ABC", "11", "DEF" };

string message = "";
decimal total = 0m;

foreach (string element in values)
{
	decimal h;
	if (decimal.TryParse(element, out h))
	{
		total += h;
	}
	else
	{
		message += element;
	}
}
;

Console.WriteLine($"Message: {message}");
Console.WriteLine($"Total: {total}");





/*
* Ex 2
*/
int value1 = 11;
decimal value2 = 6.2m;
float value3 = 4.3f;

// Your code here to set result1
// Hint: You need to round the result to nearest integer (don't just truncate)
Console.WriteLine($"Divide value1 by value2, display the result as an int: {Convert.ToInt32(value1 / value2)}");

// Your code here to set result2
Console.WriteLine($"Divide value2 by value3, display the result as a decimal: {value2 / Convert.ToDecimal(value3)}");

// Your code here to set result3
Console.WriteLine($"Divide value3 by value1, display the result as a float: {value3 / value1}");