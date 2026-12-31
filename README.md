# Student Management System (C# WinForms)

A desktop-based **Student Record Management System** built with **C# and Windows Forms (.NET)**. It provides an intuitive interface for managing student profiles, courses, subjects, and exam scores, complete with SGPA/CGPA calculation and automated PDF marksheet generation.

![Platform](https://img.shields.io/badge/Platform-Windows-blue?logo=windows)
![Language](https://img.shields.io/badge/Language-C%23-purple?logo=csharp)
![Framework](https://img.shields.io/badge/Framework-.NET%20WinForms-512BD4?logo=dotnet)
![Storage](https://img.shields.io/badge/Storage-Flat--File%20(.txt)-lightgrey)

---

## Features

- **User Authentication:** Dedicated login screen (`LoginForm`) to protect access to student records.
- **Full CRUD Management:** Add, view, update, and delete records for students, courses, subjects, and marks.
- **Profile Photo Support:** Store and display student profile images via the `ProfilePhotos/` directory.
- **SGPA / CGPA Calculation:** Automatically computes semester and cumulative grade point averages from recorded scores.
- **PDF Marksheet Export:** Generate and export clean, printable student marksheets using `MarksheetPdfExporter`.
- **Custom Validation & Error Handling:** Uses `InvalidRecordException` to catch malformed or duplicate entries gracefully.
- **Lightweight Local Persistence:** Zero database setup required—all records are persisted in structured `.txt` files (`students.txt`, `courses.txt`, `subjects.txt`, `scores.txt`).

---

## Project Structure

```text
Student-Management-System/
├── Assets/                                # UI assets and icons
├── ProfilePhotos/                         # Stored student profile pictures
├── Program.cs                             # Application entry point
├── LoginForm.cs                           # Authentication screen
├── MainForm.cs                            # Main dashboard & CRUD interface
├── Models.cs                              # Data models (Student, Course, Subject, Score)
├── DataManager.cs                         # File I/O and record management logic
├── MarksheetPdfExporter.cs                # PDF marksheet generation engine
├── InvalidRecordException.cs              # Custom exception for data validation
├── Student Record Management System.csproj # Project configuration file
├── courses.txt                            # Course records store
├── subjects.txt                           # Subject records store
├── students.txt                           # Student records store
└── scores.txt                             # Exam scores & marks store
```

---

## Prerequisites

- **Operating System:** Windows 10 or later.
- **IDE / SDK:** [Visual Studio 2022](https://visualstudio.microsoft.com/) (with **.NET desktop development** workload installed) or the .NET SDK matching `Student Record Management System.csproj`
