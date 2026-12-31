namespace Student_Record_Management_System;

// Custom user-defined exception class for validation errors (duplicate ID, invalid score, etc.).
// Inherits from the built-in System.Exception class.
public class InvalidRecordException : Exception
{
    // Default constructor: passes a general message to the base Exception class
    public InvalidRecordException() : base("Invalid record details provided.")
    {
    }

    // Parameterized constructor: passes a custom error message to the base Exception class
    public InvalidRecordException(string message) : base(message)
    {
    }
}
