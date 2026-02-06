namespace CollegeManagementApp.Models
{
    public class StudyGroup
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public int SpecialtyID { get; set; }
        public int CourseNumber { get; set; }
        public int CreationYear { get; set; }

        // Навигационное свойство
        public string SpecialtyName { get; set; }
    }
}