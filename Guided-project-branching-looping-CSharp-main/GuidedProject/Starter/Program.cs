// the ourAnimals array will store the following: 
string animalSpecies = "";
string animalID = "";
string animalAge = "";
string animalPhysicalDescription = "";
string animalPersonalityDescription = "";
string animalNickname = "";

// variables that support data entry
int maxPets = 8;
string? readResult;
string menuSelection = "";
int numberOfPropertiesPerPet = 6;

// array used to store runtime data, there is no persisted data
string[,] ourAnimals = new string[maxPets, numberOfPropertiesPerPet];

// TODO: Convert the if-elseif-else construct to a switch statement

// create some initial ourAnimals array entries
for (int i = 0; i < maxPets; i++)
{

	switch (i)
	{
		case 0:
			animalSpecies = "dog";
			animalID = "d1";
			animalAge = "2";
			animalPhysicalDescription = "medium sized cream colored female golden retriever weighing about 65 pounds. housebroken.";
			animalPersonalityDescription = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
			animalNickname = "lola";
			break;
		case 1:
			animalSpecies = "dog";
			animalID = "d2";
			animalAge = "9";
			animalPhysicalDescription = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
			animalPersonalityDescription = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
			animalNickname = "loki";
			break;
		case 2:
			animalSpecies = "cat";
			animalID = "c3";
			animalAge = "1";
			animalPhysicalDescription = "small white female weighing about 8 pounds. litter box trained.";
			animalPersonalityDescription = "friendly";
			animalNickname = "Puss";
			break;
		case 3:
			animalSpecies = "cat";
			animalID = "c4";
			animalAge = "?";
			animalPhysicalDescription = "";
			animalPersonalityDescription = "";
			animalNickname = "";
			break;
		default:
			animalSpecies = "";
			animalID = "";
			animalAge = "";
			animalPhysicalDescription = "";
			animalPersonalityDescription = "";
			animalNickname = "";
			break;
	}

	ourAnimals[i, 0] = "ID #: " + animalID;
	ourAnimals[i, 1] = "Species: " + animalSpecies;
	ourAnimals[i, 2] = "Age: " + animalAge;
	ourAnimals[i, 3] = "Nickname: " + animalNickname;
	ourAnimals[i, 4] = "Physical description: " + animalPhysicalDescription;
	ourAnimals[i, 5] = "Personality: " + animalPersonalityDescription;
}

