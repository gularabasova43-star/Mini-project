using Course.Controllers;
using Domain.Models;
using MiniProject;
using Service;
using Service.Enums;
using Service.Services;
using System;

namespace Course
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SoundService.PlayBeep(1000, 400);
            GetMenues();

            Console.Beep();

            StudentController studentController = new StudentController();
            GroupController groupController = new GroupController();

            bool isAnyGroupCreated = false;   // Group yaradılıb ya yox?
            bool isAnyStudentCreated = false; // Student yaradılıb ya yox?

            while (true)
            {
            Input:
                string input = Console.ReadLine();
                int number;

                bool isConvert = int.TryParse(input, out number);

                if (isConvert)
                {
                    switch (number)
                    {
                        // ==== GROUP METHODS ====
                        case (int)GroupMethod.Create:
                            groupController.Create();
                            isAnyGroupCreated = true; // Artıq group var
                            break;

                        case (int)GroupMethod.Update:
                        case (int)GroupMethod.DeleteGroupId:
                        case (int)GroupMethod.GetGroupById:
                        case (int)GroupMethod.GetAllGroupsByTeacher:
                        case (int)GroupMethod.GetAllGroupsByRoom:
                        case (int)GroupMethod.GetAllGroups:
                        case (int)GroupMethod.SearchMethodForGroupsByName:
                            if (!isAnyGroupCreated)
                            {
                                Helper.WriteConsole(ConsoleColor.Magenta, "evvelce group yarat, sonra bu emeliyyatı et!");
                                goto Input;
                            }

                            // İndi icazə var
                            switch (number)
                            {
                                case (int)GroupMethod.Update:
                                    groupController.Update();
                                    break;
                                case (int)GroupMethod.DeleteGroupId:
                                    groupController.DeleteGroupId();
                                    break;
                                case (int)GroupMethod.GetGroupById:
                                    groupController.GetGroupById();
                                    break;
                                case (int)GroupMethod.GetAllGroupsByTeacher:
                                    groupController.GetAllGroupsByTeacher();
                                    break;
                                case (int)GroupMethod.GetAllGroupsByRoom:
                                    groupController.GetAllGroupsByRoom();
                                    break;
                                case (int)GroupMethod.GetAllGroups:
                                    groupController.GetAllGroups();
                                    break;
                                case (int)GroupMethod.SearchMethodForGroupsByName:
                                    groupController.SearchMethodForGroupsByName();
                                    break;
                            }
                            break;

                        // ==== STUDENT METHODS ====
                        case (int)StudentMethod.CreateStudent:
                            if (!isAnyGroupCreated)
                            {
                                Helper.WriteConsole(ConsoleColor.Magenta, "evvelce student yarat, sonra bu emeliyyatı et");
                                goto Input;
                            }
                            studentController.CreateStudent();
                            isAnyStudentCreated = true;
                            break;

                        case (int)StudentMethod.UpdateStudent:
                        case (int)StudentMethod.GetStudentById:
                        case (int)StudentMethod.DeleteStudent:
                        case (int)StudentMethod.GetStudentsByAge:
                        case (int)StudentMethod.GetAllStudentsByGroupId:
                        case (int)StudentMethod.SearchStudentsByNameorSurname:
                            if (!isAnyStudentCreated)
                            {
                                Helper.WriteConsole(ConsoleColor.Magenta, "evvelce student yarat, sonra bu emeliyyatı et!");
                                goto Input;
                            }

                            switch (number)
                            {
                                case (int)StudentMethod.UpdateStudent:
                                    studentController.UpdateStudent();
                                    break;
                                case (int)StudentMethod.GetStudentById:
                                    studentController.GetStudentById();
                                    break;
                                case (int)StudentMethod.DeleteStudent:
                                    studentController.DeleteStudent();
                                    break;
                                case (int)StudentMethod.GetStudentsByAge:
                                    studentController.GetStudentsByAge();
                                    break;
                                case (int)StudentMethod.GetAllStudentsByGroupId:
                                    studentController.GetAllStudentsByGroupId();
                                    break;
                                case (int)StudentMethod.SearchStudentsByNameorSurname:
                                    studentController.SearchStudentsByNameorSurname();
                                    break;
                            }
                            break;

                        default:
                            Helper.WriteConsole(ConsoleColor.Red, "Select option is not correct!");
                            goto Input;
                    }
                }
                else
                {
                    Helper.WriteConsole(ConsoleColor.Red, "Input type is not correct!");
                    goto Input;
                }
            }
        }

        private static void GetMenues()
        {
            Helper.WriteConsole(ConsoleColor.Cyan, "Select option:");
            Helper.WriteConsole(ConsoleColor.Cyan,
                "1 - Create Group, 2 - Update group, 3 - Delete Group, 4 - Get group by id, 5 - Get all groups by teacher, " +
                "6 - Get all groups by room, 7 - Get all groups, 8 - Create Student, 9 - Update Student, 10 - Get student by id, " +
                "11 - Delete student, 12 - Get students by age, 13 - Get all students by group id, 14 - Search groups by name, " +
                "15 - Search students by name or surname");
        }
    }
}