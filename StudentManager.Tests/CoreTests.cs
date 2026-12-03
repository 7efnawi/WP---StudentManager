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

    [TestMethod]
    public void StudentAnalytics_ComputesHighestAverageAndPassedCount()
    {
        Student[] students =
        [
            new Student("Ali Hassan", 20, "CS", 88.5),
            new Student("Lina Samir", 21, "IT", 92.0),
            new Student("Omar Khaled", 19, "Business", 58.0)
        ];

        Student? highest = StudentAnalytics.Highest(students);
        double average = StudentAnalytics.Average(students);
        int passed = StudentAnalytics.CountPassed(students);

        Assert.IsNotNull(highest);
        Assert.AreEqual("Lina Samir", highest.Name);
        Assert.AreEqual(92.0, highest.Grade, 0.001);
        Assert.AreEqual(79.5, average, 0.001);
        Assert.AreEqual(2, passed);
    }

    [TestMethod]
    public void StudentAnalytics_BoundaryGrade60CountsAsPassed_AndEmptyReturnsDefaults()
    {
        Student[] boundary = [new Student("Exact Pass", 20, "CS", 60.0)];
        Assert.AreEqual(1, StudentAnalytics.CountPassed(boundary));

        Student[] empty = [];
        Assert.IsNull(StudentAnalytics.Highest(empty));
        Assert.AreEqual(0.0, StudentAnalytics.Average(empty), 0.001);
        Assert.AreEqual(0, StudentAnalytics.CountPassed(empty));
    }
}
