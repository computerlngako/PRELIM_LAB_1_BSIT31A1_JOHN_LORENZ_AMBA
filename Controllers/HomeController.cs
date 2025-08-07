using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using YourProjectNamespace.Models; // Replace with your actual namespace

namespace YourProjectNamespace.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Task 1: Variables & Data Types
            string studentName = "Your Name";
            int score = 87;
            bool isPassed = (score >= 75);
            DateTime examDate = DateTime.Now;
            decimal tuitionFee = 15500.75m;

            ViewBag.StudentName = studentName;
            ViewBag.Score = score;
            ViewBag.IsPassed = isPassed;
            ViewBag.ExamDate = examDate;
            ViewBag.TuitionFee = tuitionFee;

            // Task 2: Operators & Control Structures
            string grade;
            string message;

            if (score >= 90)
                grade = "A";
            else if (score >= 80)
                grade = "B";
            else if (score >= 75)
                grade = "C";
            else
                grade = "F";

            message = isPassed ? "Congratulations, you passed!" : "Better luck next time.";

            ViewBag.Grade = grade;
            ViewBag.Message = message;

            // Task 3: Loops & Collections
            string[] courses = { "Web Systems", "OOP", "DBMS", "UI/UX", "Networking" };
            string courseList = "";
            int courseCount = 0;

            foreach (var course in courses)
            {
                courseList += course + ", ";
                courseCount++;
            }

            courseList = courseList.TrimEnd(',', ' ');
            ViewBag.Courses = courseList;
            ViewBag.CourseCount = courseCount;

            // Task 4: Methods
            ViewBag.NetFee = ComputeNetFee(tuitionFee, 10);

            // BONUS: Formatted Date
            ViewBag.Today = DateTime.Now.ToString("MMMM dd, yyyy");

            // Task 5: Create Student object
            Student myStudent = new Student
            {
                Name = "Juan Dela Cruz",
                Age = 20,
                Course = "Web Systems"
            };
            ViewBag.Student = myStudent;

            // Task 6: List of Students
            List<Student> students = new List<Student>
            {
                new Student { Name = "Maria Santos", Age = 20, Course = "Web Systems" },
                new Student { Name = "Pedro Ramirez", Age = 21, Course = "OOP" },
                new Student { Name = "Angelica Reyes", Age = 22, Course = "DBMS" }
            };
            ViewBag.Students = students;

            return View();
        }

        // Task 4: Method
        private decimal ComputeNetFee(decimal tuition, decimal discountPercent)
        {
            return tuition - (tuition * discountPercent / 100);
        }

        // Part III: About Me
        public IActionResult AboutMe()
        {
            return View();
        }
    }
}
