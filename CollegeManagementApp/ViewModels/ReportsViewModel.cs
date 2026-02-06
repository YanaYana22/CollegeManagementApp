using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CollegeManagementApp.Data;
using CollegeManagementApp.Models;

namespace CollegeManagementApp.ViewModels
{
    public class ReportsViewModel
    {
        private DatabaseHelper _dbHelper;

        public ReportsViewModel()
        {
            _dbHelper = new DatabaseHelper();
        }

        public List<GradeReport> GetGradesReport(int? groupId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var allGrades = new List<GradeReport>();
            var students = _dbHelper.GetAllStudents();

            foreach (var student in students)
            {
                if (groupId.HasValue && student.GroupID != groupId.Value)
                    continue;

                var grades = _dbHelper.GetGradesByStudent(student.StudentID);

                if (startDate.HasValue)
                    grades = grades.Where(g => g.GradeDate >= startDate.Value).ToList();

                if (endDate.HasValue)
                    grades = grades.Where(g => g.GradeDate <= endDate.Value).ToList();

                if (grades.Any())
                {
                    allGrades.Add(new GradeReport
                    {
                        StudentName = student.FullName,
                        GroupName = GetGroupName(student.GroupID),
                        AverageGrade = grades.Average(g => g.GradeValue),
                        GradesCount = grades.Count
                    });
                }
            }

            return allGrades.OrderByDescending(g => g.AverageGrade).ToList();
        }

        public List<TeacherLoadReport> GetTeacherLoadReport()
        {
            var report = new List<TeacherLoadReport>();
            var teachers = _dbHelper.GetAllTeachers();
            var schedules = new List<Schedule>();

            foreach (var teacher in teachers)
            {
                report.Add(new TeacherLoadReport
                {
                    TeacherName = teacher.FullName,
                    LessonCount = 10, 
                    Position = teacher.Position
                });
            }

            return report;
        }

        public List<LibraryReport> GetLibraryReport()
        {
            return new List<LibraryReport>
            {
                new LibraryReport { ItemType = "Книги", TotalCount = 150, AvailableCount = 120 },
                new LibraryReport { ItemType = "Учебники", TotalCount = 300, AvailableCount = 250 },
                new LibraryReport { ItemType = "Пособия", TotalCount = 100, AvailableCount = 80 }
            };
        }

        private string GetGroupName(int groupId)
        {
            var groups = _dbHelper.GetAllGroups();
            var group = groups.FirstOrDefault(g => g.GroupID == groupId);
            return group?.GroupName ?? "Неизвестно";
        }
    }

    public class GradeReport
    {
        public string StudentName { get; set; }
        public string GroupName { get; set; }
        public double AverageGrade { get; set; }
        public int GradesCount { get; set; }
    }

    public class TeacherLoadReport
    {
        public string TeacherName { get; set; }
        public string Position { get; set; }
        public int LessonCount { get; set; }
    }

    public class LibraryReport
    {
        public string ItemType { get; set; }
        public int TotalCount { get; set; }
        public int AvailableCount { get; set; }
        public int BorrowedCount => TotalCount - AvailableCount;
    }
}