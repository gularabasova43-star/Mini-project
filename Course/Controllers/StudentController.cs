using Domain.Models;
using Service;
using Service.Services;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Course.Controllers
{
    public class StudentController
    {
        StudentService studentService = new StudentService();
        public void CreateStudent()
        {
            string studentName = Helper.ReadOnlyLetters("Student Name");
            string studentSurname = Helper.ReadOnlyLetters("Student Surname");

            Console.WriteLine("Student Age:");
            if (!int.TryParse(Console.ReadLine(), out int studentAge))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Age must be a number!");
            }
            else
            {
                Console.WriteLine("Enter Group Id for student:");
                if (!int.TryParse(Console.ReadLine(), out int studentGroupId))
                {
                    Helper.WriteConsole(ConsoleColor.Red, "Group Id must be a number!");
                }
                else
                {
                    GroupService groupService = new GroupService(); // yeni əlavə edildi
                    var studentGroup = groupService.GetById(studentGroupId);
                    //var studentGroup = studentService.GetById(studentGroupId);
                    if (studentGroup == null)

                    {
                        Helper.WriteConsole(ConsoleColor.Red, "Group not found!");
                    }
                    else
                    {
                        var newStudent = new Student
                        {
                            Name = studentName,
                            Surname = studentSurname,
                            Age = studentAge,
                            GroupId = studentGroup.Id,   
                                  
                        };

                        studentService.Create(newStudent);

                        Helper.WriteConsole(ConsoleColor.Green, $"Student created: Id={newStudent.Id}, Name={newStudent.Name} {newStudent.Surname}, Age={newStudent.Age}, GroupId={newStudent.GroupId}");
                    }
                }
            }
        }

        public void UpdateStudent()
        {
            Console.WriteLine("Enter Student Id to update:");
            if (!int.TryParse(Console.ReadLine(), out int updateStudentId))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Id must be a number!");
            }
            else
            {
                var studentToUpdate = studentService.GetById(updateStudentId);

                if (studentToUpdate == null)
                {
                    Helper.WriteConsole(ConsoleColor.Red, "Student not found!");
                }
                else
                {
                    Console.WriteLine("New Name:");
                    string newName = Console.ReadLine();

                    Console.WriteLine("New Surname:");
                    string newSurname = Console.ReadLine();

                    Console.WriteLine("New Age:");
                    if (!int.TryParse(Console.ReadLine(), out int newAge))
                    {
                        Helper.WriteConsole(ConsoleColor.Red, "Age must be a number!");
                    }
                    else
                    {
                        Console.WriteLine("Enter new Group Id:");
                        if (!int.TryParse(Console.ReadLine(), out int newGroupId))
                        {
                            Helper.WriteConsole(ConsoleColor.Red, "Group Id must be a number!");
                        }
                        else
                        {
                            GroupService groupService = new GroupService(); // yeni əlavə edildi
                            var newGroup = groupService.GetById(newGroupId);
                            //var newGroup = studentService.GetById(newGroupId);
                            if (newGroup == null)
                            {
                                Helper.WriteConsole(ConsoleColor.Red, "Group not found!");
                            }
                            else
                            {
                                studentToUpdate.Name = newName;
                                studentToUpdate.Surname = newSurname;
                                studentToUpdate.Age = newAge;
                                studentToUpdate.GroupId = newGroup.Id;   // GroupId bərabərləşdirilir
                                       

                                studentService.Update(updateStudentId, studentToUpdate);
                                Helper.WriteConsole(ConsoleColor.Green, "Student updated successfully!");
                            }
                        }
                    }
                }
            }
        }

        public void GetStudentById()
        {
            Console.WriteLine("Enter Student Id:");
            if (!int.TryParse(Console.ReadLine(), out int studentId))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Id must be a number!");
            }
            else
            {
                var foundStudent = studentService.GetById(studentId);
                if (foundStudent == null)
                {
                    Helper.WriteConsole(ConsoleColor.Red, "Student not found!");
                }
                else
                {
                    Helper.WriteConsole(ConsoleColor.Green, $"Id={foundStudent.Id}, Name={foundStudent.Name} {foundStudent.Surname}, Age={foundStudent.Age}, GroupId={foundStudent.GroupId}");
                }
            }
        }

        public void DeleteStudent()
        {
            Console.WriteLine("Enter Student Id to delete:");
            if (!int.TryParse(Console.ReadLine(), out int deleteStudentId))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Id must be a number!");
            }
            else
            {
                var studentToDelete = studentService.GetById(deleteStudentId);
                if (studentToDelete == null)
                {
                    Helper.WriteConsole(ConsoleColor.Red, "Student not found!");
                }
                else
                {
                    studentService.Delete(deleteStudentId);
                    Helper.WriteConsole(ConsoleColor.Green, "Student deleted successfully!");
                }
            }
        }

        public void GetStudentsByAge()
        {
            Console.WriteLine("Enter Age:");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Age must be a number!");
            }
            else
            {
                var studentsByAge = studentService.GetByAge(age);
                if (!studentsByAge.Any())
                {
                    Helper.WriteConsole(ConsoleColor.Red, "No students found for this age!");
                }
                else
                {
                    foreach (var s in studentsByAge)
                        Helper.WriteConsole(ConsoleColor.Green, $"Id={s.Id}, Name={s.Name} {s.Surname}, Age={s.Age}, GroupId={s.GroupId}");
                }
            }
        }

        public void GetAllStudentsByGroupId()
        {
            Console.WriteLine("Enter Group Id:");
            if (!int.TryParse(Console.ReadLine(), out int groupIdForStudents))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Group Id must be a number!");
            }
            else
            {
                var studentsByGroup = studentService.GetByGroupId(groupIdForStudents);
                if (!studentsByGroup.Any())
                {
                    Helper.WriteConsole(ConsoleColor.Red, "No students found for this group!");
                }
                else
                {
                    foreach (var s in studentsByGroup)
                        Helper.WriteConsole(ConsoleColor.Green, $"Id={s.Id}, Name={s.Name} {s.Surname}, Age={s.Age}, GroupId={s.GroupId}");
                }
            }
        }

        public void SearchStudentsByNameorSurname()
        {
            Console.WriteLine("Enter student name or surname to search:");
            string searchStudentText = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchStudentText))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Search text cannot be empty!");
            }
            else
            {
                var studentsFound = studentService.Search(searchStudentText);
                if (!studentsFound.Any())
                {
                    Helper.WriteConsole(ConsoleColor.Red, "No students found!");
                }
                else
                {
                    foreach (var s in studentsFound)
                    {
                        // Burada Group obyektindən Name göstəririk
                        string groupName = s.Group != null ? s.Group.Name : "No Group";
                        Helper.WriteConsole(ConsoleColor.Green, $"Id={s.Id}, Name={s.Name} {s.Surname}, Age={s.Age}, Group={groupName}");
                    }
                }
            }
        }

    }
}
