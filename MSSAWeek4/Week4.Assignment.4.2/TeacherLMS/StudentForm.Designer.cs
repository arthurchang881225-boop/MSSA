using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace TeacherLMS
{
    partial class StudentsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtStudentId = new TextBox();
            txtName = new TextBox();
            txtGpa = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSaveTop = new Button();
            dgvStudents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(20, 20);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.PlaceholderText = "Student ID";
            txtStudentId.Size = new Size(200, 23);
            txtStudentId.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 55);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Student name";
            txtName.Size = new Size(200, 23);
            txtName.TabIndex = 1;
            // 
            // txtGpa
            // 
            txtGpa.Location = new Point(20, 90);
            txtGpa.Name = "txtGpa";
            txtGpa.PlaceholderText = "GPA (0.0 - 4.0)";
            txtGpa.Size = new Size(200, 23);
            txtGpa.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 125);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(200, 30);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add student";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(20, 180);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(200, 30);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete selected";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSaveTop
            // 
            btnSaveTop.Location = new Point(20, 220);
            btnSaveTop.Name = "btnSaveTop";
            btnSaveTop.Size = new Size(200, 30);
            btnSaveTop.TabIndex = 5;
            btnSaveTop.Text = "Save top GPA to file";
            btnSaveTop.UseVisualStyleBackColor = true;
            // 
            // dgvStudents
            // 
            dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(240, 20);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(440, 320);
            dgvStudents.TabIndex = 6;
            // 
            // StudentsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 360);
            Controls.Add(dgvStudents);
            Controls.Add(btnSaveTop);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtGpa);
            Controls.Add(txtName);
            Controls.Add(txtStudentId);
            Name = "StudentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Students - Teacher";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStudentId;
        private TextBox txtName;
        private TextBox txtGpa;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnSaveTop;
        private DataGridView dgvStudents;
    }
}