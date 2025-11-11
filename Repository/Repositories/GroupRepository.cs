using Repository.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Repository.Data;
using Repository.Exceptions;

namespace Repository.Repositories
{
    public class GroupRepository : IRepository<Group>
    {
        public void Create(Group data)
        {
            try
            {
                if (data is null) throw new NotFoundException("Data not found!");
                AppDbContext<Group>.datas.Add(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var group = AppDbContext<Group>.datas.FirstOrDefault(g => g.Id == id);
                if (group == null)
                    throw new Exception("Group not found!");

                AppDbContext<Group>.datas.Remove(group);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public Group Get(Predicate<Group> predicate)
        {
            try
            {
                return AppDbContext<Group>.datas.Find(predicate);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public List<Group> GetAll(Predicate<Group> predicate)
        {
            try
            {
                if (predicate == null)
                    return AppDbContext<Group>.datas; // bütün datanı qaytarır

                return AppDbContext<Group>.datas.FindAll(predicate);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<Group>();
            }
        }

        public void Update(int id, Group data)
        {
            try
            {
                var existGroup = AppDbContext<Group>.datas.FirstOrDefault(g => g.Id == id);
                if (existGroup == null)
                    throw new Exception("Group not found!");

                existGroup.Name = data.Name;
                existGroup.Teacher = data.Teacher;
                existGroup.Room = data.Room;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