// display the top-level menu options
do
{
	Console.Clear();

	Console.WriteLine("Welcome to the Contoso PetFriends app. Your main menu options are:");
	Console.WriteLine(" 1. List all of our current pet information");
	Console.WriteLine(" 2. Add a new animal friend to the ourAnimals array");
	Console.WriteLine(" 3. Ensure animal ages and physical descriptions are complete");
	Console.WriteLine(" 4. Ensure animal nicknames and personality descriptions are complete");
	Console.WriteLine(" 5. Edit an animal’s age");
	Console.WriteLine(" 6. Edit an animal’s personality description");
	Console.WriteLine(" 7. Display all cats with a specified characteristic");
	Console.WriteLine(" 8. Display all dogs with a specified characteristic");
	Console.WriteLine();
	Console.WriteLine("Enter your selection number (or type Exit to exit the program)");

	readResult = Console.ReadLine();
	if (readResult != null)
	{
		menuSelection = readResult.ToLower();
	}

	// Console.WriteLine("WTF 3");
	// Console.WriteLine($"You selected menu option {menuSelection}.");
	// Console.WriteLine("Press the Enter key to continue");

	// pause code execution
	// readResult = Console.ReadLine();
	switch (menuSelection)
	{
		case "1":
			for (int i = 0; i < maxPets; i++)
			{
				if (ourAnimals[i, 0] != "ID #: ")
				{
					Console.WriteLine();

					for (int j = 0; j < numberOfPropertiesPerPet; j++)
					{
						Console.WriteLine(ourAnimals[i, j]);
					}
				}

			}
			Console.WriteLine("\n\rPress the Enter key to continue");
			readResult = Console.ReadLine();
			break;
		case "2":
			string addAnotherPet = "y";
			int petCount = 0;

			for (int i = 0; i < maxPets; i++)
			{
				if (ourAnimals[i, 0] != "ID #: ") petCount++;
			}

			if (petCount < maxPets)
			{
				Console.WriteLine($"We have {petCount} pets. We can take {maxPets - petCount} more pets.");
			}

			// ask user if they want to add a new pet
			while (addAnotherPet == "y" && petCount < maxPets)
			{
				bool validEntry = false;
				// get species (cat or dog) - string animalSpecies is a required field 
				do
				{
					Console.WriteLine("\n\rEnter 'dog' or 'cat' to begin a new entry");
					readResult = Console.ReadLine();

					if (readResult != null)
					{
						animalSpecies = readResult.ToLower();

						if (animalSpecies == "dog" || animalSpecies == "cat")
						{
							validEntry = true;
						}
						else
						{
							validEntry = false;
						}
					}

				} while (validEntry == false);

				// generate Id, species specific
				animalID = animalSpecies.Substring(0, 1) + (petCount + 1).ToString();

				// get age
				do
				{
					int petAge;
					Console.WriteLine("Enter the pet's age or enter ? if unknown");
					readResult = Console.ReadLine();

					if (readResult != null)
					{
						animalAge = readResult;
						if (animalAge == "?")
						{
							validEntry = true;
						}
						else
						{
							validEntry = int.TryParse(animalAge, out petAge);
						}
					}
				} while (validEntry == false);

				// get physical description
				do
				{
					Console.WriteLine("Enter a physical description of the pet (size, color, gender, weight, housebroken)");
					readResult = Console.ReadLine();

					if (readResult != null)
					{
						animalPhysicalDescription = readResult;
					}
				} while (animalPhysicalDescription == "");

				// get a description of the pet's personality
				do
				{
					Console.WriteLine("Enter a description of the pet's personality (likes or dislikes, tricks, energy level)");
					readResult = Console.ReadLine();
					if (readResult != null)
					{
						animalPersonalityDescription = readResult.ToLower();
						if (animalPersonalityDescription == "")
						{
							animalPersonalityDescription = "tbd";
						}
					}
				} while (animalPersonalityDescription == "");

				// get the nickname
				do
				{
					Console.WriteLine("Enter the pet nickname");
					readResult = Console.ReadLine();

					if (readResult != null)
					{
						animalNickname = readResult.ToLower();

						if (animalNickname == "")
						{
							animalNickname = "tbd";
						}
					}
				} while (animalNickname == "");

				// store the new pet.
				ourAnimals[petCount, 0] = "ID #: " + animalID;
				ourAnimals[petCount, 1] = "Species: " + animalSpecies;
				ourAnimals[petCount, 2] = "Age: " + animalAge;
				ourAnimals[petCount, 3] = "Nickname: " + animalNickname;
				ourAnimals[petCount, 4] = "Physical description: " + animalPhysicalDescription;
				ourAnimals[petCount, 5] = "Personality: " + animalPersonalityDescription;

				petCount++;
				if (petCount < maxPets)
				{
					Console.WriteLine("Do you want to enter info for another pet (y/n)");
				}

				do
				{
					readResult = Console.ReadLine();
					if (readResult != null)
					{
						addAnotherPet = readResult.ToLower();
					}

				} while (addAnotherPet != "y" && addAnotherPet != "n");
			}

			if (petCount >= maxPets)
			{
				Console.WriteLine("We have reached our limit on the number of pets that we can manage.");
				Console.WriteLine("Press the Enter key to continue.");
				readResult = Console.ReadLine();
			}

			break;
		case "3":
			for (int i = 0; i < maxPets; i++)
			{
				int petAge;
				// check if valid pet
				if (ourAnimals[i, 0] != "ID #: ")
				{
					// check if has valid age field
					animalAge = ourAnimals[i, 2].Substring("Age: ".Length);
					bool validPetAge = int.TryParse(animalAge, out petAge);

					while (!validPetAge)
					{
						Console.WriteLine($"Enter a valid age (number) for our boy {ourAnimals[i, 0]}");
						readResult = Console.ReadLine();

						if (readResult != null)
						{
							animalAge = readResult;
							validPetAge = int.TryParse(animalAge, out petAge);
						}
					}

					ourAnimals[i, 2] = "Age: " + animalAge;

					// check if it has valid description field
					animalPhysicalDescription = ourAnimals[i, 4].Substring("Physical description: ".Length);
					while (animalPhysicalDescription == null || animalPhysicalDescription.Length == 0)
					{
						Console.WriteLine($"Enter a real physical description for our boy {ourAnimals[i, 0]}");
						readResult = Console.ReadLine();
						if (readResult != null)
						{
							animalPhysicalDescription = readResult;
						}
					}
					ourAnimals[i, 4] = "Physical description: " + animalPhysicalDescription;
				}
			}

			Console.WriteLine("Age and physical description fields are complete for all of our friends. ");
			Console.WriteLine("Press the Enter key to continue");
			readResult = Console.ReadLine();

			break;
		case "4":
			for (int i = 0; i < maxPets; i++)
			{
				// check if valid pet
				if (ourAnimals[i, 0] != "ID #: ")
				{
					// check if has valid nickname field
					animalNickname = ourAnimals[i, 3].Substring("Nickname: ".Length);

					while (animalNickname == null || animalNickname.Length == 0)
					{
						Console.WriteLine($"Enter a valid nickname for our boy {ourAnimals[i, 0]}");
						readResult = Console.ReadLine();

						if (readResult != null)
						{
							animalNickname = readResult;
						}
					}

					ourAnimals[i, 3] = "Nickname: " + animalNickname;

					// check if it has valid Personality field
					animalPersonalityDescription = ourAnimals[i, 5].Substring("Personality: ".Length);
					while (animalPersonalityDescription == null || animalPersonalityDescription.Length == 0)
					{
						Console.WriteLine($"Enter a real Personality description for our boy {ourAnimals[i, 0]}");
						readResult = Console.ReadLine();
						if (readResult != null)
						{
							animalPersonalityDescription = readResult;
						}
					}
					ourAnimals[i, 5] = "Personality: " + animalPersonalityDescription;
				}
			}

			Console.WriteLine("Nickname and personality description fields are complete for all of our friends.");
			Console.WriteLine("Press the Enter key to continue");
			readResult = Console.ReadLine();

			break;
		default:
			Console.WriteLine("DEFAULT CASE!");
			break;
	}

} while (menuSelection != "exit");
