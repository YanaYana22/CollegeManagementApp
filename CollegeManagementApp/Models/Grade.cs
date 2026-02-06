using System;

namespace CollegeManagementApp.Models
{
    public class Grade
    {
        public int GradeID { get; set; }
        public int StudentID { get; set; }
        public int DisciplineID { get; set; }
        public int ScheduleID { get; set; }
        public int GradeValue { get; set; }
        public DateTime GradeDate { get; set; }
        public string GradeType { get; set; }

        // Навигационные свойства
        public string StudentName { get; set; }
        public string DisciplineName { get; set; }
    }
}