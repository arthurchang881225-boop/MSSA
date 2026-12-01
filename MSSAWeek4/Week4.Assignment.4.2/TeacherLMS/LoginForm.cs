namespace TeacherLMS;

public partial class LoginForm : Form
{
    private const string TeacherUserId = "Teacher";
    private const string TeacherPassword = "Admin";

    public LoginForm()
    {
        InitializeComponent();
        btnLogin.Click += BtnLogin_Click;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        // Guard clause: wrong login → show error and stop
        if (txtUserId.Text.Trim() != TeacherUserId || txtPassword.Text != TeacherPassword)
        {
            MessageBox.Show("Invalid user ID or password.", "Login failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPassword.Clear();
            txtPassword.Focus();
            return;
        }

        var studentsForm = new StudentsForm();
        studentsForm.FormClosed += (_, _) => Close();   // closing the students window exits the app
        Hide();                                         // hide (not close) the login form
        studentsForm.Show();
    }
}