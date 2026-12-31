namespace Student_Record_Management_System;

// Main application window with a clean, responsive 5-tab layout:
// 1. Students  2. Courses  3. Subjects  4. Scores (Marksheet)  5. Statistics & Reports
public class MainForm : Form
{
    private DataManager data = new DataManager();

    // Theme colors
    private readonly Color bgLight = Color.FromArgb(244, 246, 249);
    private readonly Color primaryBlue = Color.FromArgb(37, 99, 235);
    private readonly Color navyHeader = Color.FromArgb(30, 64, 175);
    private readonly Color slateGray = Color.FromArgb(71, 85, 105);
    private readonly Color successGreen = Color.FromArgb(22, 163, 74);
    private readonly Color dangerRed = Color.FromArgb(220, 38, 38);
    private readonly Color borderNavy = Color.FromArgb(30, 58, 138);

    // --- Tab 1: Students Controls ---
    private ComboBox cmbStuMode = new ComboBox();
    private Label lblStuLookup = new Label();
    private TextBox txtStuFetch = new TextBox();
    private Button btnStuFetch = new Button();
    private TextBox txtStuId = new TextBox();
    private TextBox txtStuRollNo = new TextBox();
    private TextBox txtStuFirst = new TextBox();
    private TextBox txtStuLast = new TextBox();
    private ComboBox cmbStuCourse = new ComboBox();
    private DateTimePicker dtpStuBirth = new DateTimePicker();
    private bool hasSelectedBirthDate = false;
    private RadioButton rbStuMale = new RadioButton();
    private RadioButton rbStuFemale = new RadioButton();
    private TextBox txtStuPhone = new TextBox();
    private TextBox txtStuAddress = new TextBox();
    private PictureBox picStuPhoto = new PictureBox();
    private string currentImagePath = "";
    private Button btnStuAdd = new Button();
    private Button btnStuUpdate = new Button();
    private Button btnStuDeleteSelected = new Button();
    private TextBox txtStuSearch = new TextBox();
    private Label lblTotalStudents = new Label();
    private Label lblSelectedStudents = new Label();
    private DataGridView dgvStudents = new DataGridView();
    private bool isSuppressingStuModeEvent = false;

    // --- Tab 2: Courses Controls ---
    private TextBox txtCourseName = new TextBox();
    private NumericUpDown numCourseDuration = new NumericUpDown();
    private TextBox txtCourseDesc = new TextBox();
    private Label lblTotalCourses = new Label();
    private DataGridView dgvCourses = new DataGridView();
    private int currentCourseIndex = 0;

    // --- Tab 3: Subjects Controls ---
    private TextBox txtSubCode = new TextBox();
    private ComboBox cmbSubCourse = new ComboBox();
    private TextBox txtSubName = new TextBox();
    private ComboBox cmbSubType = new ComboBox();
    private NumericUpDown numSubCredits = new NumericUpDown();
    private TextBox txtSubDesc = new TextBox();
    private ComboBox cmbSubFilterCourse = new ComboBox();
    private TextBox txtSubSearch = new TextBox();
    private Label lblTotalSubjects = new Label();
    private DataGridView dgvSubjects = new DataGridView();

    // --- Tab 4: Scores / Marksheet Controls ---
    private TextBox txtScoreRollNo = new TextBox();
    private ComboBox cmbScoreStudent = new ComboBox();
    private ComboBox cmbScoreCourse = new ComboBox();
    private ComboBox cmbScoreSubject = new ComboBox();
    private Label lblScoreLimits = new Label();
    private TextBox txtScoreExt = new TextBox();
    private TextBox txtScoreInt = new TextBox();
    private Label lblScorePreview = new Label();
    private TextBox txtScoreRemarks = new TextBox();
    private ComboBox cmbResultFilterCourse = new ComboBox();
    private ComboBox cmbResultSortBy = new ComboBox();
    private TextBox txtResultSearch = new TextBox();
    private string selectedMarksheetRollNo = "";
    private DataGridView dgvAllResults = new DataGridView();
    private Label lblMarksheetTitle = new Label();
    private Label lblMarksheetSummary = new Label();
    private DataGridView dgvMarksheet = new DataGridView();

    // --- Tab 5: Statistics & Reports Controls ---
    private Label lblStatTotalStu = new Label();
    private Label lblStatMalePct = new Label();
    private Label lblStatFemalePct = new Label();
    private Label lblStatTotalCourses = new Label();
    private Label lblStatTotalSubjects = new Label();
    private RadioButton rbFilterAll = new RadioButton();
    private RadioButton rbFilterMale = new RadioButton();
    private RadioButton rbFilterFemale = new RadioButton();
    private CheckBox chkUseDateRange = new CheckBox();
    private DateTimePicker dtpFilterFrom = new DateTimePicker();
    private DateTimePicker dtpFilterTo = new DateTimePicker();
    private bool hasFilterFromDate = false;
    private bool hasFilterToDate = false;
    private DataGridView dgvReport = new DataGridView();

    public MainForm()
    {
        SetupForm();
        this.Load += (s, e) => LoadInitialData();
    }

    private void SetupForm()
    {
        this.Text = "Student Record Management System - Ashish Nainwal";
        this.Size = new Size(1240, 750);
        this.MinimumSize = new Size(1000, 640);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = bgLight;
        this.Font = new Font("Segoe UI", 9.5f);
        try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        // Top Header Bar
        Panel headerPanel = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = navyHeader };
        this.Controls.Add(headerPanel);

        Label lblHeader = new Label
        {
            Text = "Student Record Management System  |  Ashish Nainwal",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(18, 11),
            AutoSize = true
        };
        headerPanel.Controls.Add(lblHeader);

        TabControl tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
        this.Controls.Add(tabs);
        tabs.BringToFront();

        TabPage tabStudents = new TabPage("Students") { BackColor = bgLight, Padding = new Padding(10) };
        TabPage tabCourses = new TabPage("Courses") { BackColor = bgLight, Padding = new Padding(10) };
        TabPage tabSubjects = new TabPage("Subjects") { BackColor = bgLight, Padding = new Padding(10) };
        TabPage tabScores = new TabPage("Scores") { BackColor = bgLight, Padding = new Padding(10) };
        TabPage tabStats = new TabPage("Statistics & Reports") { BackColor = bgLight, Padding = new Padding(10) };

        tabs.Controls.AddRange(new TabPage[] { tabStudents, tabCourses, tabSubjects, tabScores, tabStats });

        BuildStudentsTab(tabStudents);
        BuildCoursesTab(tabCourses);
        BuildSubjectsTab(tabSubjects);
        BuildScoresTab(tabScores);
        BuildStatsTab(tabStats);

