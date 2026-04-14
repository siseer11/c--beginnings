/*
* The use of conditial operator is the same as in JS
*
* ex: bool hasJob = false; 
*    	int salary = hasJob ? 10000 : 0;
*/

Random random = new();
string coinTossResult = random.Next(0,2) == 0 ? "Head" : "Tail";

Console.WriteLine($"The result of the toss is: {coinTossResult}");