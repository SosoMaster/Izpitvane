using Izpitvane.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Izpitvane.Services
{
    public class StudentService : IStudentService
    {
        static List<string> students = new List<string>();
        static List<double> grades = new List<double>();

        public void AddStudent(string name, double grade)
        {
            Console.WriteLine("name:");
            name = Console.ReadLine();
            Console.WriteLine("grade:");
            grade = double.Parse(Console.ReadLine());
        }

        public IReadOnlyCollection<Student> GetAllStudents()
        {
            if (students.Count > 0)
            {
                for (int i = 0; i < students.Count; i++)
                {
                    Console.WriteLine(students[i] + " -> " + grades[i]);
                }
            }
            return null;
        }

        public double GetAverageGrade()
        {
            if(grades.Count > 0)
            {
                double avargeGrade = 0;

                for (int i = 0; i < grades.Count; i++)
                {
                    avargeGrade += grades[i];
                }
                avargeGrade = avargeGrade / grades.Count;
            }
            return 0;
        }

        public Student? GetBestStudent()
        {
            if (students.Count > 0)
            {
                double bestGrade = -1;
                string student = "";
                for (int i = 0; i < grades.Count; i++)
                {
                    if (grades[i] > bestGrade)
                    {
                        bestGrade = grades[i];
                        student = students[i];
                    }
                }
                Console.WriteLine("best: " + student + " " + bestGrade);
            }
            return null;
        }
    }
}