        tabs.SelectedIndexChanged += (s, e) => RefreshAllGridLayouts();
        this.ResizeEnd += (s, e) => RefreshAllGridLayouts();
    }

    private void RefreshAllGridLayouts()
    {
        foreach (DataGridView grid in new[] { dgvStudents, dgvCourses, dgvSubjects, dgvAllResults, dgvMarksheet, dgvReport })
        {
            ApplySmartGridLayout(grid);
            ResetHorizontalScroll(grid);
        }
    }

    private void LoadInitialData()
    {
        try
        {
            data.LoadAll();
            RefreshStudentsTab();
            RefreshCoursesTab();
            RefreshSubjectsTab();
            RefreshScoresTab();
            RefreshStatsTab();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // =========================================================================
    // TAB 1: STUDENTS
    // =========================================================================
    private void BuildStudentsTab(TabPage page)
    {
        TableLayoutPanel layout = CreateTwoColumnLayout(368);
        page.Controls.Add(layout);

        var (outerCard, leftCard) = CreateLeftEntryCard("Student Entry");
        layout.Controls.Add(outerCard, 0, 0);

        AddBoldLabel(leftCard, "Mode:", 14, 14);
        cmbStuMode.Location = new Point(126, 11);
        cmbStuMode.Width = 206;
        cmbStuMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStuMode.Items.AddRange(new object[] { "New Registration", "Existing Student" });
        cmbStuMode.SelectedIndex = 0;
        cmbStuMode.SelectedIndexChanged += CmbStuMode_SelectedIndexChanged;
        leftCard.Controls.Add(cmbStuMode);

        lblStuLookup.Text = "Fetch:";
        lblStuLookup.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblStuLookup.Location = new Point(14, 46);
        lblStuLookup.AutoSize = true;
        leftCard.Controls.Add(lblStuLookup);

        txtStuFetch.Location = new Point(126, 43);
        txtStuFetch.Width = 142;
        txtStuFetch.PlaceholderText = "Student ID or Roll No";
        txtStuFetch.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnStuFetch_Click(s, EventArgs.Empty);
            }
        };
        leftCard.Controls.Add(txtStuFetch);

        btnStuFetch = CreateButton(leftCard, "Fetch", 274, 42, 58, 25, primaryBlue, BtnStuFetch_Click);

        AddBoldLabel(leftCard, "Student ID:", 14, 78);
        txtStuId.Location = new Point(126, 75);
        txtStuId.Width = 206;
        leftCard.Controls.Add(txtStuId);

        AddBoldLabel(leftCard, "Univ. Roll No:", 14, 110);
        txtStuRollNo.Location = new Point(126, 107);
        txtStuRollNo.Width = 206;
        leftCard.Controls.Add(txtStuRollNo);

        AddBoldLabel(leftCard, "First Name:", 14, 142);
        txtStuFirst.Location = new Point(126, 139);
        txtStuFirst.Width = 206;
        leftCard.Controls.Add(txtStuFirst);

        AddBoldLabel(leftCard, "Last Name:", 14, 174);
        txtStuLast.Location = new Point(126, 171);
        txtStuLast.Width = 206;
        leftCard.Controls.Add(txtStuLast);

        AddBoldLabel(leftCard, "Course:", 14, 206);
        cmbStuCourse.Location = new Point(126, 203);
        cmbStuCourse.Width = 206;
        cmbStuCourse.DropDownWidth = 240;
        cmbStuCourse.DropDownStyle = ComboBoxStyle.DropDownList;
        leftCard.Controls.Add(cmbStuCourse);

        AddBoldLabel(leftCard, "Birth Date:", 14, 238);
        dtpStuBirth.Location = new Point(126, 235);
        dtpStuBirth.Width = 206;
        ConfigureBlankDatePicker(dtpStuBirth, () => hasSelectedBirthDate = true, () => hasSelectedBirthDate = false);
        leftCard.Controls.Add(dtpStuBirth);

        AddBoldLabel(leftCard, "Gender:", 14, 272);
        rbStuMale.Text = "Male";
        rbStuMale.Location = new Point(126, 270);
        rbStuMale.AutoSize = true;
        rbStuMale.Checked = true;
        rbStuFemale.Text = "Female";
        rbStuFemale.Location = new Point(198, 270);
        rbStuFemale.AutoSize = true;
        leftCard.Controls.AddRange(new Control[] { rbStuMale, rbStuFemale });

        AddBoldLabel(leftCard, "Phone:", 14, 304);
        txtStuPhone.Location = new Point(126, 301);
        txtStuPhone.Width = 206;
        txtStuPhone.MaxLength = 14;
        txtStuPhone.KeyPress += TxtStuPhone_KeyPress;
        leftCard.Controls.Add(txtStuPhone);

        AddBoldLabel(leftCard, "Address:", 14, 336);
        txtStuAddress.Location = new Point(126, 333);
        txtStuAddress.Size = new Size(206, 48);
        txtStuAddress.Multiline = true;
        leftCard.Controls.Add(txtStuAddress);

        AddBoldLabel(leftCard, "Photo:", 14, 392);
        picStuPhoto.Location = new Point(126, 389);
        picStuPhoto.Size = new Size(95, 95);
        picStuPhoto.BorderStyle = BorderStyle.FixedSingle;
        picStuPhoto.SizeMode = PictureBoxSizeMode.Zoom;
        picStuPhoto.BackColor = Color.FromArgb(248, 250, 252);
        leftCard.Controls.Add(picStuPhoto);

        CreateButton(leftCard, "Upload", 232, 398, 100, 30, primaryBlue, BtnUploadImage_Click);
        CreateButton(leftCard, "Clear", 232, 436, 100, 30, slateGray, (s, e) =>
        {
            currentImagePath = "";
            picStuPhoto.Image = null;
        });

        btnStuAdd = CreateButton(leftCard, "Add", 14, 494, 154, 32, successGreen, BtnAddStudent_Click);
        btnStuUpdate = CreateButton(leftCard, "Update", 178, 494, 154, 32, primaryBlue, BtnUpdateStudent_Click);
        CreateButton(leftCard, "Reset", 14, 532, 318, 32, slateGray, (s, e) =>
        {
            txtStuFetch.Clear();
            ApplyStudentMode(IsExistingStudentMode, clearFields: true);
        });

        ApplyStudentMode(false, clearFields: true);

        Panel rightCard = CreateRightCard();
        layout.Controls.Add(rightCard, 1, 0);

        Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 42 };
        rightCard.Controls.Add(toolbar);

        txtStuSearch.Location = new Point(0, 6);
        txtStuSearch.Width = 185;
        txtStuSearch.PlaceholderText = "Search ID, Roll No, Name, Phone...";
        toolbar.Controls.Add(txtStuSearch);

        CreateButton(toolbar, "Search", 193, 4, 74, 30, primaryBlue, BtnSearchStudent_Click);
        CreateButton(toolbar, "Show All", 273, 4, 76, 30, slateGray, (s, e) =>
        {
            txtStuSearch.Clear();
            RefreshStudentsTab();
        });

        Panel deleteHost = new Panel { Dock = DockStyle.Right, Width = 132 };
        btnStuDeleteSelected = CreateButton(deleteHost, "Delete Selected", 0, 4, 124, 30, dangerRed, BtnRemoveStudent_Click);
        btnStuDeleteSelected.Enabled = false;
        toolbar.Controls.Add(deleteHost);

        lblSelectedStudents.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblSelectedStudents.ForeColor = primaryBlue;
        lblSelectedStudents.AutoSize = true;
        lblSelectedStudents.Dock = DockStyle.Right;
        lblSelectedStudents.Padding = new Padding(0, 8, 12, 0);
        lblSelectedStudents.Text = "Selected: 0";
        toolbar.Controls.Add(lblSelectedStudents);

        lblTotalStudents.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblTotalStudents.ForeColor = navyHeader;
        lblTotalStudents.AutoSize = true;
        lblTotalStudents.Dock = DockStyle.Right;
        lblTotalStudents.Padding = new Padding(0, 8, 4, 0);
        toolbar.Controls.Add(lblTotalStudents);

        StyleGrid(dgvStudents);
        dgvStudents.CellClick += DgvStudents_CellClick;
        Panel gridWrapper = WrapGridWithThickBorder(dgvStudents);
        rightCard.Controls.Add(gridWrapper);
        gridWrapper.BringToFront();
    }

    private bool IsExistingStudentMode => cmbStuMode.SelectedIndex == 1;

    private void CmbStuMode_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (isSuppressingStuModeEvent) return;
        txtStuFetch.Clear();
        ApplyStudentMode(IsExistingStudentMode, clearFields: true);
    }

    private void ApplyStudentMode(bool isExisting, bool clearFields)
    {
        txtStuId.ReadOnly = isExisting;
        txtStuId.BackColor = isExisting ? Color.FromArgb(241, 245, 249) : Color.White;

        lblStuLookup.Visible = isExisting;
        txtStuFetch.Visible = isExisting;
        btnStuFetch.Visible = isExisting;

        btnStuAdd.Enabled = !isExisting;
        btnStuUpdate.Enabled = false;

        if (clearFields)
            ClearStudentForm();
    }

    private void BtnStuFetch_Click(object? sender, EventArgs e)
    {
        string query = txtStuFetch.Text.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            MessageBox.Show("Please enter a Student ID or University Roll No to fetch.", "Fetch Student",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ClearStudentForm();
            btnStuUpdate.Enabled = false;
            return;
        }

        Student? st = null;
        if (int.TryParse(query, out int id))
            st = data.Students.FirstOrDefault(s => s.Id == id);
        st ??= data.Students.FirstOrDefault(s =>
            s.UniversityRollNo.Equals(query, StringComparison.OrdinalIgnoreCase));

        if (st == null)
        {
            MessageBox.Show($"Student not found for '{query}'.", "Student Not Found",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearStudentForm();
            btnStuUpdate.Enabled = false;
            return;
        }

        LoadStudentIntoForm(st);
    }

    private void LoadStudentIntoForm(Student st)
    {
        txtStuId.ReadOnly = true;
        txtStuId.BackColor = Color.FromArgb(241, 245, 249);
        txtStuId.Text = st.Id.ToString();
        txtStuRollNo.Text = st.UniversityRollNo;
        txtStuFirst.Text = st.FirstName;
        txtStuLast.Text = st.LastName;
        int courseIdx = cmbStuCourse.FindStringExact(st.CourseName);
        cmbStuCourse.SelectedIndex = courseIdx >= 0 ? courseIdx : -1;

        hasSelectedBirthDate = true;
        dtpStuBirth.CustomFormat = "yyyy-MM-dd";
        dtpStuBirth.Value = st.BirthDate >= dtpStuBirth.MinDate && st.BirthDate <= dtpStuBirth.MaxDate
            ? st.BirthDate
            : DateTime.Today.AddYears(-18);

        if (st.Gender.Equals("Female", StringComparison.OrdinalIgnoreCase))
        {
            rbStuFemale.Checked = true;
            rbStuMale.Checked = false;
        }
        else
        {
            rbStuMale.Checked = true;
            rbStuFemale.Checked = false;
        }

        txtStuPhone.Text = st.Phone;
        txtStuAddress.Text = st.Address;
        currentImagePath = st.ImagePath;
        picStuPhoto.Image = LoadImageSafely(st.ImagePath);

        btnStuAdd.Enabled = false;
        btnStuUpdate.Enabled = true;
    }

    private void DgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvStudents.Rows.Count) return;

        DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
        if (dgvStudents.Columns["Select"] is DataGridViewColumn selCol && e.ColumnIndex == selCol.Index)
        {
            bool current = row.Cells[selCol.Index].Value is bool b && b;
            row.Cells[selCol.Index].Value = !current;
            UpdateSelectedStudentsCount();
        }
    }

    private List<int> GetCheckedStudentIds()
    {
        List<int> ids = new List<int>();
        if (dgvStudents.Columns["Select"] is not DataGridViewColumn selCol) return ids;
        foreach (DataGridViewRow row in dgvStudents.Rows)
        {
            if (row.Cells[selCol.Index].Value is bool b && b && row.DataBoundItem is Student st)
                ids.Add(st.Id);
        }
        return ids;
    }

    private void UpdateSelectedStudentsCount()
    {
        int count = GetCheckedStudentIds().Count;
        lblSelectedStudents.Text = $"Selected: {count}";
        btnStuDeleteSelected.Enabled = count > 0;
    }

    private void RefreshStudentsTab(List<Student>? customList = null)
    {
        string prevCourse = cmbStuCourse.SelectedItem?.ToString() ?? "";
        cmbStuCourse.Items.Clear();
        foreach (Course c in data.Courses)
            cmbStuCourse.Items.Add(c.Name);
        if (!string.IsNullOrEmpty(prevCourse))
        {
            int idx = cmbStuCourse.FindStringExact(prevCourse);
            cmbStuCourse.SelectedIndex = idx >= 0 ? idx : -1;
        }

        List<Student> list = customList ?? data.Students;
        dgvStudents.DataSource = null;
        dgvStudents.Columns.Clear();

        DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn
        {
            Name = "Select",
            HeaderText = "Select",
            Width = 56,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            ThreeState = false
        };
        dgvStudents.Columns.Add(chkCol);
        dgvStudents.DataSource = new BindingSource { DataSource = list };

        if (dgvStudents.Columns["Id"] is DataGridViewColumn idCol) idCol.HeaderText = "Student ID";
        if (dgvStudents.Columns["ImagePath"] is DataGridViewColumn imgCol) imgCol.Visible = false;
        if (dgvStudents.Columns["BirthDate"] is DataGridViewColumn bdCol) bdCol.DefaultCellStyle.Format = "yyyy-MM-dd";

        ApplySmartGridLayout(dgvStudents);
        if (dgvStudents.Columns["Select"] is DataGridViewColumn sCol)
        {
            sCol.DisplayIndex = 0;
            sCol.MinimumWidth = 56;
            sCol.Width = 56;
        }
        ResetHorizontalScroll(dgvStudents);

        UpdateSelectedStudentsCount();
        lblTotalStudents.Text = $"Total Students: {data.Students.Count}";
    }

    private void ClearStudentForm()
    {
        txtStuId.Clear();
        txtStuRollNo.Clear();
        txtStuFirst.Clear();
        txtStuLast.Clear();
        cmbStuCourse.SelectedIndex = -1;
        hasSelectedBirthDate = false;
        dtpStuBirth.CustomFormat = " ";
        rbStuMale.Checked = false;
        rbStuFemale.Checked = false;
        txtStuPhone.Clear();
        txtStuAddress.Clear();
        currentImagePath = "";
        picStuPhoto.Image = null;
    }

    private Student? ReadStudentInputs()
    {
        int id;
        if (string.IsNullOrWhiteSpace(txtStuId.Text))
        {
            if (IsExistingStudentMode)
            {
                MessageBox.Show("Please fetch an existing student first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            id = data.GetNextStudentId();
        }
        else if (!int.TryParse(txtStuId.Text.Trim(), out id) || id <= 0)
        {
            MessageBox.Show("Please enter a valid positive Student ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        string rollNo = txtStuRollNo.Text.Trim();
        if (string.IsNullOrWhiteSpace(rollNo))
        {
            if (IsExistingStudentMode)
            {
                MessageBox.Show("University Roll No is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            rollNo = data.GetNextUniversityRollNo();
        }

        if (string.IsNullOrWhiteSpace(txtStuFirst.Text) || string.IsNullOrWhiteSpace(txtStuLast.Text))
        {
            MessageBox.Show("First Name and Last Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        if (cmbStuCourse.SelectedIndex < 0 || cmbStuCourse.SelectedItem == null)
        {
            MessageBox.Show("Please select a Course.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        if (!hasSelectedBirthDate)
        {
            MessageBox.Show("Please select a Birth Date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        if (!rbStuMale.Checked && !rbStuFemale.Checked)
        {
            MessageBox.Show("Please select a Gender.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        string phone = txtStuPhone.Text.Trim();
        if (!IsValidPhone(phone))
        {
            MessageBox.Show("Phone number must contain only 10 to 13 digits (optional '+' at the start).",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        string courseName = cmbStuCourse.SelectedItem.ToString() ?? "";
        string gender = rbStuMale.Checked ? "Male" : "Female";
        return new Student(id, rollNo, txtStuFirst.Text.Trim(), txtStuLast.Text.Trim(),
            courseName, dtpStuBirth.Value.Date, gender, phone, txtStuAddress.Text.Trim(), currentImagePath);
    }

    private void TxtStuPhone_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar)) return;
        if (e.KeyChar == '+' && txtStuPhone.SelectionStart == 0 && !txtStuPhone.Text.Contains('+')) return;
        if (!char.IsDigit(e.KeyChar)) e.Handled = true;
    }

    private bool IsValidPhone(string phone)
    {
        if (string.IsNullOrEmpty(phone)) return false;
        string digits = phone.StartsWith('+') ? phone.Substring(1) : phone;
        if (digits.Length < 10 || digits.Length > 13) return false;
        foreach (char c in digits)
        {
            if (!char.IsDigit(c)) return false;
        }
        return true;
    }

    private void BtnUploadImage_Click(object? sender, EventArgs e)
    {
        using (OpenFileDialog ofd = new OpenFileDialog())
        {
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Image? img = LoadImageSafely(ofd.FileName);
                if (img != null)
                {
                    currentImagePath = ofd.FileName;
                    picStuPhoto.Image = img;
                }
                else
                {
                    MessageBox.Show("Could not load the selected image file.", "Invalid Image",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }

    private Image? LoadImageSafely(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
        try
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                return Image.FromStream(fs);
        }
        catch { return null; }
    }

    private void BtnAddStudent_Click(object? sender, EventArgs e)
    {
        Student? s = ReadStudentInputs();
        if (s == null) return;

        try
        {
            data.AddStudent(s);
            data.SaveAll();
            ClearStudentForm();
            RefreshStudentsTab();
            RefreshScoresTab();
            RefreshStatsTab();
            MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnUpdateStudent_Click(object? sender, EventArgs e)
    {
        Student? s = ReadStudentInputs();
        if (s == null) return;

        try
        {
            if (data.UpdateStudent(s))
            {
                data.SaveAll();
                RefreshStudentsTab();
                RefreshScoresTab();
                RefreshStatsTab();
                MessageBox.Show("Student updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"No student found with ID {s.Id}.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Duplicate Roll No", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnRemoveStudent_Click(object? sender, EventArgs e)
    {
        List<int> targetIds = GetCheckedStudentIds();
        if (targetIds.Count == 0)
        {
            MessageBox.Show("Check one or more students in the Select column to delete.",
                "Delete Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string idList = string.Join(", ", targetIds);
        DialogResult confirm = MessageBox.Show(
            $"Delete {targetIds.Count} selected student(s) (IDs: {idList})?\n\nAssociated score records will also be removed. Profile photo files on disk will not be deleted.",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes) return;

        int removedCount = 0;
        foreach (int id in targetIds)
        {
            if (data.RemoveStudent(id))
                removedCount++;
        }

        if (removedCount > 0)
        {
            data.SaveAll();
            RefreshStudentsTab();
            RefreshScoresTab();
            RefreshStatsTab();
            MessageBox.Show($"{removedCount} student(s) and their associated score records removed.",
                "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("No matching student records were found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnSearchStudent_Click(object? sender, EventArgs e)
    {
        string query = txtStuSearch.Text.Trim();
        if (string.IsNullOrEmpty(query))
        {
            RefreshStudentsTab();
            return;
        }

        List<Student> results = int.TryParse(query, out int id) && query.Length <= 7
            ? data.SearchStudent(id)
            : data.SearchStudent(query);

        if (results.Count == 0)
        {
            MessageBox.Show("No matching student record found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshStudentsTab();
        }
        else
        {
            RefreshStudentsTab(results);
        }
    }

    // =========================================================================
    // TAB 2: COURSES (Classified by Name only; NO Course ID, NO Hours)
    // =========================================================================
    private void BuildCoursesTab(TabPage page)
    {
        TableLayoutPanel layout = CreateTwoColumnLayout(368);
        page.Controls.Add(layout);

        var (outerCard, leftCard) = CreateLeftEntryCard("Course Entry");
        layout.Controls.Add(outerCard, 0, 0);

        AddBoldLabel(leftCard, "Course Name:", 14, 18);
        txtCourseName.Location = new Point(136, 15);
        txtCourseName.Width = 196;
        leftCard.Controls.Add(txtCourseName);

        AddBoldLabel(leftCard, "Duration (Yrs):", 14, 56);
        numCourseDuration.Location = new Point(136, 53);
        numCourseDuration.Width = 85;
        numCourseDuration.Minimum = 0;
        numCourseDuration.Maximum = 6;
        numCourseDuration.Value = 3;
        leftCard.Controls.Add(numCourseDuration);

        Label lblDurHint = new Label
        {
            Text = "0 = Varies",
            ForeColor = slateGray,
            Location = new Point(231, 56),
            AutoSize = true
        };
        leftCard.Controls.Add(lblDurHint);

        AddBoldLabel(leftCard, "Description:", 14, 94);
        txtCourseDesc.Location = new Point(136, 91);
        txtCourseDesc.Size = new Size(196, 90);
        txtCourseDesc.Multiline = true;
        leftCard.Controls.Add(txtCourseDesc);

        // Clean "Record Navigation" sub-bar with subtle slate pill buttons
        Panel navBar = new Panel
        {
            Location = new Point(14, 198),
            Size = new Size(318, 56),
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.FixedSingle
        };
        leftCard.Controls.Add(navBar);

        Label lblNavTitle = new Label
        {
            Text = "Record Navigation",
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            ForeColor = slateGray,
            Location = new Point(8, 5),
            AutoSize = true
        };
        navBar.Controls.Add(lblNavTitle);

        CreateNavButton(navBar, "First", 8, 23, 72, 26, (s, e) => HighlightCourseRow(0));
        CreateNavButton(navBar, "Prev", 84, 23, 72, 26, (s, e) => HighlightCourseRow(currentCourseIndex - 1));
        CreateNavButton(navBar, "Next", 160, 23, 72, 26, (s, e) => HighlightCourseRow(currentCourseIndex + 1));
        CreateNavButton(navBar, "Last", 236, 23, 72, 26, (s, e) => HighlightCourseRow(data.Courses.Count - 1));

        CreateButton(leftCard, "Add", 14, 270, 154, 32, successGreen, BtnAddCourse_Click);
        CreateButton(leftCard, "Update", 178, 270, 154, 32, primaryBlue, BtnUpdateCourse_Click);
        CreateButton(leftCard, "Remove", 14, 310, 154, 32, dangerRed, BtnRemoveCourse_Click);
        CreateButton(leftCard, "Clear", 178, 310, 154, 32, slateGray, (s, e) => ClearCourseForm());

        Panel rightCard = CreateRightCard();
        layout.Controls.Add(rightCard, 1, 0);

        Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 34 };
        rightCard.Controls.Add(toolbar);

        lblTotalCourses.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        lblTotalCourses.ForeColor = navyHeader;
        lblTotalCourses.AutoSize = true;
        lblTotalCourses.Location = new Point(0, 4);
        toolbar.Controls.Add(lblTotalCourses);

        StyleGrid(dgvCourses);
        Panel gridWrapper = WrapGridWithThickBorder(dgvCourses);
        rightCard.Controls.Add(gridWrapper);
        gridWrapper.BringToFront();
    }

    private void RefreshCoursesTab()
    {
        dgvCourses.DataSource = null;
        dgvCourses.DataSource = new BindingSource { DataSource = data.GetCourseRows() };
        ApplySmartGridLayout(dgvCourses);
        ResetHorizontalScroll(dgvCourses);
        lblTotalCourses.Text = $"Total Courses: {data.Courses.Count}";
    }

    private void ClearCourseForm()
    {
        txtCourseName.Clear();
        numCourseDuration.Value = 3;
        txtCourseDesc.Clear();
    }

    private void HighlightCourseRow(int index)
    {
        if (dgvCourses.Rows.Count == 0) return;
        currentCourseIndex = Math.Clamp(index, 0, dgvCourses.Rows.Count - 1);
        dgvCourses.ClearSelection();
        dgvCourses.Rows[currentCourseIndex].Selected = true;
    }

    private void BtnAddCourse_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCourseName.Text))
        {
            MessageBox.Show("Please enter a Course Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            data.AddCourse(new Course(txtCourseName.Text.Trim(), (int)numCourseDuration.Value, txtCourseDesc.Text.Trim()));
            data.SaveAll();
            ClearCourseForm();
            RefreshCoursesTab();
            RefreshStudentsTab();
            RefreshSubjectsTab();
            RefreshScoresTab();
            RefreshStatsTab();
            MessageBox.Show("Course added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Duplicate Course", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnUpdateCourse_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCourseName.Text))
        {
            MessageBox.Show("Please enter the Course Name to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (data.UpdateCourse(new Course(txtCourseName.Text.Trim(), (int)numCourseDuration.Value, txtCourseDesc.Text.Trim())))
        {
            data.SaveAll();
            RefreshCoursesTab();
            MessageBox.Show("Course updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show($"No course found named '{txtCourseName.Text.Trim()}'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnRemoveCourse_Click(object? sender, EventArgs e)
    {
        string name = txtCourseName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Enter a Course Name to remove.", "Remove", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (data.RemoveCourse(name))
            {
                data.SaveAll();
                ClearCourseForm();
                RefreshCoursesTab();
                RefreshStudentsTab();
                RefreshSubjectsTab();
                RefreshScoresTab();
                RefreshStatsTab();
                MessageBox.Show("Course removed.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"No course found named '{name}'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Cannot Remove Course", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // =========================================================================
    // TAB 3: SUBJECTS (String SubjectCode, Type, Credits 1-4)
    // =========================================================================
    private void BuildSubjectsTab(TabPage page)
    {
        TableLayoutPanel layout = CreateTwoColumnLayout(368);
        page.Controls.Add(layout);

        var (outerCard, leftCard) = CreateLeftEntryCard("Subject Entry");
        layout.Controls.Add(outerCard, 0, 0);

        AddBoldLabel(leftCard, "Subject Code:", 14, 18);
        txtSubCode.Location = new Point(132, 15);
        txtSubCode.Width = 132;
        txtSubCode.PlaceholderText = "e.g. BCAT111";
        leftCard.Controls.Add(txtSubCode);

        CreateNavButton(leftCard, "Auto", 270, 14, 62, 27, (s, e) => AutoSuggestSubjectCode());

        AddBoldLabel(leftCard, "Course:", 14, 56);
        cmbSubCourse.Location = new Point(132, 53);
        cmbSubCourse.Width = 200;
        cmbSubCourse.DropDownWidth = 240;
        cmbSubCourse.DropDownStyle = ComboBoxStyle.DropDownList;
        leftCard.Controls.Add(cmbSubCourse);

        AddBoldLabel(leftCard, "Subject Name:", 14, 94);
        txtSubName.Location = new Point(132, 91);
        txtSubName.Width = 200;
        leftCard.Controls.Add(txtSubName);

        AddBoldLabel(leftCard, "Type:", 14, 132);
        cmbSubType.Location = new Point(132, 129);
        cmbSubType.Width = 200;
        cmbSubType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSubType.Items.AddRange(new object[] { "Theory", "Practical" });
        cmbSubType.SelectedIndex = 0;
        leftCard.Controls.Add(cmbSubType);

        AddBoldLabel(leftCard, "Credits (1-4):", 14, 170);
        numSubCredits.Location = new Point(132, 167);
        numSubCredits.Width = 100;
        numSubCredits.Minimum = 1;
        numSubCredits.Maximum = 4;
        numSubCredits.Value = 4;
        leftCard.Controls.Add(numSubCredits);

        AddBoldLabel(leftCard, "Description:", 14, 208);
        txtSubDesc.Location = new Point(132, 205);
        txtSubDesc.Size = new Size(200, 80);
        txtSubDesc.Multiline = true;
        leftCard.Controls.Add(txtSubDesc);

        CreateButton(leftCard, "Add", 14, 304, 154, 32, successGreen, BtnAddSubject_Click);
        CreateButton(leftCard, "Update", 178, 304, 154, 32, primaryBlue, BtnUpdateSubject_Click);
        CreateButton(leftCard, "Remove", 14, 344, 154, 32, dangerRed, BtnRemoveSubject_Click);
        CreateButton(leftCard, "Clear", 178, 344, 154, 32, slateGray, (s, e) => ClearSubjectForm());

        Panel rightCard = CreateRightCard();
        layout.Controls.Add(rightCard, 1, 0);

        FlowLayoutPanel toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoSize = true,
            Padding = new Padding(0, 0, 0, 6)
        };
        rightCard.Controls.Add(toolbar);

        Label lblFilter = new Label
        {
            Text = "Filter Course:",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 7, 6, 4)
        };

        cmbSubFilterCourse.Width = 175;
        cmbSubFilterCourse.DropDownWidth = 220;
        cmbSubFilterCourse.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSubFilterCourse.Margin = new Padding(0, 4, 10, 4);
        cmbSubFilterCourse.SelectedIndexChanged += (s, e) => ApplySubjectFilter();

        txtSubSearch.Width = 170;
        txtSubSearch.PlaceholderText = "Search code or name...";
        txtSubSearch.Margin = new Padding(0, 4, 6, 4);

        Button btnSubSearch = CreateFlowButton("Search", 78, primaryBlue, (s, e) => ApplySubjectFilter());
        Button btnSubShowAll = CreateFlowButton("Show All", 82, slateGray, (s, e) =>
        {
            txtSubSearch.Clear();
            if (cmbSubFilterCourse.Items.Count > 0) cmbSubFilterCourse.SelectedIndex = 0;
            ApplySubjectFilter();
        });

        lblTotalSubjects.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblTotalSubjects.ForeColor = navyHeader;
        lblTotalSubjects.AutoSize = true;
        lblTotalSubjects.Margin = new Padding(10, 7, 0, 4);

        toolbar.Controls.AddRange(new Control[]
        {
            lblFilter, cmbSubFilterCourse, txtSubSearch, btnSubSearch, btnSubShowAll, lblTotalSubjects
        });

        StyleGrid(dgvSubjects);
        Panel gridWrapper = WrapGridWithThickBorder(dgvSubjects);
        rightCard.Controls.Add(gridWrapper);
        gridWrapper.BringToFront();
    }

    // Optional helper triggered ONLY when user clicks the "Auto" button
    private void AutoSuggestSubjectCode()
    {
        if (cmbSubCourse.SelectedIndex <= 0 || cmbSubCourse.SelectedItem == null)
        {
            MessageBox.Show("Please select a Course first to generate a Subject Code.",
                "Select Course", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string courseName = cmbSubCourse.SelectedItem.ToString() ?? "";
        string type = cmbSubType.SelectedItem?.ToString() ?? "Theory";
        txtSubCode.Text = data.SuggestNextSubjectCode(courseName, type);
    }

    private void RefreshSubjectsTab()
    {
        cmbSubCourse.Items.Clear();
        cmbSubCourse.Items.Add("Select");
        foreach (Course c in data.Courses)
            cmbSubCourse.Items.Add(c.Name);
        cmbSubCourse.SelectedIndex = 0;

        cmbSubFilterCourse.Items.Clear();
        cmbSubFilterCourse.Items.Add("All Courses");
        foreach (Course c in data.Courses)
            cmbSubFilterCourse.Items.Add(c.Name);
        if (cmbSubFilterCourse.Items.Count > 0) cmbSubFilterCourse.SelectedIndex = 0;

        ApplySubjectFilter();
        txtSubCode.Clear();
    }

    private void ApplySubjectFilter()
    {
        string courseFilter = cmbSubFilterCourse.SelectedItem?.ToString() ?? "All Courses";
        List<SubjectRow> rows = data.GetSubjectRows(courseFilter, txtSubSearch.Text.Trim());
        dgvSubjects.DataSource = null;
        dgvSubjects.DataSource = new BindingSource { DataSource = rows };
        ApplySmartGridLayout(dgvSubjects);
        ResetHorizontalScroll(dgvSubjects);
        lblTotalSubjects.Text = $"Total Subjects: {rows.Count}";
    }

    private void ClearSubjectForm()
    {
        txtSubCode.Clear();
        if (cmbSubCourse.Items.Count > 0) cmbSubCourse.SelectedIndex = 0;
        if (cmbSubType.Items.Count > 0) cmbSubType.SelectedIndex = 0;
        txtSubName.Clear();
        numSubCredits.Value = 4;
        txtSubDesc.Clear();
    }

    private void BtnAddSubject_Click(object? sender, EventArgs e)
    {
        string code = txtSubCode.Text.Trim().ToUpper();
        if (cmbSubCourse.SelectedIndex <= 0 || cmbSubCourse.SelectedItem == null)
        {
            MessageBox.Show("Please select a Course before adding a subject.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(txtSubName.Text))
        {
            MessageBox.Show("Please enter Subject Code and Subject Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string courseName = cmbSubCourse.SelectedItem.ToString() ?? "";
        string type = cmbSubType.SelectedItem?.ToString() ?? "Theory";
        try
        {
            data.AddSubject(new Subject(code, courseName, txtSubName.Text.Trim(), type, (int)numSubCredits.Value, txtSubDesc.Text.Trim()));
            data.SaveAll();
            ClearSubjectForm();
            RefreshSubjectsTab();
            RefreshCoursesTab();
            RefreshScoresTab();
            RefreshStatsTab();
            MessageBox.Show("Subject added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnUpdateSubject_Click(object? sender, EventArgs e)
    {
        string code = txtSubCode.Text.Trim().ToUpper();
        if (cmbSubCourse.SelectedIndex <= 0 || cmbSubCourse.SelectedItem == null)
        {
            MessageBox.Show("Please select a Course before updating a subject.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(txtSubName.Text))
        {
            MessageBox.Show("Please enter Subject Code and Subject Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string courseName = cmbSubCourse.SelectedItem.ToString() ?? "";
        string type = cmbSubType.SelectedItem?.ToString() ?? "Theory";
        try
        {
            if (data.UpdateSubject(new Subject(code, courseName, txtSubName.Text.Trim(), type, (int)numSubCredits.Value, txtSubDesc.Text.Trim())))
            {
                data.SaveAll();
                RefreshSubjectsTab();
                RefreshCoursesTab();
                RefreshScoresTab();
                MessageBox.Show("Subject updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"No subject found with code '{code}'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnRemoveSubject_Click(object? sender, EventArgs e)
    {
        string code = txtSubCode.Text.Trim().ToUpper();
        if (string.IsNullOrWhiteSpace(code))
        {
            MessageBox.Show("Enter a Subject Code to remove.", "Remove", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (data.RemoveSubject(code))
            {
                data.SaveAll();
                ClearSubjectForm();
                RefreshSubjectsTab();
                RefreshCoursesTab();
                RefreshScoresTab();
                RefreshStatsTab();
                MessageBox.Show("Subject removed.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"No subject found with code '{code}'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Cannot Remove Subject", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // =========================================================================
    // TAB 4: SCORES & LIVE STUDENT MARKSHEET
    // =========================================================================
    private void BuildScoresTab(TabPage page)
    {
        TableLayoutPanel layout = CreateTwoColumnLayout(368);
        page.Controls.Add(layout);

        // Left Input Panel wrapped in a styled entry card with navy header strip
        var (outerCard, leftCard) = CreateLeftEntryCard("Marks Entry");
        layout.Controls.Add(outerCard, 0, 0);

        TableLayoutPanel formGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            Padding = new Padding(4, 4, 4, 2)
        };
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122));
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        leftCard.Controls.Add(formGrid);

        txtScoreRollNo.ReadOnly = true;
        txtScoreRollNo.BackColor = Color.FromArgb(241, 245, 249);
        txtScoreRollNo.Width = 198;

        cmbScoreStudent.Width = 198;
        cmbScoreStudent.DropDownWidth = 280;
        cmbScoreStudent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScoreStudent.SelectedIndexChanged += CmbScoreStudent_SelectedIndexChanged;

        cmbScoreCourse.Width = 198;
        cmbScoreCourse.DropDownWidth = 240;
        cmbScoreCourse.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScoreCourse.SelectedIndexChanged += (s, e) => PopulateScoreSubjectsForSelectedCourse();

        cmbScoreSubject.Width = 198;
        cmbScoreSubject.DropDownWidth = 380;
        cmbScoreSubject.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScoreSubject.SelectedIndexChanged += (s, e) => UpdateScoreLimitAndPreview();

        lblScoreLimits.ForeColor = navyHeader;
        lblScoreLimits.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblScoreLimits.AutoSize = true;
        lblScoreLimits.Margin = new Padding(3, 2, 3, 6);

        txtScoreExt.Width = 100;
        txtScoreExt.TextChanged += (s, e) => UpdateScoreLimitAndPreview();
        txtScoreInt.Width = 100;
        txtScoreInt.TextChanged += (s, e) => UpdateScoreLimitAndPreview();

        lblScorePreview.ForeColor = successGreen;
        lblScorePreview.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblScorePreview.AutoSize = true;
        lblScorePreview.Margin = new Padding(3, 2, 3, 6);
        lblScorePreview.Text = "Total: --/100 | GP: -- | Grade: --";

        txtScoreRemarks.Width = 198;
        txtScoreRemarks.Height = 52;
        txtScoreRemarks.Multiline = true;

        int row = 0;
        AddFormRow(formGrid, row++, "Univ. Roll No.:", txtScoreRollNo);
        AddFormRow(formGrid, row++, "Student:", cmbScoreStudent);
        AddFormRow(formGrid, row++, "Course:", cmbScoreCourse);
        AddFormRow(formGrid, row++, "Subject:", cmbScoreSubject);
        formGrid.Controls.Add(new Label(), 0, row);
        formGrid.Controls.Add(lblScoreLimits, 1, row++);
        AddFormRow(formGrid, row++, "Ext. Marks:", txtScoreExt);
        AddFormRow(formGrid, row++, "Int. Marks:", txtScoreInt);
        formGrid.Controls.Add(new Label(), 0, row);
        formGrid.Controls.Add(lblScorePreview, 1, row++);
        AddFormRow(formGrid, row++, "Remarks:", txtScoreRemarks);

        // 2x2 Action Buttons below the TableLayoutPanel
        Panel btnPanel = new Panel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(4, 10, 4, 4) };
        leftCard.Controls.Add(btnPanel);
        btnPanel.BringToFront();

        CreateButton(btnPanel, "Add Marks", 4, 8, 152, 32, successGreen, BtnAddScore_Click);
        CreateButton(btnPanel, "Update", 166, 8, 152, 32, primaryBlue, BtnUpdateScore_Click);
        CreateButton(btnPanel, "Remove", 4, 48, 152, 32, dangerRed, BtnRemoveScore_Click);
        CreateButton(btnPanel, "Clear", 166, 48, 152, 32, slateGray, (s, e) => ClearScoreForm());

        // Right Panel: 2-row TableLayoutPanel (Top 44% All Student Results, Bottom 56% Selected Student Marksheet)
        Panel rightCard = CreateRightCard();
        layout.Controls.Add(rightCard, 1, 0);

        TableLayoutPanel rightRows = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        rightRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        rightRows.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
        rightRows.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
        rightCard.Controls.Add(rightRows);

        // Top Section: 3-row TableLayoutPanel so wrapped toolbar NEVER overlaps or clips Show All
        TableLayoutPanel topSection = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(0, 0, 0, 8),
            Margin = new Padding(0)
        };
        topSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        topSection.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        topSection.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        topSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rightRows.Controls.Add(topSection, 0, 0);

        Label lblAllResults = new Label
        {
            Text = "All Student Results (CGPA && Percentage Summary):",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4)
        };
        topSection.Controls.Add(lblAllResults, 0, 0);

        FlowLayoutPanel resultToolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 0, 4)
        };
        topSection.Resize += (s, e) =>
        {
            if (topSection.ClientSize.Width > 100)
                resultToolbar.MaximumSize = new Size(topSection.ClientSize.Width - 4, 0);
        };
        topSection.Controls.Add(resultToolbar, 0, 1);

        Label lblResFilter = new Label { Text = "Course:", Font = new Font("Segoe UI", 9f, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 6, 4, 2) };
        cmbResultFilterCourse.Width = 115;
        cmbResultFilterCourse.DropDownWidth = 200;
        cmbResultFilterCourse.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbResultFilterCourse.Margin = new Padding(0, 3, 8, 2);
        cmbResultFilterCourse.SelectedIndexChanged += (s, e) => RefreshAllResultsTable();

        Label lblResSort = new Label { Text = "Sort:", Font = new Font("Segoe UI", 9f, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 6, 4, 2) };
        cmbResultSortBy.Width = 135;
        cmbResultSortBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbResultSortBy.Items.AddRange(new object[] { "University Roll No", "Student ID", "Course", "CGPA (High to Low)" });
        cmbResultSortBy.SelectedIndex = 0;
        cmbResultSortBy.Margin = new Padding(0, 3, 8, 2);
        cmbResultSortBy.SelectedIndexChanged += (s, e) => RefreshAllResultsTable();

        txtResultSearch.Width = 125;
        txtResultSearch.PlaceholderText = "Roll No or ID...";
        txtResultSearch.Margin = new Padding(0, 3, 4, 2);

        Button btnResSearch = CreateFlowButton("Search", 66, primaryBlue, (s, e) => RefreshAllResultsTable());
        Button btnResShowAll = CreateFlowButton("Show All", 74, slateGray, (s, e) =>
        {
            txtResultSearch.Clear();
            if (cmbResultFilterCourse.Items.Count > 0) cmbResultFilterCourse.SelectedIndex = 0;
            if (cmbResultSortBy.Items.Count > 0) cmbResultSortBy.SelectedIndex = 0;
            RefreshAllResultsTable();
        });

        resultToolbar.Controls.AddRange(new Control[]
        {
            lblResFilter, cmbResultFilterCourse, lblResSort, cmbResultSortBy, txtResultSearch, btnResSearch, btnResShowAll
        });

        StyleGrid(dgvAllResults);
        dgvAllResults.CellClick += DgvAllResults_CellClick;
        Panel resultsWrapper = WrapGridWithThickBorder(dgvAllResults);
        topSection.Controls.Add(resultsWrapper, 0, 2);

        // Bottom Section: Selected Student Marksheet (2-column header so button NEVER overlaps text)
        Panel bottomSection = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
        rightRows.Controls.Add(bottomSection, 0, 1);

        TableLayoutPanel msHeader = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 0, 0, 6)
        };
        msHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        msHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 192));
        bottomSection.Controls.Add(msHeader);

        FlowLayoutPanel msLabels = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        msHeader.Controls.Add(msLabels, 0, 0);

        lblMarksheetTitle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblMarksheetTitle.ForeColor = navyHeader;
        lblMarksheetTitle.AutoSize = true;
        lblMarksheetTitle.Margin = new Padding(0, 0, 0, 2);
        msLabels.Controls.Add(lblMarksheetTitle);

        lblMarksheetSummary.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblMarksheetSummary.ForeColor = slateGray;
        lblMarksheetSummary.AutoSize = true;
        lblMarksheetSummary.Margin = new Padding(0);
        msLabels.Controls.Add(lblMarksheetSummary);

        msLabels.Resize += (s, e) =>
        {
            int maxW = Math.Max(180, msLabels.ClientSize.Width - 6);
            lblMarksheetTitle.MaximumSize = new Size(maxW, 0);
            lblMarksheetSummary.MaximumSize = new Size(maxW, 0);
        };

        Button btnExportMs = new Button
        {
            Text = "Export Marksheet (PDF)",
            Size = new Size(176, 32),
            BackColor = primaryBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(10, 4, 0, 4)
        };
        btnExportMs.FlatAppearance.BorderSize = 0;
        btnExportMs.Click += BtnExportMarksheet_Click;
        AttachHoverEffect(btnExportMs, primaryBlue);
        msHeader.Controls.Add(btnExportMs, 1, 0);

        StyleGrid(dgvMarksheet);
        Panel msWrapper = WrapGridWithThickBorder(dgvMarksheet);
        bottomSection.Controls.Add(msWrapper);
        msWrapper.BringToFront();
    }

    private void AddFormRow(TableLayoutPanel grid, int row, string labelText, Control inputControl)
    {
        Label lbl = new Label
        {
            Text = labelText,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(2, 6, 4, 6)
        };
        inputControl.Margin = new Padding(2, 4, 2, 4);
        grid.Controls.Add(lbl, 0, row);
        grid.Controls.Add(inputControl, 1, row);
    }

    private void RefreshScoresTab()
    {
        cmbScoreStudent.Items.Clear();
        cmbScoreStudent.Items.Add("Select");
        foreach (Student s in data.Students)
            cmbScoreStudent.Items.Add($"{s.UniversityRollNo} - {s.FirstName} {s.LastName}");
        cmbScoreStudent.SelectedIndex = 0;

        cmbScoreCourse.Items.Clear();
        cmbScoreCourse.Items.Add("Select");
        foreach (Course c in data.Courses)
            cmbScoreCourse.Items.Add(c.Name);
        cmbScoreCourse.SelectedIndex = 0;

        cmbResultFilterCourse.Items.Clear();
        cmbResultFilterCourse.Items.Add("All Courses");
        foreach (Course c in data.Courses)
            cmbResultFilterCourse.Items.Add(c.Name);
        if (cmbResultFilterCourse.Items.Count > 0 && cmbResultFilterCourse.SelectedIndex < 0)
            cmbResultFilterCourse.SelectedIndex = 0;

        txtScoreRollNo.Clear();
        PopulateScoreSubjectsForSelectedCourse();
        RefreshAllResultsTable();
    }

    // Left form Student selector ONLY updates left form Roll No & Course (never changes bottom marksheet)
    private void CmbScoreStudent_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbScoreStudent.SelectedIndex <= 0 || cmbScoreStudent.SelectedItem == null)
        {
            txtScoreRollNo.Clear();
            return;
        }

        string sel = cmbScoreStudent.SelectedItem.ToString() ?? "";
        string rollNo = sel.Split(" - ")[0];
        txtScoreRollNo.Text = rollNo;

        Student? st = data.Students.FirstOrDefault(s => s.UniversityRollNo == rollNo);
        if (st != null && cmbScoreCourse.Items.Contains(st.CourseName))
        {
            cmbScoreCourse.SelectedItem = st.CourseName;
        }
    }

    private void PopulateScoreSubjectsForSelectedCourse()
    {
        cmbScoreSubject.Items.Clear();
        cmbScoreSubject.Items.Add("Select");

        if (cmbScoreCourse.SelectedIndex > 0 && cmbScoreCourse.SelectedItem != null)
        {
            string courseName = cmbScoreCourse.SelectedItem.ToString() ?? "";
            var filtered = data.Subjects.Where(sub => sub.CourseName.Equals(courseName, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (Subject sub in filtered)
                cmbScoreSubject.Items.Add($"{sub.SubjectCode} - {sub.Name} ({sub.Credits} Cr)");
        }

        cmbScoreSubject.SelectedIndex = 0;
        UpdateScoreLimitAndPreview();
    }

    private Subject? GetSelectedScoreSubject()
    {
        if (cmbScoreSubject.SelectedIndex <= 0 || cmbScoreSubject.SelectedItem == null) return null;
        string code = (cmbScoreSubject.SelectedItem.ToString() ?? "").Split(" - ")[0];
        return data.Subjects.FirstOrDefault(s => s.SubjectCode.Equals(code, StringComparison.OrdinalIgnoreCase));
    }

    private void UpdateScoreLimitAndPreview()
    {
        Subject? sub = GetSelectedScoreSubject();
        if (sub == null)
        {
            lblScoreLimits.Text = "";
            lblScorePreview.Text = "Total: --/100 | GP: -- | Grade: --";
            return;
        }

        lblScoreLimits.Text = $"{sub.Type}: Ext (0–{sub.MaxExtMarks}) | Int (0–{sub.MaxIntMarks})";

        if (double.TryParse(txtScoreExt.Text.Trim(), out double ext) &&
            double.TryParse(txtScoreInt.Text.Trim(), out double intl))
        {
            double tot = ext + intl;
            int gp = GradeCalculator.GetGradePoint(tot);
            string gr = GradeCalculator.GetLetterGrade(tot);
            lblScorePreview.Text = $"Total: {tot:0.##}/100 | GP: {gp} | Grade: {gr}";
        }
        else
        {
            lblScorePreview.Text = "Total: --/100 | GP: -- | Grade: --";
        }
    }

    private void RefreshAllResultsTable()
    {
        string courseFilter = cmbResultFilterCourse.SelectedItem?.ToString() ?? "All Courses";
        string sortBy = cmbResultSortBy.SelectedItem?.ToString() ?? "University Roll No";
        string search = txtResultSearch.Text.Trim();

        var list = data.GetFilteredAndSortedResultSummaries(courseFilter, sortBy, search);
        dgvAllResults.DataSource = null;
        dgvAllResults.DataSource = new BindingSource { DataSource = list };
        ApplySmartGridLayout(dgvAllResults);
        ResetHorizontalScroll(dgvAllResults);

        // Auto-select first row if nothing is selected yet (or keep current student)
        if (list.Count > 0)
        {
            if (string.IsNullOrEmpty(selectedMarksheetRollNo) || !list.Any(r => r.UniversityRollNo == selectedMarksheetRollNo))
            {
                selectedMarksheetRollNo = list[0].UniversityRollNo;
                dgvAllResults.Rows[0].Selected = true;
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].UniversityRollNo == selectedMarksheetRollNo)
                    {
                        dgvAllResults.Rows[i].Selected = true;
                        break;
                    }
                }
            }
        }
        else
        {
            selectedMarksheetRollNo = "";
        }

        RefreshSelectedStudentMarksheet();
    }

    // Clicking a row in All Student Results updates ONLY the bottom marksheet (never touches left form)
    private void DgvAllResults_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvAllResults.Rows.Count) return;
        if (dgvAllResults.Rows[e.RowIndex].DataBoundItem is StudentResultSummaryRow row)
        {
            selectedMarksheetRollNo = row.UniversityRollNo;
            RefreshSelectedStudentMarksheet();
        }
    }

    private void RefreshSelectedStudentMarksheet()
    {
        string rollNo = selectedMarksheetRollNo;
        Student? st = data.Students.FirstOrDefault(s => s.UniversityRollNo == rollNo);

        if (st == null)
        {
            lblMarksheetTitle.Text = "Student Marksheet: (Select a student in All Student Results above)";
            lblMarksheetSummary.Text = "";
            dgvMarksheet.DataSource = null;
            return;
        }

        var rows = data.GetStudentMarksheet(rollNo, out double obt, out int max, out int credits,
            out double cgpa, out double pct, out string res);

        double actualPct = max > 0 ? Math.Round((obt / max) * 100.0, 2, MidpointRounding.AwayFromZero) : 0;
        lblMarksheetTitle.Text = $"Student Marksheet: {st.FirstName} {st.LastName} (Roll No: {st.UniversityRollNo} | Course: {st.CourseName})";
        lblMarksheetSummary.Text = $"Total Marks: {obt:0.##} / {max}  |  Actual %: {actualPct:0.00}%  |  Credits: {credits}  |  CGPA: {cgpa:0.00} / 10  |  Eq. % (CGPA×9.5): {pct:0.00}%  |  Result: {res}";

        dgvMarksheet.DataSource = null;
        dgvMarksheet.DataSource = new BindingSource { DataSource = rows };
        ApplySmartGridLayout(dgvMarksheet);
        ResetHorizontalScroll(dgvMarksheet);
    }

    private void ClearScoreForm()
    {
        if (cmbScoreStudent.Items.Count > 0) cmbScoreStudent.SelectedIndex = 0;
        if (cmbScoreCourse.Items.Count > 0) cmbScoreCourse.SelectedIndex = 0;
        if (cmbScoreSubject.Items.Count > 0) cmbScoreSubject.SelectedIndex = 0;
        txtScoreRollNo.Clear();
        txtScoreExt.Clear();
        txtScoreInt.Clear();
        txtScoreRemarks.Clear();
        UpdateScoreLimitAndPreview();
    }

    private void BtnAddScore_Click(object? sender, EventArgs e)
    {
        if (cmbScoreStudent.SelectedIndex <= 0 || cmbScoreCourse.SelectedIndex <= 0 || cmbScoreSubject.SelectedIndex <= 0)
        {
            MessageBox.Show("Please select a valid Student, Course, and Subject.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!double.TryParse(txtScoreExt.Text.Trim(), out double ext) || !double.TryParse(txtScoreInt.Text.Trim(), out double intl))
        {
            MessageBox.Show("Please enter valid numeric External and Internal marks.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string rollNo = txtScoreRollNo.Text.Trim();
        Student? st = data.Students.FirstOrDefault(s => s.UniversityRollNo == rollNo);
        int stuId = st?.Id ?? 0;
        string courseName = cmbScoreCourse.SelectedItem?.ToString() ?? "";
        string subCode = (cmbScoreSubject.SelectedItem?.ToString() ?? "").Split(" - ")[0];

        try
        {
            data.AddScore(new Score(rollNo, stuId, courseName, subCode, ext, intl, txtScoreRemarks.Text.Trim()));
            data.SaveAll();
            ClearScoreForm();
            RefreshAllResultsTable();
            RefreshSelectedStudentMarksheet();
            MessageBox.Show("Marks added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnUpdateScore_Click(object? sender, EventArgs e)
    {
        if (cmbScoreStudent.SelectedIndex <= 0 || cmbScoreCourse.SelectedIndex <= 0 || cmbScoreSubject.SelectedIndex <= 0)
        {
            MessageBox.Show("Please select a valid Student, Course, and Subject.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!double.TryParse(txtScoreExt.Text.Trim(), out double ext) || !double.TryParse(txtScoreInt.Text.Trim(), out double intl))
        {
            MessageBox.Show("Please enter valid numeric External and Internal marks.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string rollNo = txtScoreRollNo.Text.Trim();
        Student? st = data.Students.FirstOrDefault(s => s.UniversityRollNo == rollNo);
        int stuId = st?.Id ?? 0;
        string courseName = cmbScoreCourse.SelectedItem?.ToString() ?? "";
        string subCode = (cmbScoreSubject.SelectedItem?.ToString() ?? "").Split(" - ")[0];

        try
        {
            if (data.UpdateScore(new Score(rollNo, stuId, courseName, subCode, ext, intl, txtScoreRemarks.Text.Trim())))
            {
                data.SaveAll();
                ClearScoreForm();
                RefreshAllResultsTable();
                RefreshSelectedStudentMarksheet();
                MessageBox.Show("Marks updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"No marks found for Roll No {rollNo} in {subCode}.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (InvalidRecordException ex)
        {
            MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnRemoveScore_Click(object? sender, EventArgs e)
    {
        if (cmbScoreStudent.SelectedIndex <= 0 || cmbScoreCourse.SelectedIndex <= 0 || cmbScoreSubject.SelectedIndex <= 0)
        {
            MessageBox.Show("Please select a valid Student, Course, and Subject to remove marks.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string rollNo = txtScoreRollNo.Text.Trim();
        string subCode = (cmbScoreSubject.SelectedItem?.ToString() ?? "").Split(" - ")[0];

        if (data.RemoveScore(rollNo, subCode))
        {
            data.SaveAll();
            ClearScoreForm();
            RefreshAllResultsTable();
            RefreshSelectedStudentMarksheet();
            MessageBox.Show("Marks removed.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show($"No marks found for Roll No {rollNo} in {subCode}.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnExportMarksheet_Click(object? sender, EventArgs e)
    {
        Student? st = data.Students.FirstOrDefault(s => s.UniversityRollNo == selectedMarksheetRollNo);
        if (st == null)
        {
            MessageBox.Show("Please select a student in the All Student Results table first.",
                "Export Marksheet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        MarksheetPdfExporter.ExportStudentMarksheetPdf(st, data);
    }

    // =========================================================================
    // TAB 5: STATISTICS & REPORTS
    // =========================================================================
    private void BuildStatsTab(TabPage page)
    {
        TableLayoutPanel layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.Controls.Add(layout);

        TableLayoutPanel cardsRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            Height = 95,
            Margin = new Padding(0, 0, 0, 8)
        };
        for (int i = 0; i < 5; i++)
            cardsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        layout.Controls.Add(cardsRow, 0, 0);

        lblStatTotalStu = CreateStatCard(cardsRow, 0, 5, "Total Students", "0", primaryBlue);
        lblStatMalePct = CreateStatCard(cardsRow, 1, 5, "Male %", "0.00%", successGreen);
        lblStatFemalePct = CreateStatCard(cardsRow, 2, 5, "Female %", "0.00%", navyHeader);
        lblStatTotalCourses = CreateStatCard(cardsRow, 3, 5, "Total Courses", "0", slateGray);
        lblStatTotalSubjects = CreateStatCard(cardsRow, 4, 5, "Total Subjects", "0", borderNavy);

        Panel filterCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AutoSize = true,
            Padding = new Padding(10, 8, 10, 8),
            Margin = new Padding(0, 0, 0, 8)
        };
        layout.Controls.Add(filterCard, 0, 1);

        FlowLayoutPanel filterFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoSize = true
        };
        filterCard.Controls.Add(filterFlow);

        Label lblGender = new Label
        {
            Text = "Gender:",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 7, 6, 4)
        };

        rbFilterAll.Text = "All";
        rbFilterAll.AutoSize = true;
        rbFilterAll.Checked = true;
        rbFilterAll.Margin = new Padding(2, 6, 8, 4);

        rbFilterMale.Text = "Male";
        rbFilterMale.AutoSize = true;
        rbFilterMale.Margin = new Padding(2, 6, 8, 4);

        rbFilterFemale.Text = "Female";
        rbFilterFemale.AutoSize = true;
        rbFilterFemale.Margin = new Padding(2, 6, 16, 4);

        chkUseDateRange.Text = "Birth Date Range:";
        chkUseDateRange.AutoSize = true;
        chkUseDateRange.Margin = new Padding(4, 6, 8, 4);

        dtpFilterFrom.Width = 115;
        dtpFilterFrom.Enabled = false;
        dtpFilterFrom.Margin = new Padding(2, 4, 6, 4);
        ConfigureBlankDatePicker(dtpFilterFrom, () => hasFilterFromDate = true, () => hasFilterFromDate = false);

        Label lblTo = new Label
        {
            Text = "to",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(2, 7, 6, 4)
        };

        dtpFilterTo.Width = 115;
        dtpFilterTo.Enabled = false;
        dtpFilterTo.Margin = new Padding(2, 4, 16, 4);
        ConfigureBlankDatePicker(dtpFilterTo, () => hasFilterToDate = true, () => hasFilterToDate = false);

        chkUseDateRange.CheckedChanged += (s, e) =>
        {
            bool enabled = chkUseDateRange.Checked;
            dtpFilterFrom.Enabled = enabled;
            dtpFilterTo.Enabled = enabled;
            if (!enabled)
            {
                hasFilterFromDate = false;
                hasFilterToDate = false;
                dtpFilterFrom.CustomFormat = " ";
                dtpFilterTo.CustomFormat = " ";
            }
        };

        Button btnApply = CreateFlowButton("Apply Filter", 105, primaryBlue, (s, e) => ApplyReportFilter());
        Button btnPdf = CreateFlowButton("Export PDF", 105, dangerRed, BtnExportPdf_Click);

        filterFlow.Controls.AddRange(new Control[]
        {
            lblGender, rbFilterAll, rbFilterMale, rbFilterFemale,
            chkUseDateRange, dtpFilterFrom, lblTo, dtpFilterTo,
            btnApply, btnPdf
        });

        Panel tableCard = CreateRightCard();
        tableCard.Margin = new Padding(0);
        layout.Controls.Add(tableCard, 0, 2);

        StyleGrid(dgvReport);
        Panel reportWrapper = WrapGridWithThickBorder(dgvReport);
        tableCard.Controls.Add(reportWrapper);
    }

    private void RefreshStatsTab()
    {
        lblStatTotalStu.Text = data.Students.Count.ToString();
        lblStatMalePct.Text = $"{data.GetMalePercentage():0.00}%";
        lblStatFemalePct.Text = $"{data.GetFemalePercentage():0.00}%";
        lblStatTotalCourses.Text = data.Courses.Count.ToString();
        lblStatTotalSubjects.Text = data.Subjects.Count.ToString();
        ApplyReportFilter();
    }

    private List<Student> GetFilteredReportStudents()
    {
        string gender = rbFilterMale.Checked ? "Male" : (rbFilterFemale.Checked ? "Female" : "All");
        return data.FilterStudents(gender, chkUseDateRange.Checked, dtpFilterFrom.Value, dtpFilterTo.Value);
    }

    private void ApplyReportFilter()
    {
        if (chkUseDateRange.Checked && (!hasFilterFromDate || !hasFilterToDate))
        {
            MessageBox.Show("Please select both From and To dates for the Birth Date Range.",
                "Date Range", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        List<Student> filtered = GetFilteredReportStudents();
        dgvReport.DataSource = null;
        dgvReport.DataSource = new BindingSource { DataSource = filtered };

        if (dgvReport.Columns["Id"] is DataGridViewColumn idCol) idCol.HeaderText = "StudentId";
        if (dgvReport.Columns["ImagePath"] is DataGridViewColumn imgCol) imgCol.Visible = false;
        if (dgvReport.Columns["BirthDate"] is DataGridViewColumn bdCol) bdCol.DefaultCellStyle.Format = "yyyy-MM-dd";

        ApplySmartGridLayout(dgvReport);
        ResetHorizontalScroll(dgvReport);
    }

    private void BtnExportPdf_Click(object? sender, EventArgs e)
    {
        if (dgvReport.SelectedRows.Count == 0 ||
            dgvReport.SelectedRows[0].DataBoundItem is not Student selectedStudent)
        {
            MessageBox.Show("Please select a student row in the table first to export their PDF marksheet.",
                "Select Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        MarksheetPdfExporter.ExportStudentMarksheetPdf(selectedStudent, data);
    }

    // =========================================================================
    // SHARED RESPONSIVE & STYLING HELPERS
    // =========================================================================
    private TableLayoutPanel CreateTwoColumnLayout(int leftWidth)
    {
        TableLayoutPanel tlp = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, leftWidth));
        tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return tlp;
    }

    private Panel CreateRightCard()
    {
        return new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12),
            Margin = new Padding(10, 0, 0, 0)
        };
    }

    private Label CreateStatCard(TableLayoutPanel parent, int colIndex, int totalCols, string title, string value, Color accent)
    {
        Panel card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(colIndex == 0 ? 0 : 5, 0, colIndex == totalCols - 1 ? 0 : 5, 0)
        };
        parent.Controls.Add(card, colIndex, 0);

        Label lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = slateGray,
            Location = new Point(14, 14),
            AutoSize = true
        };
        card.Controls.Add(lblTitle);

        Label lblVal = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 18f, FontStyle.Bold),
            ForeColor = accent,
            Location = new Point(14, 38),
            AutoSize = true
        };
        card.Controls.Add(lblVal);

        return lblVal;
    }

    private void AddBoldLabel(Control parent, string text, int x, int y)
    {
        Label lbl = new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Location = new Point(x, y),
            AutoSize = true
        };
        parent.Controls.Add(lbl);
    }

    // Creates a styled white left-side card with a pinned Navy header strip and scrollable body
    private (Panel card, Panel body) CreateLeftEntryCard(string headerTitle)
    {
        Panel card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0)
        };

        Panel header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 38,
            BackColor = borderNavy
        };
        card.Controls.Add(header);

        Label lblHeader = new Label
        {
            Text = headerTitle,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(14, 9),
            AutoSize = true
        };
        header.Controls.Add(lblHeader);

        Panel body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            AutoScroll = true,
            Padding = new Padding(10, 8, 10, 18)
        };
        card.Controls.Add(body);
        body.BringToFront();

        return (card, body);
    }

    // Subtle soft slate pill button for Record Navigation / Auto Code helper
    private Button CreateNavButton(Control parent, string text, int x, int y, int w, int h, EventHandler onClick)
    {
        Color baseColor = Color.FromArgb(226, 232, 240);
        Color hoverColor = Color.FromArgb(203, 213, 225);

        Button btn = new Button
        {
            Text = text,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = baseColor,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
        btn.MouseLeave += (s, e) => btn.BackColor = baseColor;
        btn.Click += onClick;
        parent.Controls.Add(btn);
        return btn;
    }

    // Adds a subtle darkening hover effect to primary/action flat buttons
    private void AttachHoverEffect(Button btn, Color baseColor)
    {
        Color hoverColor = Color.FromArgb(
            Math.Max(0, baseColor.R - 20),
            Math.Max(0, baseColor.G - 20),
            Math.Max(0, baseColor.B - 20));
        btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
        btn.MouseLeave += (s, e) => btn.BackColor = baseColor;
    }

    private Button CreateButton(Control parent, string text, int x, int y, int w, int h, Color bgColor, EventHandler onClick)
    {
        Button btn = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = bgColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += onClick;
        AttachHoverEffect(btn, bgColor);
        parent.Controls.Add(btn);
        return btn;
    }

    private Button CreateFlowButton(string text, int w, Color bgColor, EventHandler onClick)
    {
        Button btn = new Button
        {
            Text = text,
            Size = new Size(w, 30),
            BackColor = bgColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(4, 2, 4, 2)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += onClick;
        AttachHoverEffect(btn, bgColor);
        return btn;
    }

    private void ConfigureBlankDatePicker(DateTimePicker dtp, Action onSelected, Action onCleared)
    {
        dtp.MinDate = new DateTime(1950, 1, 1);
        dtp.MaxDate = DateTime.Today;
        dtp.Format = DateTimePickerFormat.Custom;
        dtp.CustomFormat = " ";

        dtp.ValueChanged += (s, e) =>
        {
            dtp.CustomFormat = "dd-MM-yyyy";
            onSelected();
        };

        dtp.CloseUp += (s, e) =>
        {
            dtp.CustomFormat = "dd-MM-yyyy";
            onSelected();
        };

        dtp.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                dtp.CustomFormat = " ";
                onCleared();
            }
        };
    }

    private Panel WrapGridWithThickBorder(DataGridView grid)
    {
        Panel wrapper = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(2),
            BackColor = borderNavy
        };
        grid.Dock = DockStyle.Fill;
        grid.BorderStyle = BorderStyle.None;
        wrapper.Controls.Add(grid);
        return wrapper;
    }

    private void StyleGrid(DataGridView dgv)
    {
        dgv.BindingContext = new BindingContext();
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.ScrollBars = ScrollBars.Both;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
        dgv.GridColor = Color.FromArgb(203, 213, 225);
        dgv.RowHeadersVisible = false;
        dgv.RowTemplate.Height = 28;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dgv.ColumnHeadersHeight = 32;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

        dgv.DataBindingComplete += (s, e) => ApplySmartGridLayout(dgv);
        dgv.Resize += (s, e) => ApplySmartGridLayout(dgv);
    }

    private void ApplySmartGridLayout(DataGridView grid)
    {
        if (grid.Columns.Count == 0 || grid.ClientSize.Width <= 0) return;

        int totalMinWidth = 0;
        foreach (DataGridViewColumn col in grid.Columns)
        {
            if (!col.Visible) continue;
            int preferred = col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true) + 16;
            col.MinimumWidth = Math.Max(60, preferred);
            totalMinWidth += col.MinimumWidth;
        }

        int availableWidth = grid.ClientSize.Width - 2;
        if (availableWidth >= totalMinWidth)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;
                col.FillWeight = col.Name switch
                {
                    "Address" or "Description" or "SubjectName" => 160f,
                    "FirstName" or "LastName" or "StudentName" or "CourseName" or "Name" => 115f,
                    "UniversityRollNo" or "Phone" or "BirthDate" or "Duration" => 95f,
                    _ => 70f
                };
            }
        }
        else
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;
                col.Width = col.MinimumWidth;
            }
            grid.ScrollBars = ScrollBars.Both;
        }
    }

    private void ResetHorizontalScroll(DataGridView grid)
    {
        try
        {
            if (grid.Columns.Count > 0 && grid.Rows.Count > 0)
                grid.FirstDisplayedScrollingColumnIndex = 0;
        }
        catch { }
    }
}
