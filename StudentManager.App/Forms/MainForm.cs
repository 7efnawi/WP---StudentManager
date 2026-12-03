using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using StudentManager.App.Data;
using StudentManager.App.Models;

namespace StudentManager.App.Forms;

public partial class MainForm : Form
{
    private readonly StudentRepository _repository = new();
    private readonly string _username;
    private int? _selectedStudentId;

    private readonly MenuStrip menuMain = new();
    private readonly StatusStrip statusMain = new();
    private readonly ToolStripStatusLabel lblWelcome = new();
    private readonly ToolStripStatusLabel lblClock = new();
    private readonly System.Windows.Forms.Timer tmrClock = new();

    private readonly GroupBox grpStudent = new();
    private readonly TextBox txtName = new();
    private readonly NumericUpDown nudAge = new();
    private readonly ComboBox cmbMajor = new();
    private readonly NumericUpDown nudGrade = new();
    private readonly Button btnAdd = new();
    private readonly Button btnUpdate = new();
    private readonly Button btnDelete = new();
    private readonly Button btnClear = new();

    private readonly TextBox txtSearch = new();
    private readonly DataGridView dgvStudents = new();
    private readonly Label lblCount = new();
    private readonly Label lblAverage = new();
    private readonly Label lblLetter = new();
    private readonly ErrorProvider errorProvider = new();

    public MainForm(string username)
    {
        _username = string.IsNullOrWhiteSpace(username) ? "admin" : username.Trim();
        InitializeComponent();
        BuildUI();
        this.Load += MainForm_Load;
    }

    private void BuildUI()
    {
        this.Text = "Student Manager";
        this.ClientSize = new Size(920, 640);
        this.MinimumSize = new Size(780, 540);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.WhiteSmoke;
        this.Font = new Font("Segoe UI", 10F);

        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

        BuildMenuStrip();
        BuildStatusStripAndTimer();
        BuildStudentGroupBox();
        BuildSearchStatsAndGrid();

        this.AcceptButton = btnAdd;
    }

    private void BuildMenuStrip()
    {
        var fileMenu = new ToolStripMenuItem("&File");
        var exitItem = new ToolStripMenuItem("E&xit", null, (s, e) => this.Close());
        fileMenu.DropDownItems.Add(exitItem);

        var optionsMenu = new ToolStripMenuItem("&Options");
        var changeColorItem = new ToolStripMenuItem("Change &Color", null, ChangeColorItem_Click);
        optionsMenu.DropDownItems.Add(changeColorItem);

        var helpMenu = new ToolStripMenuItem("&Help");
        var aboutItem = new ToolStripMenuItem("&About", null, AboutItem_Click);
        helpMenu.DropDownItems.Add(aboutItem);

        menuMain.Items.AddRange(new ToolStripItem[] { fileMenu, optionsMenu, helpMenu });
        menuMain.Dock = DockStyle.Top;
        this.MainMenuStrip = menuMain;
        this.Controls.Add(menuMain);
    }

    private void BuildStatusStripAndTimer()
    {
        lblWelcome.Text = $"Welcome, {_username}";
        lblWelcome.Spring = true;
        lblWelcome.TextAlign = ContentAlignment.MiddleLeft;

        lblClock.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  hh:mm:ss tt");
        lblClock.TextAlign = ContentAlignment.MiddleRight;

        statusMain.Items.AddRange(new ToolStripItem[] { lblWelcome, lblClock });
        statusMain.Dock = DockStyle.Bottom;
        this.Controls.Add(statusMain);

        tmrClock.Interval = 1000;
        tmrClock.Tick += (s, e) => lblClock.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  hh:mm:ss tt");
        tmrClock.Start();
    }

