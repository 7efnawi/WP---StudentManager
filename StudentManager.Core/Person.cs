using System;

namespace StudentManager.Core;

/// <summary>
/// Base abstraction for people managed by the Student Manager system.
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
