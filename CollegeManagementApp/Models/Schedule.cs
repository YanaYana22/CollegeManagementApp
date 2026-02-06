using System;

namespace CollegeManagementApp.Models
{
    public class Schedule
    {
        public int ScheduleID { get; set; }
        public int GroupID { get; set; }
        public int DisciplineID { get; set; }
        public int TeacherID { get; set; }
        public int ClassroomID { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string LessonType { get; set; }

        // Навигационные свойства
        public string GroupName { get; set; }
        public string DisciplineName { get; set; }
        public string TeacherName { get; set; }
        public string ClassroomNumber { get; set; }

        public string DayOfWeekName
        {
            get
            {
                switch (DayOfWeek)
                {
                    case 1: return "Понедельник";
                    case 2: return "Вторник";
                    case 3: return "Среда";
                    case 4: return "Четверг";
                    case 5: return "Пятница";
                    case 6: return "Суббота";
                    default: return "Неизвестно";
                }
            }
        }

        public string TimeSlot => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    }
}