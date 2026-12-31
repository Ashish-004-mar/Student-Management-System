namespace Student_Record_Management_System;

// Helper class for CBCS 10-point Grade, GradePoint, and Percentage calculations (Amrapali University).
public static class GradeCalculator
{
    public static int GetGradePoint(double totalMarks)
    {
        if (totalMarks >= 90) return 10;
        if (totalMarks >= 80) return 9;
        if (totalMarks >= 70) return 8;
        if (totalMarks >= 60) return 7;
        if (totalMarks >= 50) return 6;
        if (totalMarks >= 45) return 5;
        if (totalMarks >= 40) return 4;
        return 0;
    }

    public static string GetLetterGrade(double totalMarks)
    {
        if (totalMarks >= 90) return "O";
        if (totalMarks >= 80) return "A+";
        if (totalMarks >= 70) return "A";
        if (totalMarks >= 60) return "B+";
        if (totalMarks >= 50) return "B";
        if (totalMarks >= 45) return "C";
        if (totalMarks >= 40) return "P";
        return "F";
    }

    public static string GetOverallGrade(double cgpa)
    {
        if (cgpa >= 9.0) return "O";
        if (cgpa >= 8.0) return "A+";
        if (cgpa >= 7.0) return "A";
        if (cgpa >= 6.0) return "B+";
        if (cgpa >= 5.0) return "B";
        if (cgpa >= 4.5) return "C";
        if (cgpa >= 4.0) return "P";
        return "F";
    }
}

// Represents a Student record with UniversityRollNo and CourseName.
public class Student
{
    private int id;
    private string universityRollNo = "";
    private string firstName = "";
    private string lastName = "";
    private string courseName = "BCA";
    private DateTime birthDate = DateTime.Today.AddYears(-18);
    private string gender = "Male";
    private string phone = "";
    private string address = "";
    private string imagePath = "";

    public int Id { get { return id; } set { id = value; } }
    public string UniversityRollNo { get { return universityRollNo; } set { universityRollNo = value; } }
    public string FirstName { get { return firstName; } set { firstName = value; } }
    public string LastName { get { return lastName; } set { lastName = value; } }
    public string CourseName { get { return courseName; } set { courseName = value; } }
    public DateTime BirthDate { get { return birthDate; } set { birthDate = value; } }
    public string Gender { get { return gender; } set { gender = value; } }
    public string Phone { get { return phone; } set { phone = value; } }
    public string Address { get { return address; } set { address = value; } }
    public string ImagePath { get { return imagePath; } set { imagePath = value; } }

    public Student() { }

    public Student(int id, string universityRollNo, string firstName, string lastName, string courseName,
        DateTime birthDate, string gender, string phone, string address, string imagePath = "")
    {
        this.id = id;
        this.universityRollNo = universityRollNo;
        this.firstName = firstName;
        this.lastName = lastName;
        this.courseName = courseName;
        this.birthDate = birthDate;
        this.gender = gender;
        this.phone = phone;
        this.address = address;
        this.imagePath = imagePath;
    }

    public string ToFileLine()
    {
        string cleanAddress = address.Replace("|", " ").Replace("\r\n", ", ").Replace("\n", ", ");
        return $"{id}|{universityRollNo.Replace("|", " ")}|{firstName.Replace("|", " ")}|{lastName.Replace("|", " ")}|{courseName.Replace("|", " ")}|{birthDate:yyyy-MM-dd}|{gender}|{phone.Replace("|", " ")}|{cleanAddress}|{imagePath.Replace("|", " ")}";
    }

    public static Student FromFileLine(string line)
    {
        string[] parts = line.Split('|');
        return new Student(
            int.Parse(parts[0]),
            parts[1],
            parts[2],
            parts[3],
            parts[4],
            DateTime.Parse(parts[5]),
            parts[6],
            parts[7],
            parts[8],
            parts.Length > 9 ? parts[9] : ""
        );
    }
}

// Represents a Degree Course classified strictly by Name (no Course ID, no Hours).
public class Course
{
    private string name = "";
    private int durationYears = 3;
    private string description = "";

    public string Name { get { return name; } set { name = value; } }
    public int DurationYears { get { return durationYears; } set { durationYears = value; } }
    public string Description { get { return description; } set { description = value; } }

    public Course() { }

    public Course(string name, int durationYears, string description)
    {
        this.name = name;
        this.durationYears = durationYears;
        this.description = description;
    }

    public string ToFileLine()
    {
        string cleanDesc = description.Replace("|", " ").Replace("\r\n", ", ").Replace("\n", ", ");
        return $"{name.Replace("|", " ")}|{durationYears}|{cleanDesc}";
    }

    public static Course FromFileLine(string line)
    {
        string[] parts = line.Split('|');
        return new Course(parts[0], int.Parse(parts[1]), parts[2]);
    }
}

// Represents a Subject with string SubjectCode, Type (Theory/Practical), and Credits (1-4).
public class Subject
{
    private string subjectCode = "";
    private string courseName = "";
    private string name = "";
    private string type = "Theory";
    private int credits = 4;
    private string description = "";

