using System;
using System.Threading.Tasks.Dataflow;

class Program
{
    static void Main()
    {
        Console.WriteLine("=====student grade calculator====");
        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();
        Console.WriteLine("How many subjects do you take?");
        int subjectCount = Convert.ToInt32(Console.ReadLine());

        int i = 1;
        int total = 0;
        while (i <= subjectCount)
        {
            Console.WriteLine($"Enter the marks for subject {i}: ");
            int marks = Convert.ToInt32(Console.ReadLine());

            total += marks;
            i++;
        }
        Console.WriteLine($"Total marks: {total}");

        int avgMarks = total / subjectCount;
        Console.WriteLine($"The average marks is: {avgMarks}");


        string grade;
        
        if (avgMarks >= 80)
            grade = "A";
        else if (avgMarks >= 70)
            grade = "B";
        else if (avgMarks >= 60)
            grade = "C";
        else if (avgMarks >= 50)
            grade = "D";
        else
            grade = "E";


        Console.WriteLine($"{name}, you got grade {grade}");

        switch (grade)
        {
            case "A":
                Console.WriteLine("Excellent Work! Keep it up");
                break;
            case "B":
                Console.WriteLine("Great job! You're doing well.");
                break;
            case "C":
                Console.WriteLine("Good effort! But you can do better.");
                break;
            case "D":
                Console.WriteLine("You passed, but try to improve");
                break;
            case "E":
                Console.WriteLine("Sorry, you failed. Study harder bext time");
                break;
            default:
                Console.WriteLine("Invalid grade!!");
                break;
        }
 
    }
}