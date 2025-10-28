using System.Drawing;
using WebApplication1.DTOs.Department;
using WebApplication1.DTOs.Students;
using WebApplication1.Entities;

namespace WebApplication1.Mappers
{
    public static class DepartmentExtension
    {

        public static GetDepartmentDetailsDto ToGetDepartmentDetailsDto(this Department department) { 
        
            var dto = new GetDepartmentDetailsDto();

            dto.Name = department.Name;
            dto.Manager = department.Manager;
            dto.Location=department.Location;  
            dto.DeptId=department.DeptId;
            dto.StudentsNumber=department.Students?.Count()??0;
            if (dto.StudentsNumber > 2) {
                dto.color = "red";
                dto.message = "Overload";
            }
            else {
                dto.color = "green";
                dto.message = "We Need More Students";
            }
            return dto;
                   }


        public static GetDepartmentDto ToGetDepartmentDto(this Department department)
        {

            var dto = new GetDepartmentDto();

            dto.Name = department.Name;
            dto.Manager = department.Manager;
            dto.Location = department.Location;
           dto.DeptId= department.DeptId;
            return dto;
        }

        public static Department ToDepartment(this AddDepartmentDto dto) {

            var department = new Department();

            department.Name = dto.Name;
            department.Manager = dto.Manager;
            department.Location = dto.Location;

            return department;
        
        }


        public static Department ToDepartment(this UpdateDepartmentDto dto)
        {

            var department = new Department();

            department.DeptId= dto.DeptId;
            department.Name = dto.Name;
            department.Manager = dto.Manager;
            department.Location = dto.Location;

            return department;

        }

        public static void FromUpdateDepartmentDto(this Department dept, UpdateDepartmentDto dto)
        {
            dept.DeptId = dto.DeptId;
            dept.Name = dto.Name;
            dept.Manager = dto.Manager;
            dept.Location = dto.Location;
        }


        public static AddDepartmentDto ToAddDepartmentDto(this Department department)
        {

            return new AddDepartmentDto()
            {
                Name = department.Name,
                Manager = department.Manager,
                Location = department.Location,
            };

        }
    }
}
