using System;
using StudentManager.Core;

namespace StudentManager.Tests;

[TestClass]
public class CoreTests
{
    [TestMethod]
    [DataRow(100.0, "A")]
    [DataRow(90.0, "A")]
    [DataRow(89.9, "B")]
    [DataRow(80.0, "B")]
    [DataRow(79.5, "C")]
    [DataRow(70.0, "C")]
    [DataRow(69.9, "D")]
    [DataRow(60.0, "D")]
    [DataRow(59.9, "F")]
    [DataRow(0.0, "F")]
    public void Student_GetLetter_ReturnsExpectedGradeLetter(double grade, string expected)
    {
        var student = new Student("Ali Hassan", 20, "CS", grade);
        Assert.AreEqual(expected, student.GetLetter());
    }

    [TestMethod]
    [DataRow(-0.1)]
    [DataRow(100.1)]
    public void Student_GradeOutOfRange_ThrowsArgumentOutOfRangeException(double invalidGrade)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            new Student("Test", 20, "CS", invalidGrade));
    }

    [TestMethod]
    public void Student_Describe_And_ToString_MatchExpectedFormat()
    {
        Person person = new Student("Ali Hassan", 20, "CS", 88.5);
        Assert.AreEqual("Student: Ali Hassan, 20, CS, grade 88.5 (B)", person.Describe());
        Assert.AreEqual("Student: Ali Hassan, 20, CS, grade 88.5 (B)", person.ToString());
    }

    [TestMethod]
    public void Teacher_Describe_MatchesExpectedFormat()
    {
        Person teacher = new Teacher("Dr. Mona Adel", 45, "C#");
        Assert.AreEqual("Teacher: Dr. Mona Adel, 45, teaches C#", teacher.Describe());
    }
}
