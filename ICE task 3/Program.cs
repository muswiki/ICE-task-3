using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace StudentPerformanceManagement
{
    // Base Class
    public class Student
    {
        // Fields
        private int studentID;
        private string studentName;
        private string course;
        private double testMark;
        private double examMark;

        // Properties
        public int StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }

        public string StudentName
        {
            get { return studentName; }
            set
            {
                // String Manipulation
                studentName = value.Trim().ToUpper();
                Console.WriteLine($"Number of characters (excluding spaces): {studentName.Replace(" ", "").Length}");
            }
        }

        public string Course
        {
            get { return course; }
            set { course = value; }
        }

        public double TestMark
        {
            get { return testMark; }
            set { testMark = value; }
        }

        public double ExamMark
        {
            get { return examMark; }
            set { examMark = value; }
        }

        // Virtual Method
        public virtual void DisplayStudentInfo()
        {
            Console.WriteLine("\n--- Student Information ---");
            Console.WriteLine($"ID: {StudentID}");
            Console.WriteLine($"Name: {StudentName}");
            Console.WriteLine($"Course: {Course}");
            Console.WriteLine($"Test Mark: {TestMark}");
            Console.WriteLine($"Exam Mark: {ExamMark}");
        }

        // Method Overloading
        public double CalculateFinalMark()
        {
            return (TestMark * 0.4) + (ExamMark * 0.6);
        }

        public double CalculateFinalMark(double bonus)
        {
            return (TestMark * 0.4) + (ExamMark * 0.6) + bonus;
        }
    }

    // Derived Class
    public class PostGraduateStudent : Student
    {
        private string researchTopic;

        public string ResearchTopic
        {
            get { return researchTopic; }
            set { researchTopic = value; }
        }

        // Override Method
        public override void DisplayStudentInfo()
        {
            Console.WriteLine("\n--- Postgraduate Student Information ---");
            Console.WriteLine($"ID: {StudentID}");
            Console.WriteLine($"Name: {StudentName}");
            Console.WriteLine($"Course: {Course}");
            Console.WriteLine($"Test Mark: {TestMark}");
            Console.WriteLine($"Exam Mark: {ExamMark}");
            Console.WriteLine($"Research Topic: {ResearchTopic}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // User Input
            Console.Write("Enter Student ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Course: ");
            string course = Console.ReadLine();

            Console.Write("Enter Test Mark: ");
            double testMark = double.Parse(Console.ReadLine());

            Console.Write("Enter Exam Mark: ");
            double examMark = double.Parse(Console.ReadLine());

            Console.Write("Enter Research Topic: ");
            string topic = Console.ReadLine();

            // Create Object
            PostGraduateStudent pgStudent = new PostGraduateStudent
            {
                StudentID = id,
                StudentName = name,
                Course = course,
                TestMark = testMark,
                ExamMark = examMark,
                ResearchTopic = topic
            };

            // Call Methods
            pgStudent.DisplayStudentInfo();

            double finalMark = pgStudent.CalculateFinalMark();
            Console.WriteLine($"\nFinal Mark (without bonus): {finalMark}");

            double finalMarkWithBonus = pgStudent.CalculateFinalMark(5); // Example bonus
            Console.WriteLine($"Final Mark (with bonus): {finalMarkWithBonus}");
        }
    }
}
