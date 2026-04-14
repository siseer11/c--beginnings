using System;

// initialize variables - graded assignments 
int currentAssignments = 5;

string[] students = ["Sophia", "Andrew", "Emma", "Logan"];

int[] sophiaScores = [90, 86, 87, 98, 100];
int[] andrewScores = [92, 89, 81, 96, 90];
int[] emmaScores = [90,85,87,98,68];
int[] loganScores = [90, 95, 87, 88, 96];


Console.WriteLine("Student\t\tGrade\n");

foreach(string student in students)
{
	int[] studentScores;

	if(student == "Sophia")
	{
		studentScores = sophiaScores;
	} else if (student == "Andrew")
	{
		studentScores = andrewScores;
	} else if (student == "Emma")
	{
		studentScores = emmaScores;
	} else
	{
		studentScores = loganScores;
	}

	int localStudentSum = 0;

	foreach(int score in studentScores)
	{
		localStudentSum += score;
	}

	decimal studentScore = (decimal)localStudentSum / currentAssignments;


	string studentGrade;
	if(studentScore >= 97)
		studentGrade = "A+";
	else if(studentScore >= 93)
		studentGrade = "A";
	else if(studentScore >= 90)
		studentGrade = "A-";
	else if(studentScore >= 87)
		studentGrade = "B+";
	else if(studentScore >= 83)
		studentGrade = "B";
	else if(studentScore >= 80)
		studentGrade = "B-";
	else if(studentScore >= 77)
		studentGrade = "C+";
	else if(studentScore >= 73)
		studentGrade = "C";
	else if(studentScore >= 70)
		studentGrade = "C-";
	else if(studentScore >= 67)
		studentGrade = "D+";
	else if(studentScore >= 63)
		studentGrade = "D";
	else if(studentScore >= 60)
		studentGrade = "D-";
	else
		studentGrade = "F";

	Console.WriteLine($"{student}:\t\t{studentScore}\t{studentGrade}");
}
