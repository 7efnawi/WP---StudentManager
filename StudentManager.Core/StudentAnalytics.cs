using System;

namespace StudentManager.Core;

/// <summary>
/// Pure static analytics methods operating on arrays of <see cref="Student"/>.
/// </summary>
public static class StudentAnalytics
{
    public const double PassingGrade = 60.0;

    public static Student? Highest(Student[] students)
    {
        if (students is null || students.Length == 0)
        {
            return null;
        }

        Student? best = null;
        foreach (Student student in students)
        {
            if (student is null) continue;
            if (best is null || student.Grade > best.Grade)
            {
                best = student;
            }
        }

        return best;
    }

    public static double Average(Student[] students)
    {
        if (students is null || students.Length == 0)
        {
            return 0.0;
        }

        double sum = 0.0;
        int validCount = 0;

        foreach (Student student in students)
        {
            if (student is null) continue;
            sum += student.Grade;
            validCount++;
        }

        return validCount == 0 ? 0.0 : sum / validCount;
    }

    public static int CountPassed(Student[] students)
    {
        if (students is null || students.Length == 0)
        {
            return 0;
        }

        int passed = 0;
        foreach (Student student in students)
        {
            if (student is not null && student.Grade >= PassingGrade)
            {
                passed++;
            }
        }

        return passed;
    }
}
