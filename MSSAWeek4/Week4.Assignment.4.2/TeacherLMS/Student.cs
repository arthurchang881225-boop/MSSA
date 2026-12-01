using System.ComponentModel;

namespace TeacherLMS;

public class Student
{
    // [DisplayName] sets the grid's column header text
    [DisplayName("Student ID")]
    public required int StudentId { get; init; }   // init = can't change after creation

    [DisplayName("Student name")]
    public required string Name { get; set; }

    [DisplayName("GPA")]
    public required decimal Gpa { get; set; }

    public override string ToString() =>
        $"""
        Student ID: {StudentId}
        Name:       {Name}
        GPA:        {Gpa:0.00}
        """;
}