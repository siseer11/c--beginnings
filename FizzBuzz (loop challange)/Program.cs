/*
* for loop exaclty lik in JS
* even the break to exit it, it's used the same way.
*/

for(int i = 1; i <= 100; i++)
{
	string msg = i.ToString();

	if(i%3 == 0 && i%5 == 0)
	{
		msg = "FizzBuzz";
	} else if (i%5 == 0)
	{
		msg = "Buzz";
	} else if (i%3 == 0)
	{
		msg = "Fizz";
	}

	Console.WriteLine(msg);
}