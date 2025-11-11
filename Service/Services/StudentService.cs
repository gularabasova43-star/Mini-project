using Domain.Models;
using Repository.Repositories;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class StudentService : IStudentService
    {
        private StudentRepository _studentRepository;
        
        public int count;
        public StudentService()
        {
            _studentRepository = new StudentRepository();
        }
        public Student Create(Student student)
        {
            student.Id = count;
            _studentRepository.Create(student);
            count++;
            return student; 
        }    

        public void Delete(int id)
        {
            var student = _studentRepository.Get(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Student not found!");
                return;
            }

            _studentRepository.Delete(id);
            Console.WriteLine("Student deleted successfully!");
        }

        public List<Student> GetAll()
        {
            return _studentRepository.GetAll(null);
        }

        public List<Student> GetByAge(int age)
        {
            return _studentRepository.GetAll(s => s.Age == age);
        }

        public List<Student> GetByGroupId(int groupId)
        {
            return _studentRepository.GetAll(s => s.GroupId == groupId);
        }

        public Student GetById(int id)
        {
            return _studentRepository.Get(s => s.Id == id);
        }

        public List<Student> Search(string text)
        {
            return _studentRepository.GetAll(s =>
               s.Name.ToLower().Contains(text.ToLower()) ||
               s.Surname.ToLower().Contains(text.ToLower()));
        }

        public void Update(int id, Student student)
        {
            var exist = _studentRepository.Get(s => s.Id == id);
            if (exist == null)
            {
                Console.WriteLine("Student not found!");
                return;
            }

            _studentRepository.Update(id, student);
            Console.WriteLine("Student updated successfully!");
        }

      
    }
}
