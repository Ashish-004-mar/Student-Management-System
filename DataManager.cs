namespace Student_Record_Management_System;

// Manages Students, Courses, Subjects, Scores, CBCS calculations, and pipe-delimited text files.
public class DataManager
{
    public List<Student> Students { get; private set; } = new List<Student>();
    public List<Course> Courses { get; private set; } = new List<Course>();
    public List<Subject> Subjects { get; private set; } = new List<Subject>();
    public List<Score> Scores { get; private set; } = new List<Score>();

    private readonly string studentsFile = "students.txt";
    private readonly string coursesFile = "courses.txt";
    private readonly string subjectsFile = "subjects.txt";
    private readonly string scoresFile = "scores.txt";

    // ---------------- STUDENT OPERATIONS ----------------

    public int GetNextStudentId()
    {
        if (Students.Count == 0) return 2414016;
        return Students.Max(s => s.Id) + 1;
    }

    public string GetNextUniversityRollNo()
    {
        long maxRoll = 2410305000;
        foreach (Student s in Students)
        {
            if (long.TryParse(s.UniversityRollNo, out long r) && r >= maxRoll)
                maxRoll = r;
        }
        return (maxRoll + 1).ToString();
    }

    public void AddStudent(Student s)
    {
        if (Students.Any(existing => existing.Id == s.Id))
            throw new InvalidRecordException($"A student with ID {s.Id} already exists.");
        if (Students.Any(existing => existing.UniversityRollNo.Equals(s.UniversityRollNo, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidRecordException($"University Roll No {s.UniversityRollNo} already exists.");
        Students.Add(s);
    }

    public bool UpdateStudent(Student updated)
    {
        if (Students.Any(existing => existing.Id != updated.Id &&
            existing.UniversityRollNo.Equals(updated.UniversityRollNo, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidRecordException($"University Roll No {updated.UniversityRollNo} belongs to another student.");
        }

        foreach (Student s in Students)
        {
            if (s.Id == updated.Id)
            {
                string oldRollNo = s.UniversityRollNo;
                s.UniversityRollNo = updated.UniversityRollNo;
                s.FirstName = updated.FirstName;
                s.LastName = updated.LastName;
                s.CourseName = updated.CourseName;
                s.BirthDate = updated.BirthDate;
                s.Gender = updated.Gender;
                s.Phone = updated.Phone;
                s.Address = updated.Address;
                s.ImagePath = updated.ImagePath;

                // Remap associated Score records if University Roll No changed
                if (!oldRollNo.Equals(updated.UniversityRollNo, StringComparison.OrdinalIgnoreCase))
                {
                    foreach (Score sc in Scores)
                    {
                        if (sc.StudentId == s.Id || sc.UniversityRollNo.Equals(oldRollNo, StringComparison.OrdinalIgnoreCase))
                        {
                            sc.UniversityRollNo = updated.UniversityRollNo;
                            sc.StudentId = s.Id;
                        }
                    }
                }
                return true;
            }
        }
        return false;
    }

    public bool RemoveStudent(int id)
    {
        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].Id == id)
            {
                string rollNo = Students[i].UniversityRollNo;
                Students.RemoveAt(i);
                // Cascade-delete associated Score records so no orphans remain
                Scores.RemoveAll(sc =>
                    sc.StudentId == id ||
                    (!string.IsNullOrWhiteSpace(rollNo) && sc.UniversityRollNo.Equals(rollNo, StringComparison.OrdinalIgnoreCase)));
                return true;
            }
        }
        return false;
    }

    // Overloaded Method 1: Search student by exact ID
    public List<Student> SearchStudent(int id)
    {
        return Students.Where(s => s.Id == id).ToList();
    }

    // Overloaded Method 2: Search students by Roll No, First Name, Last Name, Course, or Phone
    public List<Student> SearchStudent(string keyword)
    {
        return Students.Where(s =>
            s.UniversityRollNo.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            s.FirstName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            s.LastName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            s.CourseName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            s.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }

    // ---------------- COURSE OPERATIONS ----------------

    public void AddCourse(Course c)
    {
        if (Courses.Any(existing => existing.Name.Equals(c.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidRecordException($"Course '{c.Name}' already exists.");
        Courses.Add(c);
        SaveLines(coursesFile, Courses.Select(course => course.ToFileLine()));
    }

    public bool UpdateCourse(Course updated)
    {
        foreach (Course c in Courses)
        {
            if (c.Name.Equals(updated.Name, StringComparison.OrdinalIgnoreCase))
            {
                c.DurationYears = updated.DurationYears;
                c.Description = updated.Description;
                SaveLines(coursesFile, Courses.Select(course => course.ToFileLine()));
                return true;
            }
        }
        return false;
    }

    public bool RemoveCourse(string courseName)
    {
        if (Subjects.Any(sub => sub.CourseName.Equals(courseName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidRecordException($"Cannot remove '{courseName}' because it still has Subjects attached.");
        if (Students.Any(st => st.CourseName.Equals(courseName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidRecordException($"Cannot remove '{courseName}' because Students are enrolled in it.");

        for (int i = 0; i < Courses.Count; i++)
        {
            if (Courses[i].Name.Equals(courseName, StringComparison.OrdinalIgnoreCase))
            {
                Courses.RemoveAt(i);
                SaveLines(coursesFile, Courses.Select(course => course.ToFileLine()));
                return true;
            }
        }
        return false;
    }

    public List<CourseRow> GetCourseRows()
    {
        return Courses.Select(c => new CourseRow
        {
            Name = c.Name,
            Duration = c.DurationYears == 0 ? "Varies" : $"{c.DurationYears} Years",
            TotalSubjects = Subjects.Count(sub => sub.CourseName.Equals(c.Name, StringComparison.OrdinalIgnoreCase)),
            Description = c.Description
        }).ToList();
    }

    // ---------------- SUBJECT OPERATIONS ----------------

    // Auto-suggests the next SubjectCode like BCAT111 or BCAP103
    public string SuggestNextSubjectCode(string courseName, string type)
    {
        string prefix = courseName.ToUpper() switch
        {
            "BCA" => "BCA",
            "MCA" => "MCA",
            "B.TECH" => "BTECH",
            "M.TECH" => "MTECH",
            "BBA" => "BBA",
            "MBA" => "MBA",
            "B.COM" => "BCOM",
            "B.COM HONOURS (BCH)" => "BCH",
            "M.COM" => "MCOM",
            _ => "OTH"
        };
        char typeChar = type.Equals("Practical", StringComparison.OrdinalIgnoreCase) ? 'P' : 'T';
        string basePrefix = $"{prefix}{typeChar}";

        int num = 101;
        while (Subjects.Any(s => s.SubjectCode.Equals($"{basePrefix}{num}", StringComparison.OrdinalIgnoreCase)))
            num++;

        return $"{basePrefix}{num}";
    }

    public void AddSubject(Subject sub)
    {
        if (Subjects.Any(existing => existing.SubjectCode.Equals(sub.SubjectCode, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidRecordException($"Subject Code '{sub.SubjectCode}' already exists.");
        if (sub.Credits < 1 || sub.Credits > 4)
            throw new InvalidRecordException("Subject Credits must be between 1 and 4.");
        Subjects.Add(sub);
    }

    public bool UpdateSubject(Subject updated)
    {
        if (updated.Credits < 1 || updated.Credits > 4)
            throw new InvalidRecordException("Subject Credits must be between 1 and 4.");

        foreach (Subject sub in Subjects)
        {
            if (sub.SubjectCode.Equals(updated.SubjectCode, StringComparison.OrdinalIgnoreCase))
            {
                sub.CourseName = updated.CourseName;
                sub.Name = updated.Name;
                sub.Type = updated.Type;
                sub.Credits = updated.Credits;
                sub.Description = updated.Description;
                return true;
            }
        }
        return false;
    }

    public bool RemoveSubject(string subjectCode)
    {
        if (Scores.Any(sc => sc.SubjectCode.Equals(subjectCode, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidRecordException($"Cannot remove '{subjectCode}' because Student Marks are recorded for it.");

        for (int i = 0; i < Subjects.Count; i++)
        {
            if (Subjects[i].SubjectCode.Equals(subjectCode, StringComparison.OrdinalIgnoreCase))
            {
                Subjects.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public List<SubjectRow> GetSubjectRows(string courseFilter = "All Courses", string keyword = "")
    {
        IEnumerable<Subject> query = Subjects;
        if (!string.IsNullOrWhiteSpace(courseFilter) && courseFilter != "All Courses")
            query = query.Where(sub => sub.CourseName.Equals(courseFilter, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim();
            query = query.Where(sub =>
                sub.SubjectCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                sub.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                sub.Description.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

        return query.Select(sub => new SubjectRow
        {
            SubjectCode = sub.SubjectCode,
            CourseName = sub.CourseName,
            SubjectName = sub.Name,
            Type = sub.Type,
            Credits = sub.Credits,
            MaxMarks = $"{sub.MaxTotalMarks} ({sub.MaxExtMarks}/{sub.MaxIntMarks})",
            Description = sub.Description
        }).ToList();
    }

    // ---------------- SCORE / MARKSHEET OPERATIONS ----------------

    private void ValidateScoreMarks(Score sc)
    {
        Subject? sub = Subjects.FirstOrDefault(s => s.SubjectCode.Equals(sc.SubjectCode, StringComparison.OrdinalIgnoreCase));
        if (sub == null)
            throw new InvalidRecordException($"Subject '{sc.SubjectCode}' not found.");

        if (sc.ExtMarks < 0 || sc.ExtMarks > sub.MaxExtMarks)
            throw new InvalidRecordException($"{sub.Type} External Marks must be between 0 and {sub.MaxExtMarks}.");
        if (sc.IntMarks < 0 || sc.IntMarks > sub.MaxIntMarks)
            throw new InvalidRecordException($"{sub.Type} Internal Marks must be between 0 and {sub.MaxIntMarks}.");
    }

    public void AddScore(Score sc)
    {
        ValidateScoreMarks(sc);
        if (Scores.Any(existing =>
            existing.UniversityRollNo.Equals(sc.UniversityRollNo, StringComparison.OrdinalIgnoreCase) &&
            existing.SubjectCode.Equals(sc.SubjectCode, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidRecordException($"Marks for Roll No {sc.UniversityRollNo} in {sc.SubjectCode} already exist. Use Update instead.");
        }
        Scores.Add(sc);
    }

    public bool UpdateScore(Score updated)
    {
        ValidateScoreMarks(updated);
        foreach (Score sc in Scores)
        {
            if (sc.UniversityRollNo.Equals(updated.UniversityRollNo, StringComparison.OrdinalIgnoreCase) &&
                sc.SubjectCode.Equals(updated.SubjectCode, StringComparison.OrdinalIgnoreCase))
            {
                sc.CourseName = updated.CourseName;
                sc.ExtMarks = updated.ExtMarks;
                sc.IntMarks = updated.IntMarks;
                sc.Description = updated.Description;
                return true;
            }
        }
        return false;
    }

    public bool RemoveScore(string universityRollNo, string subjectCode)
    {
        for (int i = 0; i < Scores.Count; i++)
        {
            if (Scores[i].UniversityRollNo.Equals(universityRollNo, StringComparison.OrdinalIgnoreCase) &&
                Scores[i].SubjectCode.Equals(subjectCode, StringComparison.OrdinalIgnoreCase))
            {
                Scores.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    // Builds the Selected Student Marksheet rows (all subjects of the student's course) and overall totals
    public List<StudentMarksheetRow> GetStudentMarksheet(string universityRollNo,
        out double obtainedTotal, out int maxTotal, out int totalCredits, out double cgpa, out double percentage, out string result)
    {
        Student? st = Students.FirstOrDefault(s => s.UniversityRollNo.Equals(universityRollNo, StringComparison.OrdinalIgnoreCase));
        var studentScores = Scores
            .Where(sc => sc.UniversityRollNo.Equals(universityRollNo, StringComparison.OrdinalIgnoreCase))
            .ToList();

        string courseName = st?.CourseName ?? studentScores.FirstOrDefault()?.CourseName ?? "";
        var courseSubjects = Subjects
            .Where(sub => sub.CourseName.Equals(courseName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        List<StudentMarksheetRow> rows = new List<StudentMarksheetRow>();
        double weightedGpSum = 0;
        obtainedTotal = 0;
        totalCredits = 0;
        int scoredCount = 0;
        bool hasFail = false;

        foreach (Subject sub in courseSubjects)
        {
            Score? sc = studentScores.FirstOrDefault(x => x.SubjectCode.Equals(sub.SubjectCode, StringComparison.OrdinalIgnoreCase));
            if (sc != null)
            {
                int gp = sc.GradePoint;
                string grade = sc.Grade;
                int creditObt = gp > 0 ? sub.Credits : 0;
                if (grade == "F") hasFail = true;

                rows.Add(new StudentMarksheetRow
                {
                    Type = sub.Type,
                    SubjectCode = sub.SubjectCode,
                    SubjectName = sub.Name,
                    Credit = sub.Credits,
                    MaxExt = sub.MaxExtMarks,
                    MaxInt = sub.MaxIntMarks,
                    MaxTotal = sub.MaxTotalMarks,
                    ObtExt = sc.ExtMarks.ToString("0.##"),
                    ObtInt = sc.IntMarks.ToString("0.##"),
                    ObtTotal = sc.TotalMarks.ToString("0.##"),
                    GradePoint = gp.ToString(),
                    Grade = grade,
                    CreditObt = creditObt.ToString()
                });

                obtainedTotal += sc.TotalMarks;
                totalCredits += sub.Credits;
                weightedGpSum += sub.Credits * gp;
                scoredCount++;
            }
            else
            {
                rows.Add(new StudentMarksheetRow
                {
                    Type = sub.Type,
                    SubjectCode = sub.SubjectCode,
                    SubjectName = sub.Name,
                    Credit = sub.Credits,
                    MaxExt = sub.MaxExtMarks,
                    MaxInt = sub.MaxIntMarks,
                    MaxTotal = sub.MaxTotalMarks,
                    ObtExt = "--",
                    ObtInt = "--",
                    ObtTotal = "--",
                    GradePoint = "--",
                    Grade = "Pending",
                    CreditObt = "--"
                });
            }
        }

        maxTotal = scoredCount * 100;
        cgpa = totalCredits > 0 ? Math.Round(weightedGpSum / totalCredits, 2, MidpointRounding.AwayFromZero) : 0;
        percentage = Math.Round(cgpa * 9.5, 2, MidpointRounding.AwayFromZero);
        result = scoredCount == 0 ? "Pending" : (hasFail ? "Fail" : "Pass");

        return rows;
    }

    // Builds one overall summary row per student, with optional Course filter, Search, and Sort
    public List<StudentResultSummaryRow> GetFilteredAndSortedResultSummaries(string courseFilter = "All Courses",
        string sortBy = "University Roll No", string searchQuery = "")
    {
        List<StudentResultSummaryRow> summaries = new List<StudentResultSummaryRow>();

        foreach (Student st in Students)
        {
            if (!string.IsNullOrWhiteSpace(courseFilter) && courseFilter != "All Courses" &&
                !st.CourseName.Equals(courseFilter, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                string kw = searchQuery.Trim();
                bool matches = st.UniversityRollNo.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                               st.Id.ToString().Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                               $"{st.FirstName} {st.LastName}".Contains(kw, StringComparison.OrdinalIgnoreCase);
                if (!matches) continue;
            }

            GetStudentMarksheet(st.UniversityRollNo, out double obt, out int max, out _, out double cgpa, out double pct, out string res);

            summaries.Add(new StudentResultSummaryRow
            {
                UniversityRollNo = st.UniversityRollNo,
                StudentId = st.Id,
                StudentName = $"{st.FirstName} {st.LastName}",
                Course = st.CourseName,
                ObtainedMarks = obt,
                TotalMaxMarks = max,
                CGPA = cgpa.ToString("0.00"),
                Percentage = $"{pct:0.00}%",
                Grade = max == 0 ? "Pending" : GradeCalculator.GetOverallGrade(cgpa),
                Result = res
            });
        }

        return sortBy switch
        {
            "Student ID" => summaries.OrderBy(r => r.StudentId).ToList(),
            "Course" => summaries.OrderBy(r => r.Course).ThenBy(r => r.UniversityRollNo).ToList(),
            "CGPA (High to Low)" => summaries.OrderByDescending(r => double.Parse(r.CGPA)).ToList(),
            _ => summaries.OrderBy(r => r.UniversityRollNo).ToList()
        };
    }

    // ---------------- LINQ STATISTICS & REPORTS ----------------

    public double GetMalePercentage()
    {
        if (Students.Count == 0) return 0;
        int maleCount = Students.Count(s => s.Gender.Equals("Male", StringComparison.OrdinalIgnoreCase));
        return Math.Round((maleCount * 100.0) / Students.Count, 2);
    }

    public double GetFemalePercentage()
    {
        if (Students.Count == 0) return 0;
        int femaleCount = Students.Count(s => s.Gender.Equals("Female", StringComparison.OrdinalIgnoreCase));
        return Math.Round((femaleCount * 100.0) / Students.Count, 2);
    }

    public List<Student> FilterStudents(string genderFilter, bool useDateRange, DateTime fromDate, DateTime toDate)
    {
        IEnumerable<Student> query = Students;
        if (genderFilter != "All")
            query = query.Where(s => s.Gender.Equals(genderFilter, StringComparison.OrdinalIgnoreCase));
        if (useDateRange)
            query = query.Where(s => s.BirthDate.Date >= fromDate.Date && s.BirthDate.Date <= toDate.Date);
        return query.OrderBy(s => s.Id).ToList();
    }

    // ---------------- FILE I/O (SAVE & LOAD) ----------------

    public void SaveAll()
    {
        SaveLines(studentsFile, Students.Select(s => s.ToFileLine()));
        SaveLines(coursesFile, Courses.Select(c => c.ToFileLine()));
        SaveLines(subjectsFile, Subjects.Select(sub => sub.ToFileLine()));
        SaveLines(scoresFile, Scores.Select(sc => sc.ToFileLine()));
    }

    public void LoadAll()
    {
        if (!File.Exists(studentsFile) && !File.Exists(coursesFile) && !File.Exists(subjectsFile))
        {
            LoadSampleData();
            SaveAll();
            return;
        }

        Students.Clear();
        foreach (string line in ReadLines(studentsFile))
        {
            try { Students.Add(Student.FromFileLine(line)); } catch { }
        }

        Courses.Clear();
        foreach (string line in ReadLines(coursesFile))
        {
            try { Courses.Add(Course.FromFileLine(line)); } catch { }
        }

        Subjects.Clear();
        foreach (string line in ReadLines(subjectsFile))
        {
            try { Subjects.Add(Subject.FromFileLine(line)); } catch { }
        }

        Scores.Clear();
        foreach (string line in ReadLines(scoresFile))
        {
            try { Scores.Add(Score.FromFileLine(line)); } catch { }
        }
    }

    private void SaveLines(string path, IEnumerable<string> lines)
    {
        StreamWriter? writer = null;
        try
        {
            writer = new StreamWriter(path);
            foreach (string line in lines)
                writer.WriteLine(line);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error saving to {path}: {ex.Message}");
        }
        finally
        {
            if (writer != null) writer.Close();
        }
    }

    private List<string> ReadLines(string path)
    {
        List<string> result = new List<string>();
        if (!File.Exists(path)) return result;

        StreamReader? reader = null;
        try
        {
            reader = new StreamReader(path);
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    result.Add(line);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error loading from {path}: {ex.Message}");
        }
        finally
        {
            if (reader != null) reader.Close();
        }
        return result;
    }

    // Seeds 11 sample Students with varied Pass/Fail outcomes, 10 Courses, all Subjects, and full marksheet Scores
    private void LoadSampleData()
    {
        Students.Clear();
        Courses.Clear();
        Subjects.Clear();
        Scores.Clear();

        // Existing 4 students (Ashish Nainwal untouched)
        Students.Add(new Student(2414016, "2410305017", "Ashish", "Nainwal", "BCA", new DateTime(2005, 4, 12), "Male", "9876543210", "Haldwani, Uttarakhand"));
        Students.Add(new Student(2414017, "2410305001", "Abhishek", "Singh", "BCA", new DateTime(2005, 8, 22), "Male", "9876501234", "Nainital, Uttarakhand"));
        Students.Add(new Student(2414018, "2410305002", "Priya", "Joshi", "MCA", new DateTime(2005, 11, 5), "Female", "9812345678", "Almora, Uttarakhand"));
        Students.Add(new Student(2414019, "2410305003", "Aman", "Bhandari", "B.Com", new DateTime(2004, 12, 19), "Male", "9898765432", "Dehradun, Uttarakhand"));

        // 7 new students for realistic Pass/Fail variety
        Students.Add(new Student(2414020, "2410305004", "Neha", "Rawat", "BCA", new DateTime(2005, 2, 14), "Female", "9756123401", "Rudrapur, Uttarakhand"));
        Students.Add(new Student(2414021, "2410305005", "Rohit", "Bisht", "BBA", new DateTime(2004, 9, 30), "Male", "9837451209", "Kashipur, Uttarakhand"));
        Students.Add(new Student(2414022, "2410305006", "Karan", "Verma", "BCA", new DateTime(2005, 6, 8), "Male", "9917234560", "Haridwar, Uttarakhand"));
        Students.Add(new Student(2414023, "2410305007", "Sneha", "Pant", "BCA", new DateTime(2005, 1, 25), "Female", "9760889912", "Pithoragarh, Uttarakhand"));
        Students.Add(new Student(2414024, "2410305008", "Vikram", "Negi", "B.Tech", new DateTime(2004, 7, 17), "Male", "9412056789", "Rishikesh, Uttarakhand"));
        Students.Add(new Student(2414025, "2410305009", "Pooja", "Mehra", "B.Com", new DateTime(2005, 3, 3), "Female", "9897112233", "Ranikhet, Uttarakhand"));
        Students.Add(new Student(2414026, "2410305010", "Deepak", "Gusain", "BCA", new DateTime(2004, 10, 11), "Male", "9634556677", "Kotdwar, Uttarakhand"));

        // 10 Degree Courses (Name is unique identifier)
        Courses.Add(new Course("BCA", 3, "Bachelor of Computer Applications"));
        Courses.Add(new Course("MCA", 2, "Master of Computer Applications"));
        Courses.Add(new Course("B.Tech", 4, "Bachelor of Technology"));
        Courses.Add(new Course("M.Tech", 2, "Master of Technology"));
        Courses.Add(new Course("BBA", 3, "Bachelor of Business Administration"));
        Courses.Add(new Course("MBA", 2, "Master of Business Administration"));
        Courses.Add(new Course("B.Com", 3, "Bachelor of Commerce"));
        Courses.Add(new Course("B.Com Honours (BCH)", 3, "Bachelor of Commerce (Honours)"));
        Courses.Add(new Course("M.Com", 2, "Master of Commerce"));
        Courses.Add(new Course("Others", 0, "Other Programmes (CA, BHMCT/BHM, B.Sc, B.Pharma, B.Ed)"));

        // BCA (Exact 8 Sem-I Marksheet Subjects + Remaining BCA Subjects)
        Subjects.Add(new Subject("BCAT101", "BCA", "Fundamental of Computers", "Theory", 4, "BCA Sem-I Core"));
        Subjects.Add(new Subject("BCAT102", "BCA", "Programming in 'C'", "Theory", 4, "BCA Sem-I Core"));
        Subjects.Add(new Subject("ASHA106", "BCA", "English Communication", "Theory", 2, "BCA Sem-I Ability Enhancement"));
        Subjects.Add(new Subject("ASHT109", "BCA", "Applied Mathematics", "Theory", 4, "BCA Sem-I Core"));
        Subjects.Add(new Subject("BCAS103", "BCA", "Web Technology -I", "Theory", 3, "BCA Sem-I Skill"));
        Subjects.Add(new Subject("BCAP101", "BCA", "MS Office Lab", "Practical", 1, "BCA Sem-I Lab"));
        Subjects.Add(new Subject("BCAP102", "BCA", "C Programming Lab", "Practical", 1, "BCA Sem-I Lab"));
        Subjects.Add(new Subject("BCAS104", "BCA", "Web Technology -I LAB", "Practical", 1, "BCA Sem-I Skill Lab"));
        Subjects.Add(new Subject("BCAT103", "BCA", "C++", "Theory", 4, "BCA Core Subject"));
        Subjects.Add(new Subject("BCAT104", "BCA", "Java", "Theory", 4, "BCA Core Subject"));
        Subjects.Add(new Subject("BCAT105", "BCA", "Python", "Theory", 4, "BCA Core Subject"));
        Subjects.Add(new Subject("BCAT106", "BCA", "Data Structures & Algorithms", "Theory", 4, "BCA Core Subject"));
        Subjects.Add(new Subject("BCAT107", "BCA", "DBMS", "Theory", 4, "BCA Core Subject"));
        Subjects.Add(new Subject("BCAT108", "BCA", "Operating Systems", "Theory", 3, "BCA Core Subject"));
        Subjects.Add(new Subject("BCAT109", "BCA", "Computer Networks", "Theory", 3, "BCA Core Subject"));
        Subjects.Add(new Subject("BCAT110", "BCA", "Software Engineering", "Theory", 3, "BCA Core Subject"));

        // MCA
        Subjects.Add(new Subject("MCAT101", "MCA", "Advanced Java/Python", "Theory", 4, "MCA Core Subject"));
        Subjects.Add(new Subject("MCAT102", "MCA", "Full-Stack Web Technologies", "Theory", 4, "MCA Core Subject"));
        Subjects.Add(new Subject("MCAT103", "MCA", "Data Warehousing & Mining", "Theory", 3, "MCA Core Subject"));
        Subjects.Add(new Subject("MCAT104", "MCA", "AI", "Theory", 4, "MCA Core Subject"));
        Subjects.Add(new Subject("MCAT105", "MCA", "Cloud Computing", "Theory", 3, "MCA Core Subject"));
        Subjects.Add(new Subject("MCAT106", "MCA", "Cybersecurity", "Theory", 3, "MCA Core Subject"));
        Subjects.Add(new Subject("MCAT107", "MCA", "Software Engineering", "Theory", 3, "MCA Core Subject"));

        // B.Tech
        Subjects.Add(new Subject("BTECHT101", "B.Tech", "Engineering Mathematics", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT102", "B.Tech", "Engineering Physics", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT103", "B.Tech", "Engineering Chemistry", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT104", "B.Tech", "Programming in C", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT105", "B.Tech", "Object-Oriented Programming (C++)", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT106", "B.Tech", "Java Programming", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT107", "B.Tech", "Python Programming", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT108", "B.Tech", "Data Structures", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT109", "B.Tech", "Database Management Systems", "Theory", 4, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT110", "B.Tech", "Operating Systems", "Theory", 3, "B.Tech Core Subject"));
        Subjects.Add(new Subject("BTECHT111", "B.Tech", "Computer Networks", "Theory", 3, "B.Tech Core Subject"));

        // M.Tech
        Subjects.Add(new Subject("MTECHT101", "M.Tech", "Advanced Algorithms", "Theory", 4, "M.Tech Core Subject"));
        Subjects.Add(new Subject("MTECHT102", "M.Tech", "Machine Learning & AI", "Theory", 4, "M.Tech Core Subject"));
        Subjects.Add(new Subject("MTECHT103", "M.Tech", "Distributed Systems", "Theory", 3, "M.Tech Core Subject"));
        Subjects.Add(new Subject("MTECHT104", "M.Tech", "Big Data Analytics", "Theory", 4, "M.Tech Core Subject"));
        Subjects.Add(new Subject("MTECHT105", "M.Tech", "Cloud Computing", "Theory", 3, "M.Tech Core Subject"));
        Subjects.Add(new Subject("MTECHT106", "M.Tech", "Research Methodology", "Theory", 3, "M.Tech Core Subject"));
        Subjects.Add(new Subject("MTECHP101", "M.Tech", "Thesis/Dissertation", "Practical", 4, "M.Tech Research Thesis"));

        // BBA
        Subjects.Add(new Subject("BBAT101", "BBA", "Principles of Management", "Theory", 3, "BBA Core Subject"));
        Subjects.Add(new Subject("BBAT102", "BBA", "Business Economics", "Theory", 3, "BBA Core Subject"));
        Subjects.Add(new Subject("BBAT103", "BBA", "Financial Accounting", "Theory", 4, "BBA Core Subject"));
        Subjects.Add(new Subject("BBAT104", "BBA", "Marketing Management", "Theory", 3, "BBA Core Subject"));
        Subjects.Add(new Subject("BBAT105", "BBA", "HRM", "Theory", 3, "BBA Core Subject"));
        Subjects.Add(new Subject("BBAT106", "BBA", "Business Law", "Theory", 3, "BBA Core Subject"));
        Subjects.Add(new Subject("BBAT107", "BBA", "Organizational Behaviour", "Theory", 3, "BBA Core Subject"));

        // MBA
        Subjects.Add(new Subject("MBAT101", "MBA", "Managerial Economics", "Theory", 3, "MBA Core Subject"));
        Subjects.Add(new Subject("MBAT102", "MBA", "Corporate Finance", "Theory", 4, "MBA Core Subject"));
        Subjects.Add(new Subject("MBAT103", "MBA", "Strategic Management", "Theory", 4, "MBA Core Subject"));
        Subjects.Add(new Subject("MBAT104", "MBA", "Operations Management", "Theory", 3, "MBA Core Subject"));
        Subjects.Add(new Subject("MBAT105", "MBA", "Business Analytics", "Theory", 4, "MBA Core Subject"));
        Subjects.Add(new Subject("MBAT106", "MBA", "Research Methodology", "Theory", 3, "MBA Core Subject"));
        Subjects.Add(new Subject("MBAT107", "MBA", "Specializations (Finance, Marketing, HR, IT)", "Theory", 4, "MBA Specialization"));

        // B.Com
        Subjects.Add(new Subject("BCOMT101", "B.Com", "Financial Accounting", "Theory", 4, "B.Com Core Subject"));
        Subjects.Add(new Subject("BCOMT102", "B.Com", "Corporate Law", "Theory", 3, "B.Com Core Subject"));
        Subjects.Add(new Subject("BCOMT103", "B.Com", "Income Tax Law & Practice", "Theory", 4, "B.Com Core Subject"));
        Subjects.Add(new Subject("BCOMT104", "B.Com", "Cost Accounting", "Theory", 4, "B.Com Core Subject"));
        Subjects.Add(new Subject("BCOMT105", "B.Com", "Auditing", "Theory", 3, "B.Com Core Subject"));
        Subjects.Add(new Subject("BCOMT106", "B.Com", "Business Statistics", "Theory", 3, "B.Com Core Subject"));
        Subjects.Add(new Subject("BCOMT107", "B.Com", "Micro & Macro Economics", "Theory", 3, "B.Com Core Subject"));

        // B.Com Honours (BCH)
        Subjects.Add(new Subject("BCHT101", "B.Com Honours (BCH)", "Advanced Financial Accounting", "Theory", 4, "BCH Core Subject"));
        Subjects.Add(new Subject("BCHT102", "B.Com Honours (BCH)", "Corporate Accounting", "Theory", 4, "BCH Core Subject"));
        Subjects.Add(new Subject("BCHT103", "B.Com Honours (BCH)", "Income Tax & GST", "Theory", 4, "BCH Core Subject"));
        Subjects.Add(new Subject("BCHT104", "B.Com Honours (BCH)", "Auditing & Corporate Governance", "Theory", 3, "BCH Core Subject"));
        Subjects.Add(new Subject("BCHT105", "B.Com Honours (BCH)", "Financial Management", "Theory", 4, "BCH Core Subject"));
        Subjects.Add(new Subject("BCHT106", "B.Com Honours (BCH)", "Cost & Management Accounting", "Theory", 4, "BCH Core Subject"));
        Subjects.Add(new Subject("BCHT107", "B.Com Honours (BCH)", "Business Maths & Statistics", "Theory", 3, "BCH Core Subject"));
        Subjects.Add(new Subject("BCHT108", "B.Com Honours (BCH)", "Economics", "Theory", 3, "BCH Core Subject"));

        // M.Com
        Subjects.Add(new Subject("MCOMT101", "M.Com", "Advanced Financial Accounting", "Theory", 4, "M.Com Core Subject"));
        Subjects.Add(new Subject("MCOMT102", "M.Com", "Corporate Tax Planning", "Theory", 4, "M.Com Core Subject"));
        Subjects.Add(new Subject("MCOMT103", "M.Com", "International Business", "Theory", 3, "M.Com Core Subject"));
        Subjects.Add(new Subject("MCOMT104", "M.Com", "Security Analysis & Portfolio Management", "Theory", 4, "M.Com Core Subject"));
        Subjects.Add(new Subject("MCOMT105", "M.Com", "Statistical Analysis", "Theory", 3, "M.Com Core Subject"));
        Subjects.Add(new Subject("MCOMT106", "M.Com", "Business Research", "Theory", 3, "M.Com Core Subject"));

        // Others (32 subjects across CA, BHMCT/BHM, B.Sc, B.Pharma, B.Ed)
        Subjects.Add(new Subject("CAFT101", "Others", "CA Foundation - Accounting", "Theory", 4, "CA - Foundation"));
        Subjects.Add(new Subject("CAFT102", "Others", "CA Foundation - Business Laws", "Theory", 3, "CA - Foundation"));
        Subjects.Add(new Subject("CAFT103", "Others", "CA Foundation - Quantitative Aptitude", "Theory", 4, "CA - Foundation"));
        Subjects.Add(new Subject("CAFT104", "Others", "CA Foundation - Business Economics", "Theory", 3, "CA - Foundation"));

        Subjects.Add(new Subject("CAIT101", "Others", "CA Intermediate - Advanced Accounting", "Theory", 4, "CA - Intermediate"));
        Subjects.Add(new Subject("CAIT102", "Others", "CA Intermediate - Corporate & Other Laws", "Theory", 4, "CA - Intermediate"));
        Subjects.Add(new Subject("CAIT103", "Others", "CA Intermediate - Taxation (Direct & GST)", "Theory", 4, "CA - Intermediate"));
        Subjects.Add(new Subject("CAIT104", "Others", "CA Intermediate - Cost & Management Accounting", "Theory", 4, "CA - Intermediate"));
        Subjects.Add(new Subject("CAIT105", "Others", "CA Intermediate - Auditing & Ethics", "Theory", 3, "CA - Intermediate"));
        Subjects.Add(new Subject("CAIT106", "Others", "CA Intermediate - Financial Management", "Theory", 4, "CA - Intermediate"));

        Subjects.Add(new Subject("CAFLT101", "Others", "CA Final - Financial Reporting", "Theory", 4, "CA - Final"));
        Subjects.Add(new Subject("CAFLT102", "Others", "CA Final - Advanced Financial Management", "Theory", 4, "CA - Final"));
        Subjects.Add(new Subject("CAFLT103", "Others", "CA Final - Advanced Auditing", "Theory", 4, "CA - Final"));
        Subjects.Add(new Subject("CAFLT104", "Others", "CA Final - Direct & Indirect Tax Laws", "Theory", 4, "CA - Final"));

        Subjects.Add(new Subject("BHMT101", "Others", "BHMCT/BHM - Food Production", "Theory", 4, "BHMCT / BHM (Hotel Management)"));
        Subjects.Add(new Subject("BHMT102", "Others", "BHMCT/BHM - Food & Beverage Service", "Theory", 4, "BHMCT / BHM (Hotel Management)"));
        Subjects.Add(new Subject("BHMT103", "Others", "BHMCT/BHM - Front Office Operations", "Theory", 3, "BHMCT / BHM (Hotel Management)"));
        Subjects.Add(new Subject("BHMT104", "Others", "BHMCT/BHM - Housekeeping Management", "Theory", 3, "BHMCT / BHM (Hotel Management)"));
        Subjects.Add(new Subject("BHMT105", "Others", "BHMCT/BHM - Hospitality Law", "Theory", 2, "BHMCT / BHM (Hotel Management)"));
        Subjects.Add(new Subject("BHMT106", "Others", "BHMCT/BHM - Tourism & Event Management", "Theory", 3, "BHMCT / BHM (Hotel Management)"));

        Subjects.Add(new Subject("BSCT101", "Others", "B.Sc - Core Science Subjects (Physics, Chemistry, Mathematics, Biotechnology, Computer Science, etc.)", "Theory", 4, "B.Sc (Bachelor of Science)"));
        Subjects.Add(new Subject("BSCP101", "Others", "B.Sc - Lab Practicals", "Practical", 2, "B.Sc (Bachelor of Science)"));
        Subjects.Add(new Subject("BSCT102", "Others", "B.Sc - Statistics/Research Basics", "Theory", 3, "B.Sc (Bachelor of Science)"));

        Subjects.Add(new Subject("BPHAT101", "Others", "B.Pharma - Pharmaceutics", "Theory", 4, "B.Pharma / Pharmacy"));
        Subjects.Add(new Subject("BPHAT102", "Others", "B.Pharma - Pharmacology", "Theory", 4, "B.Pharma / Pharmacy"));
        Subjects.Add(new Subject("BPHAT103", "Others", "B.Pharma - Pharmaceutical Chemistry", "Theory", 4, "B.Pharma / Pharmacy"));
        Subjects.Add(new Subject("BPHAT104", "Others", "B.Pharma - Pharmacognosy", "Theory", 3, "B.Pharma / Pharmacy"));
        Subjects.Add(new Subject("BPHAT105", "Others", "B.Pharma - Jurisprudence", "Theory", 3, "B.Pharma / Pharmacy"));

        Subjects.Add(new Subject("BEDT101", "Others", "B.Ed - Child Development & Pedagogy", "Theory", 4, "B.Ed / Education"));
        Subjects.Add(new Subject("BEDT102", "Others", "B.Ed - Educational Psychology", "Theory", 4, "B.Ed / Education"));
        Subjects.Add(new Subject("BEDT103", "Others", "B.Ed - Teaching Methodology", "Theory", 3, "B.Ed / Education"));
        Subjects.Add(new Subject("BEDP101", "Others", "B.Ed - School Internship", "Practical", 4, "B.Ed / Education"));

        // Exact 8 BCA Sem-I Marksheet Scores for 2410305017 (Ashish Nainwal)
        Scores.Add(new Score("2410305017", 2414016, "BCA", "BCAT101", 45, 28, "BCA Sem-I"));
        Scores.Add(new Score("2410305017", 2414016, "BCA", "BCAT102", 49, 24, "BCA Sem-I"));
        Scores.Add(new Score("2410305017", 2414016, "BCA", "ASHA106", 43, 27, "BCA Sem-I"));
        Scores.Add(new Score("2410305017", 2414016, "BCA", "ASHT109", 33, 27, "BCA Sem-I"));
        Scores.Add(new Score("2410305017", 2414016, "BCA", "BCAS103", 53, 28, "BCA Sem-I"));
        Scores.Add(new Score("2410305017", 2414016, "BCA", "BCAP101", 35, 37, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305017", 2414016, "BCA", "BCAP102", 42, 34, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305017", 2414016, "BCA", "BCAS104", 46, 47, "BCA Sem-I Lab"));

        // Sample scores for 2410305001 (Abhishek Singh - all 8 Sem-I BCA subjects)
        Scores.Add(new Score("2410305001", 2414017, "BCA", "BCAT101", 52, 26, "BCA Sem-I"));
        Scores.Add(new Score("2410305001", 2414017, "BCA", "BCAT102", 48, 25, "BCA Sem-I"));
        Scores.Add(new Score("2410305001", 2414017, "BCA", "ASHA106", 44, 24, "BCA Sem-I"));
        Scores.Add(new Score("2410305001", 2414017, "BCA", "ASHT109", 40, 23, "BCA Sem-I"));
        Scores.Add(new Score("2410305001", 2414017, "BCA", "BCAS103", 50, 25, "BCA Sem-I"));
        Scores.Add(new Score("2410305001", 2414017, "BCA", "BCAP101", 38, 38, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305001", 2414017, "BCA", "BCAP102", 40, 39, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305001", 2414017, "BCA", "BCAS104", 42, 40, "BCA Sem-I Lab"));

        // Sample scores for 2410305002 (Priya Joshi - ALL 7 MCA subjects)
        Scores.Add(new Score("2410305002", 2414018, "MCA", "MCAT101", 55, 25, "MCA Core"));
        Scores.Add(new Score("2410305002", 2414018, "MCA", "MCAT102", 58, 26, "MCA Core"));
        Scores.Add(new Score("2410305002", 2414018, "MCA", "MCAT103", 50, 24, "MCA Core"));
        Scores.Add(new Score("2410305002", 2414018, "MCA", "MCAT104", 60, 27, "MCA Core"));
        Scores.Add(new Score("2410305002", 2414018, "MCA", "MCAT105", 52, 25, "MCA Core"));
        Scores.Add(new Score("2410305002", 2414018, "MCA", "MCAT106", 54, 24, "MCA Core"));
        Scores.Add(new Score("2410305002", 2414018, "MCA", "MCAT107", 51, 25, "MCA Core"));

        // Sample scores for 2410305003 (Aman Bhandari - ALL 7 B.Com subjects - All Clear)
        Scores.Add(new Score("2410305003", 2414019, "B.Com", "BCOMT101", 48, 24, "B.Com Core"));
        Scores.Add(new Score("2410305003", 2414019, "B.Com", "BCOMT102", 45, 22, "B.Com Core"));
        Scores.Add(new Score("2410305003", 2414019, "B.Com", "BCOMT103", 50, 25, "B.Com Core"));
        Scores.Add(new Score("2410305003", 2414019, "B.Com", "BCOMT104", 46, 23, "B.Com Core"));
        Scores.Add(new Score("2410305003", 2414019, "B.Com", "BCOMT105", 44, 24, "B.Com Core"));
        Scores.Add(new Score("2410305003", 2414019, "B.Com", "BCOMT106", 49, 25, "B.Com Core"));
        Scores.Add(new Score("2410305003", 2414019, "B.Com", "BCOMT107", 47, 23, "B.Com Core"));

        // 2410305004 (Neha Rawat - BCA Sem-I - All Clear, High CGPA)
        Scores.Add(new Score("2410305004", 2414020, "BCA", "BCAT101", 62, 28, "BCA Sem-I"));
        Scores.Add(new Score("2410305004", 2414020, "BCA", "BCAT102", 64, 29, "BCA Sem-I"));
        Scores.Add(new Score("2410305004", 2414020, "BCA", "ASHA106", 60, 27, "BCA Sem-I"));
        Scores.Add(new Score("2410305004", 2414020, "BCA", "ASHT109", 61, 28, "BCA Sem-I"));
        Scores.Add(new Score("2410305004", 2414020, "BCA", "BCAS103", 65, 29, "BCA Sem-I"));
        Scores.Add(new Score("2410305004", 2414020, "BCA", "BCAP101", 46, 47, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305004", 2414020, "BCA", "BCAP102", 47, 46, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305004", 2414020, "BCA", "BCAS104", 48, 47, "BCA Sem-I Lab"));

        // 2410305005 (Rohit Bisht - BBA - All Clear, Good CGPA)
        Scores.Add(new Score("2410305005", 2414021, "BBA", "BBAT101", 52, 25, "BBA Core"));
        Scores.Add(new Score("2410305005", 2414021, "BBA", "BBAT102", 49, 24, "BBA Core"));
        Scores.Add(new Score("2410305005", 2414021, "BBA", "BBAT103", 54, 26, "BBA Core"));
        Scores.Add(new Score("2410305005", 2414021, "BBA", "BBAT104", 51, 24, "BBA Core"));
        Scores.Add(new Score("2410305005", 2414021, "BBA", "BBAT105", 50, 23, "BBA Core"));
        Scores.Add(new Score("2410305005", 2414021, "BBA", "BBAT106", 48, 25, "BBA Core"));
        Scores.Add(new Score("2410305005", 2414021, "BBA", "BBAT107", 53, 25, "BBA Core"));

        // 2410305006 (Karan Verma - BCA Sem-I - Fail in 1 Theory subject: ASHT109)
        Scores.Add(new Score("2410305006", 2414022, "BCA", "BCAT101", 40, 22, "BCA Sem-I"));
        Scores.Add(new Score("2410305006", 2414022, "BCA", "BCAT102", 38, 20, "BCA Sem-I"));
        Scores.Add(new Score("2410305006", 2414022, "BCA", "ASHA106", 41, 21, "BCA Sem-I"));
        Scores.Add(new Score("2410305006", 2414022, "BCA", "ASHT109", 18, 15, "BCA Sem-I - Back"));
        Scores.Add(new Score("2410305006", 2414022, "BCA", "BCAS103", 44, 22, "BCA Sem-I"));
        Scores.Add(new Score("2410305006", 2414022, "BCA", "BCAP101", 34, 32, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305006", 2414022, "BCA", "BCAP102", 32, 30, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305006", 2414022, "BCA", "BCAS104", 36, 35, "BCA Sem-I Lab"));

        // 2410305007 (Sneha Pant - BCA Sem-I - Fail in 2 subjects: 1 Theory BCAT102 + 1 Practical BCAP102)
        Scores.Add(new Score("2410305007", 2414023, "BCA", "BCAT101", 42, 23, "BCA Sem-I"));
        Scores.Add(new Score("2410305007", 2414023, "BCA", "BCAT102", 20, 14, "BCA Sem-I - Back"));
        Scores.Add(new Score("2410305007", 2414023, "BCA", "ASHA106", 46, 24, "BCA Sem-I"));
        Scores.Add(new Score("2410305007", 2414023, "BCA", "ASHT109", 36, 21, "BCA Sem-I"));
        Scores.Add(new Score("2410305007", 2414023, "BCA", "BCAS103", 45, 22, "BCA Sem-I"));
        Scores.Add(new Score("2410305007", 2414023, "BCA", "BCAP101", 35, 34, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305007", 2414023, "BCA", "BCAP102", 16, 18, "BCA Sem-I Lab - Back"));
        Scores.Add(new Score("2410305007", 2414023, "BCA", "BCAS104", 34, 33, "BCA Sem-I Lab"));

        // 2410305008 (Vikram Negi - B.Tech - Fail in 3 subjects: BTECHT101, BTECHT108, BTECHT111)
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT101", 18, 14, "B.Tech - Back"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT102", 38, 22, "B.Tech Core"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT103", 40, 21, "B.Tech Core"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT104", 42, 21, "B.Tech Core"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT105", 41, 20, "B.Tech Core"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT106", 39, 21, "B.Tech Core"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT107", 44, 22, "B.Tech Core"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT108", 20, 15, "B.Tech - Back"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT109", 42, 20, "B.Tech Core"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT110", 35, 19, "B.Tech Core"));
        Scores.Add(new Score("2410305008", 2414024, "B.Tech", "BTECHT111", 22, 14, "B.Tech - Back"));

        // 2410305009 (Pooja Mehra - B.Com - Fail in 4 subjects: BCOMT101, BCOMT103, BCOMT104, BCOMT106)
        Scores.Add(new Score("2410305009", 2414025, "B.Com", "BCOMT101", 20, 14, "B.Com - Back"));
        Scores.Add(new Score("2410305009", 2414025, "B.Com", "BCOMT102", 36, 20, "B.Com Core"));
        Scores.Add(new Score("2410305009", 2414025, "B.Com", "BCOMT103", 16, 13, "B.Com - Back"));
        Scores.Add(new Score("2410305009", 2414025, "B.Com", "BCOMT104", 21, 15, "B.Com - Back"));
        Scores.Add(new Score("2410305009", 2414025, "B.Com", "BCOMT105", 34, 19, "B.Com Core"));
        Scores.Add(new Score("2410305009", 2414025, "B.Com", "BCOMT106", 17, 14, "B.Com - Back"));
        Scores.Add(new Score("2410305009", 2414025, "B.Com", "BCOMT107", 35, 20, "B.Com Core"));

        // 2410305010 (Deepak Gusain - BCA Sem-I - Fail in ALL 5 Theory subjects, ALL 3 Practicals Pass)
        Scores.Add(new Score("2410305010", 2414026, "BCA", "BCAT101", 22, 12, "BCA Sem-I - Back"));
        Scores.Add(new Score("2410305010", 2414026, "BCA", "BCAT102", 18, 10, "BCA Sem-I - Back"));
        Scores.Add(new Score("2410305010", 2414026, "BCA", "ASHA106", 21, 14, "BCA Sem-I - Back"));
        Scores.Add(new Score("2410305010", 2414026, "BCA", "ASHT109", 15, 11, "BCA Sem-I - Back"));
        Scores.Add(new Score("2410305010", 2414026, "BCA", "BCAS103", 19, 13, "BCA Sem-I - Back"));
        Scores.Add(new Score("2410305010", 2414026, "BCA", "BCAP101", 32, 30, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305010", 2414026, "BCA", "BCAP102", 28, 29, "BCA Sem-I Lab"));
        Scores.Add(new Score("2410305010", 2414026, "BCA", "BCAS104", 30, 34, "BCA Sem-I Lab"));
    }
}
