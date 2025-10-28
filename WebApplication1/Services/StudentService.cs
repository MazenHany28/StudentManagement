using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs.Department;
using WebApplication1.DTOs.Students;
using WebApplication1.Entities;
using WebApplication1.Exceptions;
using WebApplication1.Mappers;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{

    public interface IStudentService {


        Task<int> AddAsync(AddStudentDto StudentDto);
        Task<AddStudentDto> DeleteByIdAsync(int Id);
        Task<IEnumerable<GetStudentDto>> GetAllAsync();
        Task<IEnumerable<GetStudentDetailsDto>> GetAllWithDetailsAsync();
        Task<GetStudentDto> GetByIdAsync(int Id);
        Task<GetStudentDetailsDto> GetByIdWithDetailsAsync(int Id, List<string>? skills = null);
        Task UpdateAsync(UpdateStudentDto StudentDto);
        Task<IEnumerable<GetStudentDetailsDto>> GetByNameWithDetailsAsync(string Name);


    }
    
    
    public class StudentService:IStudentService
    {

        private readonly IStudentRepo StudentRepo;

        public StudentService(IStudentRepo _StudentRepo)
        {
            StudentRepo = _StudentRepo;
        }

        public async Task<int> AddAsync(AddStudentDto studentDto)
        {
            var student = studentDto.ToStudent();
            await StudentRepo.AddAsync(student);
            return student.Ssn;
        }

        public async Task<AddStudentDto> DeleteByIdAsync(int Id)
        {
            var student = await StudentRepo.GetByIdAsync(Id);
            if (student == null)
                throw new NotFoundException("No Student with this Id is found");
            await StudentRepo.DeleteAsync(student);
            return student.ToAddStudentDto();
        }

        public async Task<IEnumerable<GetStudentDto>> GetAllAsync()
        {
            var students = await StudentRepo.GetAllAsync();
            return students.Select(s => s.ToGetStudentDto());
        }

        public async Task<IEnumerable<GetStudentDetailsDto>> GetAllWithDetailsAsync()
        {
            var students = await StudentRepo.GetAllAsync(s=>s.Include(s=>s.Department));
            return students.Select(s => s.ToGetStudentDetailsDto(new List<string>()));
        }

        public async Task<IEnumerable<GetStudentDetailsDto>> GetByNameWithDetailsAsync(string Name)
        {
            var students = await StudentRepo.GetAllAsync(s => s.Include(s => s.Department).Where(s=>s.Name.Contains(Name)));
            if (!students.Any())
                throw new NotFoundException("No students with this name found");
            return students.Select(s => s.ToGetStudentDetailsDto(new List<string>()));
        }

        public async Task<GetStudentDto> GetByIdAsync(int Id)
        {
            var student = await StudentRepo.GetByIdAsync(Id);
            if (student == null)
                throw new NotFoundException("No Student with this Id is found");
            return student.ToGetStudentDto();
        }

        public async Task<GetStudentDetailsDto> GetByIdWithDetailsAsync(int Id,List<string>? skills=null)
        {
            var student = await StudentRepo.GetByIdWithDetailsAsync(Id);
            if (student == null)
                throw new NotFoundException("No Student with this Id is found");
            if (skills==null)
                return student.ToGetStudentDetailsDto(new List<string>());
            return student.ToGetStudentDetailsDto(skills);

        }

        public async Task UpdateAsync(UpdateStudentDto studentDto)
        {
            var student = await StudentRepo.GetByIdAsync(studentDto.Ssn);
            if (student == null)
                throw new NotFoundException("Student with this Id is not found");
            student.FromUpdateStudentDto(studentDto);
            await StudentRepo.UpdateAsync(student);
        }

    }
}
