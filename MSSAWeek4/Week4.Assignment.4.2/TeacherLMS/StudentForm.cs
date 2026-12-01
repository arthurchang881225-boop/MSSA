using System.ComponentModel;

namespace TeacherLMS;

public partial class StudentsForm : Form
{
    // Generic list that notifies the grid on every Add/Remove
    private readonly BindingList<Student> _students = new();

    public StudentsForm()
    {
        InitializeComponent();

        btnAdd.Click += BtnAdd_Click;
        btnDelete.Click += BtnDelete_Click;
        btnSaveTop.Click += BtnSaveTop_Click;

        dgvStudents.ReadOnly = true;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.MultiSelect = false;
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.DataSource = _students;   // bind once; the grid follows the list from now on

        // Sample students for testing
        _students.Add(new Student { StudentId = 1001, Name = "Ava Johnson", Gpa = 3.85m });
        _students.Add(new Student { StudentId = 1002, Name = "Liam Chen", Gpa = 3.42m });
        _students.Add(new Student { StudentId = 1003, Name = "Sofia Martinez", Gpa = 3.97m });
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtStudentId.Text, out var id) || id <= 0)
        {
            Warn("Student ID must be a positive whole number.");
            return;
        }

        if (_students.Any(s => s.StudentId == id))
        {
            Warn($"Student ID {id} already exists.");
            return;
        }

        var name = txtName.Text.Trim();
        if (name.Length == 0)
        {
            Warn("Student name is required.");
            return;
        }

        if (!decimal.TryParse(txtGpa.Text, out var gpa) || gpa is < 0 or > 4)
        {
            Warn("GPA must be a number from 0.0 to 4.0.");
            return;
        }

        _students.Add(new Student { StudentId = id, Name = name, Gpa = gpa });   // grid updates automatically
        ClearInputs();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvStudents.CurrentRow?.DataBoundItem is not Student student)
        {
            Warn("Select a student in the grid first.");
            return;
        }

        var answer = MessageBox.Show($"Delete {student.Name} (ID {student.StudentId})?",
            "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (answer == DialogResult.Yes)
            _students.Remove(student);
    }

    private void BtnSaveTop_Click(object? sender, EventArgs e)
    {
        if (_students.Count == 0)
        {
            Warn("There are no students to save.");
            return;
        }

        // LINQ: find the highest GPA, then every student who has it (handles ties)
        var highestGpa = _students.Max(s => s.Gpa);
        var topStudents = _students.Where(s => s.Gpa == highestGpa).ToList();

        using var dialog = new SaveFileDialog
        {
            FileName = "TopStudent.txt",
            Filter = "Text files (*.txt)|*.txt",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;   // user clicked Cancel

        var text = $"Highest GPA - saved {DateTime.Now:g}"
                 + Environment.NewLine + Environment.NewLine
                 + string.Join(Environment.NewLine + Environment.NewLine, topStudents);

        File.WriteAllText(dialog.FileName, text);

        MessageBox.Show($"Saved to:{Environment.NewLine}{dialog.FileName}", "Saved",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ClearInputs()
    {
        TextBox[] inputs = [txtStudentId, txtName, txtGpa];
        foreach (var box in inputs)
            box.Clear();

        txtStudentId.Focus();
    }

    private static void Warn(string message) =>
        MessageBox.Show(message, "Check input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}