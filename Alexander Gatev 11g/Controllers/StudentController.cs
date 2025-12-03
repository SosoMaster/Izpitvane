using Izpitvane.Models;
using Izpitvane.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Izpitvane.Controllers
{
    public class StudentController 
    {
        List<string> students = new List<string>();
        List<double> grades = new List<double>();
        public StudentService studentService = new StudentService();
        public Student studentInfo = new Student();

        public StudentController (StudentService studentService, Student studentInfo)
        {
            this.studentService = studentService;
            this.studentInfo = studentInfo;
        }

        public StudentController(StudentService service, ConsoleStudentView view)
        {
        }

        public void Run()
        {
             

            Console.WriteLine("student grade app");
            while (true)
            {
                Console.WriteLine("1 add");
                Console.WriteLine("2 list");
                Console.WriteLine("3 best");
                Console.WriteLine("4 exit");
                var input = Console.ReadLine();

                if (input == "1")
                {
                    studentService.AddStudent(studentInfo.Name, studentInfo.Grade);
                    students.Add(studentInfo.Name);
                    grades.Add(studentInfo.Grade);
                }
                else if (input == "2")
                {
                    Console.WriteLine(studentService.GetAllStudents()); 
                }
                else if (input == "3")
                {
                    Console.WriteLine(studentService.GetBestStudent());
                }
                else if (input == "4")
                {
                    return;
                }
            }
        }
    }
}
