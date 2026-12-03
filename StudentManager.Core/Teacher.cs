using System;

namespace StudentManager.Core;

/// <summary>
/// Represents a teacher and the subject they instruct.
/// </summary>
public class Teacher : Person
{
    public string Subject { get; set; }

    public Teacher(string name, int age, string subject)
        : base(name, age)
    {
        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new ArgumentException("Subject cannot be empty.", nameof(subject));
        }

        Subject = subject.Trim();
    }

    public override string Describe() => $"Teacher: {Name}, {Age}, teaches {Subject}";
}
