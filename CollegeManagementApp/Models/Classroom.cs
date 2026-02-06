namespace CollegeManagementApp.Models
{
    public class Classroom
    {
        public int ClassroomID { get; set; }
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }
        public string RoomType { get; set; }
        public string Description { get; set; }

        public string DisplayName => $"{RoomNumber} ({RoomType}, до {Capacity} чел.)";
    }
}