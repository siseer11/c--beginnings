Console.WriteLine("Hello, World!");

Console.Write("This goes,");
Console.Write(" ");
Console.Write("on the same line");

// char
Console.WriteLine('a');
// string
Console.WriteLine("string");

//int
Console.WriteLine(123);
//floating-point literals
 // float ~6-9 digits (precision) f/F
Console.WriteLine(0.5F);
	// double ~15-17 digits (precision)
Console.WriteLine(0.21314);
	// decimal 28-29 digits m/M
Console.WriteLine(12.123123123M);

//boolean
Console.WriteLine(true);
Console.WriteLine(false);



/*
* Variables
*/

char userOption = 'a';
string name;
name = "Dragos";
int score;
decimal salary;
bool done = false;

// implicitly typed local variables
var secondName = "Bob";
secondName = "New";


/*
* Character escape sequences
*/

// new line
Console.WriteLine("Hello\nWorld!");
// tab
Console.WriteLine("Hello\tWorld!");

// escape chars
Console.WriteLine("Hello \"World\"");
Console.WriteLine("c:\\projects\\c#");


// Verbatim string literal SAME AS `` in JS
Console.WriteLine(@"    c:\projects\c#
				(on the next line)");


/*
* String interpolation
*/
// Kind of like JS but no need for multiple ${}, only one in the beggining 
var myName = "Dragos";
Console.WriteLine($"Hello {myName}");

string car = "Honda";
int year = 2020;
string aboutCar = $"The car we are selling is: {car} from {year}";
Console.WriteLine(aboutCar);


// We can use both Verbatim string literal and String interpolation in the same time
Console.WriteLine($@"go to: c:\cars\{car} to see a cool car");


string x = "directory" + @"\";


/*
* Basic operations
*/
int sum = 8 + 4;
int dif = 8 - 4;
int prodcut = 8 * 4;
int quotient = 7 / 5; // => Will be 1, since the type is int

decimal quotientDec = 7.0m / 5; // => Will be 1.4, since the type is decimal, also at least one of the numbers must be decimal type

// Cast type
int first = 7;
int second = 5;
decimal quotient2 = (decimal)first / (decimal)second;


// Increse and decrease value, same as JS!!
int myInt = 0;
myInt += 5; // 5
myInt++; // 6
myInt--; // 5


// increment operator before and after the value
int value = 1;
value++;
Console.WriteLine("First: " + value);
Console.WriteLine($"Second: {value++}"); // if the ++ is after the value, the value will still have the old value for this log
Console.WriteLine("Third: " + value);
Console.WriteLine("Fourth: " + (++value)); // while if the ++ is before the value, the log will have the +1 value printed.