    public string SubjectCode { get { return subjectCode; } set { subjectCode = value.ToUpper(); } }
    public string CourseName { get { return courseName; } set { courseName = value; } }
    public string Name { get { return name; } set { name = value; } }
    public string Type { get { return type; } set { type = value; } }
    public int Credits { get { return credits; } set { credits = value; } }
    public string Description { get { return description; } set { description = value; } }

    public int MaxExtMarks => type.Equals("Practical", StringComparison.OrdinalIgnoreCase) ? 50 : 70;
    public int MaxIntMarks => type.Equals("Practical", StringComparison.OrdinalIgnoreCase) ? 50 : 30;
    public int MaxTotalMarks => 100;

    public Subject() { }

    public Subject(string subjectCode, string courseName, string name, string type, int credits, string description)
    {
        this.subjectCode = subjectCode.ToUpper();
        this.courseName = courseName;
        this.name = name;
        this.type = type;
        this.credits = credits;
        this.description = description;
    }

    public string ToFileLine()
    {
        string cleanDesc = description.Replace("|", " ").Replace("\r\n", ", ").Replace("\n", ", ");
        return $"{subjectCode.Replace("|", " ")}|{courseName.Replace("|", " ")}|{name.Replace("|", " ")}|{type}|{credits}|{cleanDesc}";
    }

    public static Subject FromFileLine(string line)
    {
        string[] parts = line.Split('|');
        return new Subject(parts[0], parts[1], parts[2], parts[3], int.Parse(parts[4]), parts[5]);
    }
}

// Represents a student's marks in a single Subject (no ScoreId).
public class Score
{
    private string universityRollNo = "";
    private int studentId;
    private string courseName = "";
    private string subjectCode = "";
    private double extMarks;
    private double intMarks;
    private string description = "";

    public string UniversityRollNo { get { return universityRollNo; } set { universityRollNo = value; } }
    public int StudentId { get { return studentId; } set { studentId = value; } }
    public string CourseName { get { return courseName; } set { courseName = value; } }
    public string SubjectCode { get { return subjectCode; } set { subjectCode = value.ToUpper(); } }
    public double ExtMarks { get { return extMarks; } set { extMarks = value; } }
    public double IntMarks { get { return intMarks; } set { intMarks = value; } }
    public double TotalMarks => extMarks + intMarks;
    public int GradePoint => GradeCalculator.GetGradePoint(TotalMarks);
    public string Grade => GradeCalculator.GetLetterGrade(TotalMarks);
    public string Description { get { return description; } set { description = value; } }

    public Score() { }

    public Score(string universityRollNo, int studentId, string courseName, string subjectCode,
        double extMarks, double intMarks, string description)
    {
        this.universityRollNo = universityRollNo;
        this.studentId = studentId;
        this.courseName = courseName;
        this.subjectCode = subjectCode.ToUpper();
        this.extMarks = extMarks;
        this.intMarks = intMarks;
        this.description = description;
    }

    public string ToFileLine()
    {
        string cleanDesc = description.Replace("|", " ").Replace("\r\n", ", ").Replace("\n", ", ");
        return $"{universityRollNo.Replace("|", " ")}|{studentId}|{courseName.Replace("|", " ")}|{subjectCode.Replace("|", " ")}|{extMarks}|{intMarks}|{cleanDesc}";
    }

    public static Score FromFileLine(string line)
    {
        string[] parts = line.Split('|');
        return new Score(
            parts[0],
            int.Parse(parts[1]),
            parts[2],
            parts[3],
            double.Parse(parts[4]),
            double.Parse(parts[5]),
            parts[6]
        );
    }
}

// --- Display Row Helper Classes for DataGridView Tables ---

public class CourseRow
{
    public string Name { get; set; } = "";
    public string Duration { get; set; } = "";
    public int TotalSubjects { get; set; }
    public string Description { get; set; } = "";
}

public class SubjectRow
{
    public string SubjectCode { get; set; } = "";
    public string CourseName { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public string Type { get; set; } = "";
    public int Credits { get; set; }
    public string MaxMarks { get; set; } = "";
    public string Description { get; set; } = "";
}

public class StudentResultSummaryRow
{
    public string UniversityRollNo { get; set; } = "";
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public string Course { get; set; } = "";
    public double ObtainedMarks { get; set; }
    public int TotalMaxMarks { get; set; }
    public string CGPA { get; set; } = "";
    public string Percentage { get; set; } = "";
    public string Grade { get; set; } = "";
    public string Result { get; set; } = "";
}

public class StudentMarksheetRow
{
    public string Type { get; set; } = "";
    public string SubjectCode { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public int Credit { get; set; }
    public int MaxExt { get; set; }
    public int MaxInt { get; set; }
    public int MaxTotal { get; set; }
    public string ObtExt { get; set; } = "--";
    public string ObtInt { get; set; } = "--";
    public string ObtTotal { get; set; } = "--";
    public string GradePoint { get; set; } = "--";
    public string Grade { get; set; } = "Pending";
    public string CreditObt { get; set; } = "--";
}
