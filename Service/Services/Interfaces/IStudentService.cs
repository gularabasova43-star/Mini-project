using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Interfaces
{
    public interface IStudentService
    {
        Student Create(Student student);
        void Update(int id, Student student);
        void Delete(int id);
        Student GetById(int id);
        List<Student> GetAll();
        List<Student> GetByAge(int age);
        List<Student> GetByGroupId(int groupId);
        List<Student> Search(string text); // name və surname üçün
    }
}
