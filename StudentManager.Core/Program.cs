using System;
using System.Globalization;

namespace StudentManager.Core;

internal static class Program
{
    private const int MaxStudents = 20;

    private static void Main()
    {
        var students = new Student[MaxStudents];
        int studentCount = 0;

        // Pre-populate sample records matching the assignment example output
        students[studentCount++] = new Student("Ali Hassan", 20, "CS", 88.5);
        students[studentCount++] = new Student("Lina Samir", 21, "IT", 92.0);
        students[studentCount++] = new Student("Omar Khaled", 19, "Business", 58.0);

        var teacher = new Teacher("Dr. Mona Adel", 45, "C#");

        int choice;
        do
        {
            Console.WriteLine("=== Student Manager ===");
            Console.WriteLine("1. Show everyone");
            Console.WriteLine("2. Statistics");
            Console.WriteLine("3. Add student");
            Console.WriteLine("0. Exit");
            choice = ReadInt("Choose: ");

            switch (choice)
            {
                case 1:
                    ShowEveryone(students, studentCount, teacher);
                    break;
                case 2:
                    ShowStatistics(students, studentCount);
                    break;
                case 3:
                    AddStudent(students, ref studentCount);
                    break;
                case 0:
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please enter 0, 1, 2, or 3.");
                    break;
            }

            Console.WriteLine();
        } while (choice != 0);
    }

    private static void ShowEveryone(Student[] students, int studentCount, Teacher teacher)
    {
        var people = new Person[studentCount + 1];
        for (int i = 0; i < studentCount; i++)
        {
            people[i] = students[i];
        }
        people[studentCount] = teacher;

        foreach (Person person in people)
        {
            Console.WriteLine(person.Describe());
        }
    }

    private static void ShowStatistics(Student[] students, int studentCount)
    {
        if (studentCount == 0)
        {
            Console.WriteLine("No students registered yet.");
            return;
        }

        Student[] active = new Student[studentCount];
        Array.Copy(students, active, studentCount);

        Student? highest = StudentAnalytics.Highest(active);
        double average = StudentAnalytics.Average(active);
        int passed = StudentAnalytics.CountPassed(active);

        if (highest is not null)
        {
            Console.WriteLine($"Highest: {highest.Name} ({highest.Grade.ToString("F1", CultureInfo.InvariantCulture)})");
        }
        Console.WriteLine($"Average: {average.ToString("F1", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Passed: {passed} of {studentCount}");
    }

    private static void AddStudent(Student[] students, ref int studentCount)
    {
        if (studentCount >= MaxStudents)
        {
            Console.WriteLine($"Student list is full (max {MaxStudents}).");
            return;
        }

        string name = ReadNonEmptyString("Name: ");
        int age = ReadAge("Age (whole number > 0): ");
        string major = ReadNonEmptyString("Major: ");
        double grade = ReadGrade("Grade (0 to 100): ");

        var student = new Student(name, age, major, grade);
        students[studentCount++] = student;

        Console.WriteLine($"Added: {student.Name}, age {student.Age}, grade {student.Grade.ToString("F1", CultureInfo.InvariantCulture)} ({student.GetLetter()})");
    }

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }
            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    private static int ReadAge(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int age) && age > 0)
            {
                return age;
            }
            Console.WriteLine("Please enter a valid positive whole number for age.");
        }
    }

    private static double ReadGrade(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double grade)
                && grade >= 0 && grade <= 100)
            {
                return grade;
            }
            Console.WriteLine("Please enter a valid number between 0 and 100.");
        }
    }
}
