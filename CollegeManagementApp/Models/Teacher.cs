using System;

namespace CollegeManagementApp.Models
{
    public class Teacher
    {
        public int TeacherID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Position { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }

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