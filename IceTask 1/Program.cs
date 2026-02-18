using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceTask_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask for student's full name
            Console.Write("Enter the student's full name: ");
            var fullName = Console.ReadLine();

            // Split name into parts
            var nameParts = fullName.Split(' ');

            // Capitalise first letter of first name and surname
            var firstName = char.ToUpper(nameParts[0][0]) + nameParts[0].Substring(1).ToLower();
            var surname = char.ToUpper(nameParts[nameParts.Length - 1][0]) +
                          nameParts[nameParts.Length - 1].Substring(1).ToLower();

            var formattedName = firstName + " " + surname;

            // Ask for three test scores
            Console.Write("Enter first test score (out of 100): ");
            var score1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second test score (out of 100): ");
            var score2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter third test score (out of 100): ");
            var score3 = Convert.ToDouble(Console.ReadLine());

            // Calculate average
            var average = (score1 + score2 + score3) / 3;

            // Determine grade
            var grade = "";

            if (average >= 90)
                grade = "A";
            else if (average >= 80)
                grade = "B";
            else if (average >= 70)
                grade = "C";
            else if (average >= 60)
                grade = "D";
            else
                grade = "F";

            // Display results
            Console.WriteLine("\n--- Student Results ---");
            Console.WriteLine("Student Name: " + formattedName);
            Console.WriteLine("Test 1: " + score1 + "%");
            Console.WriteLine("Test 2: " + score2 + "%");
            Console.WriteLine("Test 3: " + score3 + "%");
            Console.WriteLine("Average: " + average.ToString("F2") + "%");
            Console.WriteLine("Grade: " + grade);

            Console.ReadLine();
        }
    }
}
