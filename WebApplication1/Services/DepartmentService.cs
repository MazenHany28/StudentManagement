using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs.Department;
using WebApplication1.Exceptions;
using WebApplication1.Mappers;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{

    public interface IDepartmentService {

        Task<int> AddAsync(AddDepartmentDto departmentDto);
        Task<AddDepartmentDto> DeleteByIdAsync(int Id);
        Task<IEnumerable<GetDepartmentDto>> GetAllAsync();
        Task<IEnumerable<GetDepartmentDetailsDto>> GetAllWithDetailsAsync();
        Task<GetDepartmentDto> GetByIdAsync(int Id);
        Task<GetDepartmentDetailsDto> GetByIdWithDetailsAsync(int Id);
        Task UpdateAsync(UpdateDepartmentDto departmentDto);

    }
    
    
    public class DepartmentService:IDepartmentService
    {
        private readonly IDepartmentRepo DeptRepo;

        public DepartmentService(IDepartmentRepo _DeptRepo)
        {
            DeptRepo = _DeptRepo;
        }

        public async Task<int> AddAsync(AddDepartmentDto departmentDto)
        {
            var dept = departmentDto.ToDepartment();
            await DeptRepo.AddAsync(dept);
            return dept.DeptId;
        }

        public async Task<AddDepartmentDto> DeleteByIdAsync(int Id)
        {
            var dept = await DeptRepo.GetByIdWithDetailsAsync(Id);
            if (dept == null)
                throw new NotFoundException("No Dept with this Id is found");
            if (dept.Students.Any())
                throw new ValidationException("Cannot delete a department that has students.");
            await DeptRepo.DeleteAsync(dept);
            return dept.ToAddDepartmentDto();
        }

        public async Task<IEnumerable<GetDepartmentDto>> GetAllAsync()
        {
            var depts = await DeptRepo.GetAllAsync();
            return depts.Select(d => d.ToGetDepartmentDto());
        }

        public async Task<IEnumerable<GetDepartmentDetailsDto>> GetAllWithDetailsAsync()
        {
            var depts = await DeptRepo.GetAllAsync(d => d.Include(d => d.Students));
            return depts.Select(d => d.ToGetDepartmentDetailsDto());
        }

        public async Task<GetDepartmentDto> GetByIdAsync(int Id)
        {
            var dept = await DeptRepo.GetByIdAsync(Id);
            if (dept == null)
                throw new NotFoundException("No department with this Id is found");
            return dept.ToGetDepartmentDto();

        }

        public async Task<GetDepartmentDetailsDto> GetByIdWithDetailsAsync(int Id)
        {
            var dept = await DeptRepo.GetByIdWithDetailsAsync(Id);
            if (dept == null)
                throw new NotFoundException("No department with this Id is found");
            return dept.ToGetDepartmentDetailsDto();
        }

        public async Task UpdateAsync(UpdateDepartmentDto departmentDto)
        {
            var dept = await DeptRepo.GetByIdAsync(departmentDto.DeptId);
            if (dept == null)
                throw new NotFoundException("Department with this Id is not found");
            dept.FromUpdateDepartmentDto(departmentDto);
            await DeptRepo.UpdateAsync(dept);
        }


    }
}
