using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETMS_using_collections
{
    class course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
       
        public course(int courseId, string courseName)
        {
            CourseId = courseId;
            CourseName = courseName;
        }
    }
    class enrollment
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public enrollment(int studentId, int courseId)
        {
            StudentId = studentId;
            CourseId = courseId;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<course> courses = new List<course>();
            courseCalatog.AddCourses(new course("CS101.","abc"));
            courseCalatog.AddCourses(new course("DS201.","def"));
            Console.WriteLine("Courses available:");
            foreach (var course in courses)
            {
                Console.WriteLine($"Course ID: {course.CourseId}, Course Name: {course.CourseName}");
            }
            Dictinary<string, course> courseLookup = new Dictinary<string, course>();
            foreach(var c in courses)
                courseLookup[c.Code] = c;
            Console.WriteLine("Lookup Course by ID:");
            Console.WriteLine(courseLookup("CS101").coursename);
            HashSet<int> enrolledStudents = new HashSet<int>();
            enrolledStudents.Add(101);
            enrolledStudents.Add(102);
            enrolledStudents.Add(101); // Duplicate, will not be added
            Console.WriteLine(" Unique Enrollements:");
            foreach (var studentId in enrolledStudents)
            {
                Console.WriteLine($"Student ID: {studentId}");
            }
            Queue<enrollment> requests = new Queue<enrollment>();
            requests.enqueue(new enrollment(101, "CS101"));
            requests.enqueue(new enrollment(102, "DS201"));
            Console.WriteLine("Processing Enrollment Requests:");
            while (requests.count>0)
            {
                var r = requests.Dequeue();
                Console.WriteLine($"Processing enrollment for Student ID: {r.StudentId} in Course ID: {r.CourseId}");
            }
            Stack<string> history = new Stack<string>();
            history.Push("Added course CS101");
            history.Push("Removed course DS201");
            Console.WriteLine("UNDOING Last Action Perfomed:");
            Console.WriteLine("Undo: " + history.Pop());


        }
    }
}
