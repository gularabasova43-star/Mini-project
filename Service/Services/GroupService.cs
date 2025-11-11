using Domain.Models;
using Repository.Repositories;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;
using Group = Domain.Models.Group;

namespace Service.Services
{
    public class GroupService : IGroupService
    {
        private GroupRepository _groupRepository;
        public int count;
        public GroupService()
        {
            _groupRepository = new GroupRepository();
        }
        public Group Create(Group group)
        {
            group.Id = count;

            _groupRepository.Create(group);
            count++;

            return group;

        }

        public void Delete(int id)
        {
            var group = _groupRepository.Get(g => g.Id == id);
            if (group == null)
            {
                Console.WriteLine("Group not found!");
                return;
            }

            _groupRepository.Delete(id);
            Console.WriteLine("Group deleted successfully!");
        }

        public List<Group> GetAll()
        {
            return _groupRepository.GetAll(null);
        }

        public List<Group> GetAllByRoom(string room)
        {
            return _groupRepository.GetAll(g => g.Room == room);
        }

        public List<Group> GetAllByTeacher(string teacher)
        {
            return _groupRepository.GetAll(g => g.Teacher == teacher);
        }

        public Group GetById(int id)
        {
            return _groupRepository.Get(g => g.Id == id);
        }

        public List<Group> Search(string text)
        {
            return _groupRepository.GetAll(g => g.Name.ToLower().Contains(text.ToLower()));
        }

        public void Update(int id, Group group)
        {
            var exist = _groupRepository.Get(g => g.Id == id);
            if (exist == null)
            {
                Console.WriteLine("Group not found!");
                return;
            }

            _groupRepository.Update(id, group);
            Console.WriteLine("Group updated successfully!");
        }

       

       
      
    }
}
