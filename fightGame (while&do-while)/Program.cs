/*
* while and do while are same as JS
*/
Random atack = new();

int heroHealth = 10;
int monsterHealth = 10;

while (heroHealth > 0 && monsterHealth > 0)
{
	int heroAtack = atack.Next(1,11);
	monsterHealth -= heroAtack;

	Console.WriteLine($"Monster was damaged and lost {heroAtack} health and now has {monsterHealth} health.");

	if(monsterHealth <= 0) continue;

	int monsterAtack = atack.Next(1,11);
	heroHealth -= monsterAtack;

	Console.WriteLine($"Hero was damaged and lost {monsterAtack} health and now has {heroHealth} health.");
}

Console.WriteLine(monsterHealth <= 0 ? "Hero wins!" : "Monster Wins :(!");