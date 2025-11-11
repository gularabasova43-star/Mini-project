using Domain.Models;
using Repository.Data;
using Repository.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class StudentRepository : IRepository<Student>
    {
        public void Create(Student data)
        {
            try
            {
                if (data is null) throw new DllNotFoundException("Data not found!");
                AppDbContext<Student>.datas.Add(data);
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
                var student = AppDbContext<Student>.datas.FirstOrDefault(s => s.Id == id);
                if (student == null)
                    throw new Exception("Student not found!");

                AppDbContext<Student>.datas.Remove(student);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public Student Get(Predicate<Student> predicate)
        {
            try
            {
                return AppDbContext<Student>.datas.Find(predicate);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public List<Student> GetAll(Predicate<Student> predicate)
        {
            try
            {
                if (predicate == null)
                    return AppDbContext<Student>.datas;
                return AppDbContext<Student>.datas.FindAll(predicate);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<Student>();
            }
        }

        public void Update(int id, Student data)
        {
            try
            {
                var existStudent = AppDbContext<Student>.datas.FirstOrDefault(s => s.Id == id);
                if (existStudent == null)
                    throw new Exception("Student not found!");

                existStudent.Name = data.Name;
                existStudent.Surname = data.Surname;
                existStudent.Age = data.Age;
                existStudent.Group = data.Group;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
