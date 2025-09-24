using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class Student
    {
        public static int TotalStudents { get; set; } = 0;
        int StudentID { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        DateTime? DateOfBirth { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public Student()
        {
            TotalStudents++;
            StudentID = 0;
            FirstName = "John";
            LastName = "Doe";
            DateOfBirth = null;
        }
        public Student(int studentID, string firstName, string lastName, DateTime? dateOfBirth)
        {
            TotalStudents++;
            StudentID = studentID;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
        }
        public void DisplayStudent()
        {
            Console.WriteLine($"Student ID: {StudentID}");
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"Date of Birth: {(DateOfBirth.HasValue ? DateOfBirth.Value.ToShortDateString() : "N/A")}");
            Console.WriteLine($"Enrollment Date: {EnrollmentDate.ToShortDateString()}");
        }
    }
}
