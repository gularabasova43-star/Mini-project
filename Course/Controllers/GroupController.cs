using Domain.Models;
using Service;
using Service.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Controllers
{
    public class GroupController
    {
        GroupService groupService = new GroupService();
        public void Create()
        {
            string name = Helper.ReadOnlyLetters("Name");
            string teacher = Helper.ReadOnlyLetters("Teacher");

            Console.Write("Room: ");
            string room = Console.ReadLine();

            Group group = new Group
            {
                Name = name,
                Teacher = teacher,
                Room = room
            };
            var newGroup = groupService.Create(group);
            Helper.WriteConsole(ConsoleColor.Green, $" Id : {newGroup.Id}, Name: {newGroup.Name}, " +
                $"Teacher: {newGroup.Teacher}, Room: {newGroup.Room}, Date: {newGroup.CreatedAt.ToString("dd.MM.yyyy")}");
        }

        public void Update()
        {
            Console.WriteLine("Enter Group Id to update:");
            if (!int.TryParse(Console.ReadLine(), out int updateGroupId))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Id must be a number!");
            }
            else
            {
                var groupToUpdate = groupService.GetById(updateGroupId);

                if (groupToUpdate == null)
                {
                    Helper.WriteConsole(ConsoleColor.Red, "Group not found!");
                }
                else
                {
                    groupToUpdate.Name = Helper.ReadOnlyLetters("New Name");
                    groupToUpdate.Teacher = Helper.ReadOnlyLetters("New Teacher");

                    Console.Write("New Room: ");
                    groupToUpdate.Room = Console.ReadLine();

                    groupService.Update(updateGroupId, groupToUpdate);
                    Helper.WriteConsole(ConsoleColor.Green, "Group updated successfully!");
                }
            }
        }

        public void DeleteGroupId()
        {
            Console.WriteLine("Enter Group Id to delete:");
            if (!int.TryParse(Console.ReadLine(), out int deleteGroupId))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Id must be a number!");
            }
            else
            {
                var groupToDelete = groupService.GetById(deleteGroupId);

                if (groupToDelete == null)
                {
                    Helper.WriteConsole(ConsoleColor.Red, "Group not found!");
                }
                else
                {
                    groupService.Delete(deleteGroupId);
                    Helper.WriteConsole(ConsoleColor.Green, "Group deleted successfully!");
                }
            }
        }

        public void GetGroupById()
        {
            Console.WriteLine("Enter Group Id:");
            if (!int.TryParse(Console.ReadLine(), out int groupId))
            {
                Helper.WriteConsole(ConsoleColor.Red, "Id must be a number!");
            }
            else
            {
                var foundGroup = groupService.GetById(groupId);

                if (foundGroup == null)
                {
                    Helper.WriteConsole(ConsoleColor.Red, "Group not found!");
                }
                else
                {
                    Helper.WriteConsole(ConsoleColor.Green, $"Id: {foundGroup.Id}, Name: {foundGroup.Name}, Teacher: {foundGroup.Teacher}, Room: {foundGroup.Room}");
                }
            }
        }

        public void GetAllGroupsByTeacher()
        {
            Console.WriteLine("Enter teacher name:");
            string teacherName = Console.ReadLine();

            var groupsByTeacher = groupService.GetAllByTeacher(teacherName);

            if (groupsByTeacher.Any())
            {
                foreach (var g in groupsByTeacher)
                {
                    Helper.WriteConsole(ConsoleColor.Green, $"Id: {g.Id}, Name: {g.Name}, Teacher: {g.Teacher}, Room: {g.Room}");
                }
            }
            else
            {
                Helper.WriteConsole(ConsoleColor.Red, "No groups found for this teacher!");
            }
        }

        public void GetAllGroupsByRoom()
        {
            Console.WriteLine("Enter room:");
            string roomName = Console.ReadLine();

            var groupsByRoom = groupService.GetAllByRoom(roomName);
            if (groupsByRoom.Count == 0)
                Helper.WriteConsole(ConsoleColor.Red, "No groups found for this room!");
            else
            {
                foreach (var g in groupsByRoom)
                    Helper.WriteConsole(ConsoleColor.Green, $"Id: {g.Id}, Name: {g.Name}, Teacher: {g.Teacher}, Room: {g.Room}");
            }
        }

        public void GetAllGroups()
        {
            var allGroups = groupService.GetAll();
            if (!allGroups.Any())
                Helper.WriteConsole(ConsoleColor.Red, "No groups available!");
            else
            {
                foreach (var g in allGroups)
                    Helper.WriteConsole(ConsoleColor.Green, $"Id={g.Id}, Name={g.Name}, Teacher={g.Teacher}, Room={g.Room}");
            }
        }

        public void  SearchMethodForGroupsByName()
        {
            Console.WriteLine("Enter group name to search:");
            string searchGroupName = Console.ReadLine();
            var groupsFound = groupService.Search(searchGroupName);
            if (!groupsFound.Any())
                Helper.WriteConsole(ConsoleColor.Red, "No groups found!");
            else
            {
                foreach (var g in groupsFound)
                    Helper.WriteConsole(ConsoleColor.Green, $"Id={g.Id}, Name={g.Name}, Teacher={g.Teacher}, Room={g.Room}");
            }
        }
    }
}
