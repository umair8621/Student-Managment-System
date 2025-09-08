using System;
using System.Collections.Generic;
using System.Linq;

namespace Student_Managment_System
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentManagmentSystem sms = new StudentManagmentSystem();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== Student Management System =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View Students");
                Console.WriteLine("3. Search Student");
                Console.WriteLine("4. Update Student");
                Console.WriteLine("5. Delete Student");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        sms.AddStudent();
                        break;
                    case 2:
                        sms.ViewStudent();
                        break;
                    case 3:
                        sms.SearchStudent();
                        break;
                    case 4:
                        sms.UpdateStudent();
                        break;
                    case 5:
                        sms.DeleteStudent();
                        break;
                    case 6:
                        running = false;
                        Console.WriteLine("Exiting... Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }
            }
        }
    }

    public class Student
    {
        public string Name;
        public int RollNo;
        public int age;
        public int marks;
    }

    public class StudentManagmentSystem
    {
        private List<Student> Students;

        public StudentManagmentSystem()
        {
            Students = new List<Student>();
        }

        public void AddStudent()
        {
            Console.WriteLine("Enter Student name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Roll Number: ");
            int rollNo = Convert.ToInt32(Console.ReadLine());

            if (Students.Any(x => x.RollNo == rollNo))
            {
                Console.WriteLine("Student with this roll number already exists!");
                return;
            }

            Console.WriteLine("Enter Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Marks: ");
            int marks = Convert.ToInt32(Console.ReadLine());

            Student newStudent = new Student()
            {
                Name = name,
                RollNo = rollNo,
                age = age,
                marks = marks
            };

            Students.Add(newStudent);
            Console.WriteLine("Student added successfully!");
        }

        public void ViewStudent()
        {
            if (Students.Count == 0)
            {
                Console.WriteLine("No Students Found.");
            }
            else
            {
                foreach (Student student in Students)
                {
                    Console.WriteLine("Name: " + student.Name);
                    Console.WriteLine("Roll No: " + student.RollNo);
                    Console.WriteLine("Age: " + student.age);
                    Console.WriteLine("Marks: " + student.marks);
                    Console.WriteLine("-------------------------------");
                }
            }
        }

        public void SearchStudent()
        {
            Console.WriteLine("Enter Roll no for search: ");
            int rollNo = Convert.ToInt32(Console.ReadLine());

            Student found = Students.FirstOrDefault(s => s.RollNo == rollNo);

            if (found != null)
            {
                Console.WriteLine("Name: " + found.Name);
                Console.WriteLine("Roll No: " + found.RollNo);
                Console.WriteLine("Age: " + found.age);
                Console.WriteLine("Marks: " + found.marks);
            }
            else
            {
                Console.WriteLine("Student not found");
            }
        }

        public void UpdateStudent()
        {
            Console.WriteLine("Enter Roll no for Update: ");
            int rollNo = Convert.ToInt32(Console.ReadLine());

            Student found = Students.FirstOrDefault(s => s.RollNo == rollNo);

            if (found != null)
            {
                Console.WriteLine("Enter new Name: ");
                found.Name = Console.ReadLine();

                Console.WriteLine("Enter new Age: ");
                found.age = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter new Marks: ");
                found.marks = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Student updated successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }
        }

        public void DeleteStudent()
        {
            Console.WriteLine("Enter Roll No for delete: ");
            int rollNo = Convert.ToInt32(Console.ReadLine());

            Student found = Students.FirstOrDefault(s => s.RollNo == rollNo);

            if (found != null)
            {
                Students.Remove(found);
                Console.WriteLine("Student deleted successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }
        }
    }
}
