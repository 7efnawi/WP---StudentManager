using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentManager.App.Data;

/// <summary>
/// Encapsulates all parameterized ADO.NET operations against dbo.Students.
/// </summary>
public class StudentRepository
{
    private readonly string? _connectionString;

    public StudentRepository(string? connectionString = null)
    {
        _connectionString = connectionString;
    }

    public DataTable GetAll()
    {
        const string sql = "SELECT Id, Name, Age, Major, Grade FROM dbo.Students ORDER BY Id;";
        return FillDataTable(sql);
    }

    public DataTable Search(string query)
    {
        const string sql = @"
            SELECT Id, Name, Age, Major, Grade
            FROM dbo.Students
            WHERE Name LIKE @q OR Major LIKE @q
            ORDER BY Id;";

        return FillDataTable(sql, cmd =>
            cmd.Parameters.Add("@q", SqlDbType.NVarChar, 100).Value = $"%{(query ?? string.Empty).Trim()}%");
    }

    public int Insert(string name, int age, string major, decimal grade)
    {
        const string sql = @"
            INSERT INTO dbo.Students (Name, Age, Major, Grade)
            VALUES (@name, @age, @major, @grade);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using SqlConnection conn = Db.CreateConnection(_connectionString);
        using SqlCommand cmd = new(sql, conn);
        AddStudentParameters(cmd, name, age, major, grade);

        conn.Open();
        object? result = cmd.ExecuteScalar();
        return result is null or DBNull ? 0 : Convert.ToInt32(result);
    }

    public bool Update(int id, string name, int age, string major, decimal grade)
    {
        const string sql = @"
            UPDATE dbo.Students
            SET Name  = @name,
                Age   = @age,
                Major = @major,
                Grade = @grade
            WHERE Id = @id;";

        using SqlConnection conn = Db.CreateConnection(_connectionString);
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        AddStudentParameters(cmd, name, age, major, grade);

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        const string sql = "DELETE FROM dbo.Students WHERE Id = @id;";

        using SqlConnection conn = Db.CreateConnection(_connectionString);
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public int GetCount()
    {
        const string sql = "SELECT COUNT(*) FROM dbo.Students;";

        using SqlConnection conn = Db.CreateConnection(_connectionString);
        using SqlCommand cmd = new(sql, conn);

        conn.Open();
        object? result = cmd.ExecuteScalar();
        return result is null or DBNull ? 0 : Convert.ToInt32(result);
    }

    public double GetAverageGrade()
    {
        const string sql = "SELECT AVG(CAST(Grade AS FLOAT)) FROM dbo.Students;";

        using SqlConnection conn = Db.CreateConnection(_connectionString);
        using SqlCommand cmd = new(sql, conn);

        conn.Open();
        object? result = cmd.ExecuteScalar();
        return result is null or DBNull ? 0.0 : Convert.ToDouble(result);
    }

    private DataTable FillDataTable(string sql, Action<SqlCommand>? configureParameters = null)
    {
        using SqlConnection conn = Db.CreateConnection(_connectionString);
        using SqlCommand cmd = new(sql, conn);
        configureParameters?.Invoke(cmd);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    private static void AddStudentParameters(SqlCommand cmd, string name, int age, string major, decimal grade)
    {
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = name.Trim();
        cmd.Parameters.Add("@age", SqlDbType.Int).Value = age;
        cmd.Parameters.Add("@major", SqlDbType.NVarChar, 30).Value = major.Trim();
        SqlParameter gradeParam = cmd.Parameters.Add("@grade", SqlDbType.Decimal);
        gradeParam.Precision = 5;
        gradeParam.Scale = 2;
        gradeParam.Value = grade;
    }
}
