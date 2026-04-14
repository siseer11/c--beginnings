/*
* Code project 1 - write code that validates integer input
* type a number between 5 - 10;
*/
/*
int numericValue = 0;

Console.WriteLine("Enter a number between 5 and 10.");
do
{
	bool validNumber = false;
	string? userInputValue = Console.ReadLine();

	if(userInputValue != null)
	{
		validNumber = int.TryParse(userInputValue, out numericValue);
	}

	if(validNumber)
	{
		if(numericValue < 5 || numericValue > 10)
		{
			Console.WriteLine("Try again, please write a value between 5 and 10!");
		}
	} else
	{
		Console.WriteLine("Sorry, you entered an invalid number, please try again");
	}

} while(numericValue < 5 || numericValue > 10);

Console.WriteLine($"Your input value ({numericValue}) has been accepted.");
*/



/*
* Code project 2 - write code that validates string input
* type the user role, accepted: Administrator, Manager, or User
*/
/*
string[] validRoles = ["administrator", "manager", "user"];
string role = "";
bool validRoleEntered = false;

Console.WriteLine("Enter your role name (Administrator, Manager, or User)");

do
{
	string? valueTyped = Console.ReadLine();

	if(valueTyped != null)
	{
		role = valueTyped.Trim().ToLower();
		validRoleEntered = validRoles.Contains(role);

		if(!validRoleEntered) Console.WriteLine($"The role name that you entered, \"{role}\" is not valid. Enter your role name (Administrator, Manager, or User)");
	} else
	{
		Console.WriteLine("Please enter a text!");
	}

} while(!validRoleEntered);


Console.WriteLine($"Your input value ({role}) has been accepted.");
*/









/* 
* Code project 3 - Write code that processes the contents of a string array
*/
string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };

for(int i = 0; i < myStrings.Length; i++)
{
	string myString = myStrings[i];

	while(myString.Contains('.'))
	{
		int indexOfFirstDot = myString.IndexOf('.');
		Console.WriteLine(myString.Remove(indexOfFirstDot));

		myString = myString.Substring(indexOfFirstDot + 1).TrimStart();
	}

	Console.WriteLine(myString);
}

// string name = "Dragos";
// Console.WriteLine(name);

// name = name.Substring(name.IndexOf('r') + 1);
// Console.WriteLine(name);