using System;
using System.Globalization;

namespace StudentManager.App.Models;

/// <summary>
/// Student model copied from Part 1 to compute letter grades via <see cref="GetLetter"/>.
/// </summary>
public class Student : Person, IGradable
{
    private double _grade;

    public string Major { get; set; }

    public double Grade
    {
        get => _grade;
        set
        {
            if (value < 0 || value > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Grade must be between 0 and 100.");
            }
            _grade = value;
        }
    }

    public Student(string name, int age, string major, double grade)
        : base(name, age)
    {
        if (string.IsNullOrWhiteSpace(major))
        {
            throw new ArgumentException("Major cannot be empty.", nameof(major));
        }

        Major = major.Trim();
        Grade = grade;
    }

    public string GetLetter()
    {
        return Grade switch
        {
            >= 90.0 => "A",
            >= 80.0 => "B",
            >= 70.0 => "C",
            >= 60.0 => "D",
            _ => "F"
        };
    }

    public override string Describe()
    {
        string formattedGrade = Grade.ToString("F1", CultureInfo.InvariantCulture);
        return $"Student: {Name}, {Age}, {Major}, grade {formattedGrade} ({GetLetter()})";
    }
}