    private void BuildStudentGroupBox()
    {
        grpStudent.Text = "Student Details";
        grpStudent.Location = new Point(20, 38);
        grpStudent.Size = new Size(880, 145);
        grpStudent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        var regularFont = new Font("Segoe UI", 10F, FontStyle.Regular);

        // Name
        var lblName = new Label { Text = "Name:", Location = new Point(18, 34), AutoSize = true, Font = regularFont };
        txtName.Location = new Point(90, 30);
        txtName.Size = new Size(250, 27);
        txtName.Font = regularFont;
        txtName.TabIndex = 0;

        // Age (15..60)
        var lblAge = new Label { Text = "Age:", Location = new Point(370, 34), AutoSize = true, Font = regularFont };
        nudAge.Location = new Point(430, 30);
        nudAge.Size = new Size(90, 27);
        nudAge.Minimum = 15;
        nudAge.Maximum = 60;
        nudAge.Value = 20;
        nudAge.Font = regularFont;
        nudAge.TabIndex = 1;

        // Major (CS, IT, Business - DropDownList only)
        var lblMajor = new Label { Text = "Major:", Location = new Point(18, 82), AutoSize = true, Font = regularFont };
        cmbMajor.Location = new Point(90, 78);
        cmbMajor.Size = new Size(250, 27);
        cmbMajor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMajor.Items.AddRange(new object[] { "CS", "IT", "Business" });
        cmbMajor.SelectedIndex = -1;
        cmbMajor.Font = regularFont;
        cmbMajor.TabIndex = 2;

        // Grade (0..100, 1 decimal place)
        var lblGrade = new Label { Text = "Grade:", Location = new Point(370, 82), AutoSize = true, Font = regularFont };
        nudGrade.Location = new Point(430, 78);
        nudGrade.Size = new Size(90, 27);
        nudGrade.Minimum = 0;
        nudGrade.Maximum = 100;
        nudGrade.DecimalPlaces = 1;
        nudGrade.Increment = 0.5m;
        nudGrade.Value = 0;
        nudGrade.Font = regularFont;
        nudGrade.TabIndex = 3;

        // Buttons
        ConfigureActionButton(btnAdd, "Add", Color.DarkSlateBlue, new Point(560, 28), 4);
        ConfigureActionButton(btnUpdate, "Update", Color.SteelBlue, new Point(715, 28), 5);
        ConfigureActionButton(btnDelete, "Delete", Color.IndianRed, new Point(560, 78), 6);
        ConfigureActionButton(btnClear, "Clear", Color.DimGray, new Point(715, 78), 7);

        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;
        btnClear.Click += (s, e) => ClearInputs();

        grpStudent.Controls.AddRange(new Control[]
        {
            lblName, txtName, lblAge, nudAge, lblMajor, cmbMajor, lblGrade, nudGrade,
            btnAdd, btnUpdate, btnDelete, btnClear
        });

        this.Controls.Add(grpStudent);
    }

    private void BuildSearchStatsAndGrid()
    {
        var lblSearch = new Label
        {
            Text = "Search:",
            Location = new Point(20, 198),
            AutoSize = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };

        txtSearch.Location = new Point(90, 195);
        txtSearch.Size = new Size(810, 27);
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.PlaceholderText = "Filter by student name or major as you type...";
        txtSearch.TabIndex = 8;
        txtSearch.TextChanged += (s, e) => LoadGrid(txtSearch.Text);

        dgvStudents.Location = new Point(20, 234);
        dgvStudents.Size = new Size(880, 325);
        dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvStudents.ReadOnly = true;
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.MultiSelect = false;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.BackgroundColor = Color.White;
        dgvStudents.TabIndex = 9;
        dgvStudents.CellClick += DgvStudents_CellClick;

        lblCount.Text = "Students: 0";
        lblCount.Location = new Point(20, 572);
        lblCount.Size = new Size(220, 26);
        lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblCount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCount.ForeColor = Color.DarkSlateBlue;

        lblAverage.Text = "Average Grade: 0.0";
        lblAverage.Location = new Point(260, 572);
        lblAverage.Size = new Size(260, 26);
        lblAverage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblAverage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAverage.ForeColor = Color.Teal;

        lblLetter.Text = "Selected Letter: —";
        lblLetter.Location = new Point(540, 572);
        lblLetter.Size = new Size(260, 26);
        lblLetter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblLetter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblLetter.ForeColor = Color.DarkMagenta;

        this.Controls.AddRange(new Control[]
        {
            lblSearch, txtSearch, dgvStudents, lblCount, lblAverage, lblLetter
        });
    }

    private static void ConfigureActionButton(Button btn, string text, Color backColor, Point location, int tabIndex)
    {
        btn.Text = text;
        btn.Location = location;
        btn.Size = new Size(140, 40);
        btn.BackColor = backColor;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        btn.TabIndex = tabIndex;
        btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        RefreshAll();
    }

    private void RefreshAll()
    {
        LoadGrid(txtSearch.Text);
        RefreshStats();
    }

