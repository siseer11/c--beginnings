string permission = "Bot";
int level = 10;

string message = "You do not have sufficient privileges.";


if(permission.Contains("Admin"))
{
	message = level > 55 ? "Welcome, Super Admin user." : "Welcome, Admin user.";
}
else if (permission.Contains("Manager"))
{
	message = level > 22 ? "Contact an Admin for access." : "You do not have sufficient privileges.";
}


Console.WriteLine(message);