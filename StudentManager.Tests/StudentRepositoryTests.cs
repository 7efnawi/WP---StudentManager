using System.Collections.Generic;
using System.Data;
using StudentManager.App.Data;

namespace StudentManager.Tests;

[TestClass]
public class StudentRepositoryTests
{
    private readonly StudentRepository _repo = new();
    private readonly List<int> _createdIds = [];

    [TestCleanup]
    public void Cleanup()
    {
        foreach (int id in _createdIds)
        {
            _repo.Delete(id);
        }
        _createdIds.Clear();
    }

    [TestMethod]
    [TestCategory("Database")]
    public void GetAll_ReturnsDataTableWithSeededColumnsAndRows()
    {
        DataTable table = _repo.GetAll();

        Assert.IsNotNull(table.Columns["Id"]);
        Assert.IsNotNull(table.Columns["Name"]);
        Assert.IsNotNull(table.Columns["Age"]);
        Assert.IsNotNull(table.Columns["Major"]);
        Assert.IsNotNull(table.Columns["Grade"]);
        Assert.IsGreaterThanOrEqualTo(3, table.Rows.Count);
    }

    [TestMethod]
    [TestCategory("Database")]
    public void Insert_Search_Update_Delete_AndStats_WorkEndToEnd()
    {
        int baselineCount = _repo.GetCount();

        int newId = _repo.Insert("__Test_Student__", 24, "CS", 95.5m);
        Assert.IsGreaterThan(0, newId);
        _createdIds.Add(newId);

        Assert.AreEqual(baselineCount + 1, _repo.GetCount());
        Assert.IsGreaterThan(0.0, _repo.GetAverageGrade());

        DataTable searched = _repo.Search("__Test_Student__");
        Assert.HasCount(1, searched.Rows);
        Assert.AreEqual("CS", searched.Rows[0]["Major"].ToString());

        bool updated = _repo.Update(newId, "__Test_Updated__", 25, "IT", 99.0m);
        Assert.IsTrue(updated);

        DataTable afterUpdate = _repo.Search("__Test_Updated__");
        Assert.HasCount(1, afterUpdate.Rows);
        Assert.AreEqual(25, (int)afterUpdate.Rows[0]["Age"]);

        bool deleted = _repo.Delete(newId);
        Assert.IsTrue(deleted);
        _createdIds.Remove(newId);

        Assert.AreEqual(baselineCount, _repo.GetCount());
    }
}
