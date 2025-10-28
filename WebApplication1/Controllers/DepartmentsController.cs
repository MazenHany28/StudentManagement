using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.Department;
using WebApplication1.Filters;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthorResultFilter]
  
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService departmentService;

        public DepartmentsController(IDepartmentService _departmentService)
        {
            departmentService= _departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var depts = await departmentService.GetAllWithDetailsAsync();
            return Ok(new { departments = depts, message = "Found All Departments" });
        }

        [HttpGet("{DeptId:int}")]
        public async Task<IActionResult> GetById(int DeptId)
        {
            var dept = await departmentService.GetByIdWithDetailsAsync(DeptId);
            return Ok(new { department = dept, message = "department found" });
        }

        //Departments/api/Add/V1
        [HttpPost("Add/V1")]
        [EnableCors("RestrictEdit")]
        public async Task<IActionResult> AddV1(AddDepartmentDto department)
        {

            var addedId = await departmentService.AddAsync(department);
            return CreatedAtAction(nameof(GetById), new { DeptId = addedId }, department);
        }

        //Departments/api/Add/V2
        //Action Filter (USA/EG)
        [LocationActionFilter]
        [HttpPost("Add/V2")]
        [EnableCors("RestrictEdit")]
        public async Task<IActionResult> AddV2(AddDepartmentDto department)
        {

            var addedId = await departmentService.AddAsync(department);
            return CreatedAtAction(nameof(GetById), new { DeptId = addedId }, department);
        }

        [HttpPut]
        [EnableCors("RestrictEdit")]
        public async Task<IActionResult> Edit(UpdateDepartmentDto department)
        {
            await departmentService.UpdateAsync(department);
            return Ok(new { message = "department Updated Successfully" });
        }

        [HttpDelete("{DeptId:int}")]
        [EnableCors("RestrictEdit")]
        public async Task<IActionResult> Delete(int DeptId)
        {
            var department = await departmentService.DeleteByIdAsync(DeptId);
            return Ok(new { DeletedStudent = department, message = "department is Deleted" });

        }


    }
}