    private void LoadGrid(string search = "")
    {
        try
        {
            DataTable table = string.IsNullOrWhiteSpace(search)
                ? _repository.GetAll()
                : _repository.Search(search);

            dgvStudents.DataSource = table;

            if (dgvStudents.Columns["Id"] is DataGridViewColumn idCol)
            {
                idCol.Visible = false;
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show($"Database error loading students:\n{ex.Message}", "SQL Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshStats()
    {
        try
        {
            int count = _repository.GetCount();
            double average = _repository.GetAverageGrade();

            lblCount.Text = $"Students: {count}";
            lblAverage.Text = count == 0
                ? "Average Grade: N/A"
                : $"Average Grade: {average.ToString("F1", CultureInfo.InvariantCulture)}";
        }
        catch (SqlException ex)
        {
            MessageBox.Show($"Database error loading statistics:\n{ex.Message}", "SQL Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool ValidateInputs()
    {
        errorProvider.Clear();

        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            errorProvider.SetError(txtName, "Student name is required.");
            MessageBox.Show("Please enter the student's name.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtName.Focus();
            return false;
        }

        if (cmbMajor.SelectedItem is null)
        {
            errorProvider.SetError(cmbMajor, "Please select a major.");
            MessageBox.Show("Please choose a major (CS, IT, or Business).", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cmbMajor.Focus();
            return false;
        }

        return true;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateInputs()) return;

        try
        {
            string name = txtName.Text.Trim();
            int age = (int)nudAge.Value;
            string major = cmbMajor.SelectedItem!.ToString()!;
            decimal grade = nudGrade.Value;

            _repository.Insert(name, age, major, grade);
            RefreshAll();
            ClearInputs();
        }
        catch (SqlException ex)
        {
            MessageBox.Show($"Failed to add student:\n{ex.Message}", "SQL Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (_selectedStudentId is null)
        {
            MessageBox.Show("Please select a student row from the grid first.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidateInputs()) return;

        try
        {
            string name = txtName.Text.Trim();
            int age = (int)nudAge.Value;
            string major = cmbMajor.SelectedItem!.ToString()!;
            decimal grade = nudGrade.Value;

            _repository.Update(_selectedStudentId.Value, name, age, major, grade);
            RefreshAll();
            ClearInputs();
        }
        catch (SqlException ex)
        {
            MessageBox.Show($"Failed to update student:\n{ex.Message}", "SQL Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedStudentId is null)
        {
            MessageBox.Show("Please select a student row from the grid first.", "No Selection",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Are you sure you want to delete '{txtName.Text.Trim()}'?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            _repository.Delete(_selectedStudentId.Value);
            RefreshAll();
            ClearInputs();
        }
        catch (SqlException ex)
        {
            MessageBox.Show($"Failed to delete student:\n{ex.Message}", "SQL Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
        if (row.Cells["Id"].Value is null or DBNull) return;

        _selectedStudentId = Convert.ToInt32(row.Cells["Id"].Value);
        string name = Convert.ToString(row.Cells["Name"].Value) ?? string.Empty;
        int age = row.Cells["Age"].Value is null or DBNull ? 20 : Convert.ToInt32(row.Cells["Age"].Value);
        string major = Convert.ToString(row.Cells["Major"].Value) ?? "CS";
        decimal grade = row.Cells["Grade"].Value is null or DBNull ? 0m : Convert.ToDecimal(row.Cells["Grade"].Value);

        txtName.Text = name;
        nudAge.Value = Math.Clamp(age, (int)nudAge.Minimum, (int)nudAge.Maximum);
        cmbMajor.SelectedItem = cmbMajor.Items.Contains(major) ? major : null;
        nudGrade.Value = Math.Clamp(grade, nudGrade.Minimum, nudGrade.Maximum);

        // Part 3 requirement: construct copied Student from selected row and display GetLetter()
        var selectedStudent = new Student(name, age, major, (double)grade);
        lblLetter.Text = $"Selected Letter: {selectedStudent.GetLetter()}";
    }

    private void ClearInputs()
    {
        _selectedStudentId = null;
        txtName.Clear();
        nudAge.Value = 20;
        cmbMajor.SelectedIndex = -1;
        nudGrade.Value = 0;
        lblLetter.Text = "Selected Letter: —";
        errorProvider.Clear();
        dgvStudents.ClearSelection();
        txtName.Focus();
    }

    private void ChangeColorItem_Click(object? sender, EventArgs e)
    {
        using var dialog = new ColorDialog { Color = this.BackColor };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            this.BackColor = dialog.Color;
        }
    }

    private void AboutItem_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Student Manager v1.0\nWindows Programming I — Take-Home Project\nBuilt with C# .NET 10, Windows Forms & ADO.NET.",
            "About Student Manager",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        tmrClock.Stop();
        tmrClock.Dispose();
        base.OnFormClosed(e);
    }
}
