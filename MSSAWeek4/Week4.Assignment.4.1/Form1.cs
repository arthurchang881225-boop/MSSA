namespace Assignment_4._1;

public partial class Form1 : Form
{
    // Key = full name, Value = the Person.
    // OrdinalIgnoreCase means "john smith" finds "John Smith".
    private readonly Dictionary<string, Person> _contacts = new(StringComparer.OrdinalIgnoreCase);

    public Form1()
    {
        InitializeComponent();

        // Connect buttons to their methods (don't also double-click them in the designer)
        btnAdd.Click += BtnAdd_Click;
        btnDelete.Click += BtnDelete_Click;
        btnSearch.Click += BtnSearch_Click;
        btnShowAll.Click += (_, _) => RefreshGrid();

        // Grid settings: read-only, select whole rows, no blank "new row" at the bottom
        dgvContacts.ReadOnly = true;
        dgvContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvContacts.MultiSelect = false;
        dgvContacts.AllowUserToAddRows = false;
        dgvContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Sample data so the grid isn't empty on first run
        AddPerson(new Person { FirstName = "John", LastName = "Smith", MobilePhone = "206-555-0101", WorkPhone = "425-555-0199", Address = "123 Pine St, Seattle, WA" });
        AddPerson(new Person { FirstName = "Maria", LastName = "Garcia", MobilePhone = "206-555-0142", WorkPhone = "206-555-0177", Address = "45 Lake Ave, Bellevue, WA" });

        RefreshGrid();
    }

    // TryAdd returns false (instead of crashing) if the key already exists
    private bool AddPerson(Person person) => _contacts.TryAdd(person.FullName, person);

    // A DataGridView can't bind to a Dictionary directly, so bind to a List of its Values
    private void RefreshGrid(IEnumerable<Person>? people = null)
    {
        dgvContacts.DataSource = null;                              // reset so the grid redraws
        dgvContacts.DataSource = (people ?? _contacts.Values).ToList();

        // Hide the FullName column (it's just the key, already shown as First + Last)
        if (dgvContacts.Columns["FullName"] is { } col)
            col.Visible = false;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
        {
            MessageBox.Show("First and last name are required.", "Missing info",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var person = new Person
        {
            FirstName = txtFirstName.Text.Trim(),
            LastName = txtLastName.Text.Trim(),
            MobilePhone = txtMobile.Text.Trim(),
            WorkPhone = txtWork.Text.Trim(),
            Address = txtAddress.Text.Trim()
        };

        if (!AddPerson(person))
        {
            MessageBox.Show($"{person.FullName} is already in the phone book.", "Duplicate",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        RefreshGrid();
        ClearInputs();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        // The selected row's DataBoundItem is the actual Person object
        if (dgvContacts.CurrentRow?.DataBoundItem is not Person person)
        {
            MessageBox.Show("Select a person in the grid first.", "Nothing selected",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show($"Are you sure you want to delete {person.FullName}?",
            "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (answer == DialogResult.Yes)
        {
            _contacts.Remove(person.FullName);
            RefreshGrid();
        }
    }

    private void BtnSearch_Click(object? sender, EventArgs e)
    {
        var name = txtSearch.Text.Trim();
        if (name.Length == 0)
        {
            RefreshGrid();
            return;
        }

        // 1) Exact full-name match: instant Dictionary lookup by key
        if (_contacts.TryGetValue(name, out var person))
        {
            RefreshGrid([person]);
            MessageBox.Show(person.ToString(), "Contact details");
            return;
        }

        // 2) Partial match, e.g. "john" or "smith"
        var matches = _contacts.Values
            .Where(p => p.FullName.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matches.Count == 0)
        {
            MessageBox.Show($"No contact found for \"{name}\".", "Not found",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        RefreshGrid(matches);
    }

    private void ClearInputs()
    {
        TextBox[] inputs = [txtFirstName, txtLastName, txtMobile, txtWork, txtAddress];
        foreach (var box in inputs)
            box.Clear();

        txtFirstName.Focus();
    }
}