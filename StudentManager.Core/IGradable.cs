namespace StudentManager.Core;

/// <summary>
/// Represents an entity that can produce a letter grade representation.
/// </summary>
public interface IGradable
{
    string GetLetter();
}
