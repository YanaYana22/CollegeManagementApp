using System;

namespace CollegeManagementApp.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public int GroupID { get; set; }
        public string StudyForm { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public bool IsActive { get; set; }

        // Навигационные свойства
        public string FullName => $"{LastName} {FirstName} {MiddleName}";

        public string ShortName
        {
            get
            {
                string firstNameInitial = FirstName.Length > 0 ? FirstName[0].ToString() : "";
                string middleNameInitial = MiddleName != null && MiddleName.Length > 0 ? MiddleName[0].ToString() : "";
                return $"{LastName} {firstNameInitial}.{middleNameInitial}.";
            }
        }
    }
}