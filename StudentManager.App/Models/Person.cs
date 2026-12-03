using System;

namespace StudentManager.App.Models;

/// <summary>
/// Base person model copied from Part 1 for domain consistency in the WinForms app.
/// </summary>
public abstract class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    protected Person(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        }

        if (age <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Age must be positive.");
        }

        Name = name.Trim();
        Age = age;
    }

    public abstract string Describe();

    public override string ToString() => Describe();
}
