using System.Net;
using System.Runtime.Intrinsics.X86;
using WebApplication1.DTOs.Students;
using WebApplication1.Entities;
using static System.Net.Mime.MediaTypeNames;

namespace WebApplication1.Mappers
{
    public static class StudentExtensions
    {
        public static GetStudentDto ToGetStudentDto(this Student student)
        {
            return new GetStudentDto
            {
                Name = student.Name,
                Age = student.Age,
                Address = student.Address,
                Gender = student.Gender,
                Ssn = student.Ssn
            };
        }

        public static GetStudentDetailsDto ToGetStudentDetailsDto(this Student student , List<string> skills)
        {
            return new GetStudentDetailsDto
            {
                Name = student.Name,
                Age = student.Age,
                Address = student.Address,
                Gender = student.Gender,
                Department = student.Department?.Name ?? "",
                Manager = student.Department?.Manager ?? "",
                Skills = skills,
                Date = DateTime.Now,
                Ssn= student.Ssn
            };
        }

        public static Student ToStudent(this AddStudentDto dto)
        {
            return new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                Address = dto.Address,
                Image = dto.Image,
                Gender = dto.Gender,
                Email = dto.Email,
                DeptId = dto.DeptId
            };
        }

        public static Student ToStudent(this UpdateStudentDto dto)
        {
            return new Student
            {
                Ssn = dto.Ssn,
                Name = dto.Name,
                Age = dto.Age,
                Address = dto.Address,
                Image = dto.Image,
                Gender = dto.Gender,
                Email = dto.Email,
                DeptId = dto.DeptId
            };
        }

        public static void FromUpdateStudentDto(this Student student, UpdateStudentDto dto) {

            student.Ssn = dto.Ssn;
            student.Name = dto.Name;
            student.Age = dto.Age;
            student.Address = dto.Address;
            student.Image = dto.Image;
            student.Gender = dto.Gender;
            student.Email = dto.Email;
            student.DeptId = dto.DeptId;

        }

        public static AddStudentDto ToAddStudentDto(this Student student) {

            return new AddStudentDto()
            {
                Name= student.Name,
                Age= student.Age,
                Address= student.Address,
                Image= student.Image,
                Gender = student.Gender,
                Email = student.Email,
                DeptId= student.DeptId

            };
        
        }

    }

}
