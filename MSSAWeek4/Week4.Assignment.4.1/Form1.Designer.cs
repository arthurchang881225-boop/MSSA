namespace Assignment_4._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtMobile = new TextBox();
            txtWork = new TextBox();
            txtAddress = new TextBox();
            btnAdd = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            btnDelete = new Button();
            dgvContacts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvContacts).BeginInit();
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(20, 20);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "First name";
            txtFirstName.Size = new Size(220, 23);
            txtFirstName.TabIndex = 0;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(20, 55);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "Last name";
            txtLastName.Size = new Size(220, 23);
            txtLastName.TabIndex = 1;
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(20, 90);
            txtMobile.Name = "txtMobile";
            txtMobile.PlaceholderText = "Mobile phone";
            txtMobile.Size = new Size(220, 23);
            txtMobile.TabIndex = 2;
            // 
            // txtWork
            // 
            txtWork.Location = new Point(20, 125);
            txtWork.Name = "txtWork";
            txtWork.PlaceholderText = "Work phone";
            txtWork.Size = new Size(220, 23);
            txtWork.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(20, 160);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Address";
            txtAddress.Size = new Size(220, 23);
            txtAddress.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 195);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(220, 30);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add contact";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 260);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name";
            txtSearch.Size = new Size(140, 23);
            txtSearch.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(165, 259);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 25);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(20, 295);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(107, 30);
            btnShowAll.TabIndex = 8;
            btnShowAll.Text = "Show all";
            btnShowAll.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(133, 295);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(107, 30);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // dgvContacts
            // 
            dgvContacts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContacts.Location = new Point(260, 20);
            dgvContacts.Name = "dgvContacts";
            dgvContacts.Size = new Size(620, 380);
            dgvContacts.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 420);
            Controls.Add(dgvContacts);
            Controls.Add(btnDelete);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnAdd);
            Controls.Add(txtAddress);
            Controls.Add(txtWork);
            Controls.Add(txtMobile);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phone Book";
            ((System.ComponentModel.ISupportInitialize)dgvContacts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMobile;
        private TextBox txtWork;
        private TextBox txtAddress;
        private Button btnAdd;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnShowAll;
        private Button btnDelete;
        private DataGridView dgvContacts;
    }
}