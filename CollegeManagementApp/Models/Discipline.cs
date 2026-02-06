namespace CollegeManagementApp.Models
{
    public class Discipline
    {
        public int DisciplineID { get; set; }
        public string DisciplineCode { get; set; }
        public string DisciplineName { get; set; }
        public int Hours { get; set; }
        public int SemesterCount { get; set; }
    }
}