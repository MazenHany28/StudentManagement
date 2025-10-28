using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.DTOs.Students;
using WebApplication1.Entities;
using WebApplication1.Services;
namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService studentService;
        public StudentsController(IStudentService _studentService)
        {
            studentService = _studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() { 
        var students= await studentService.GetAllWithDetailsAsync();
        return Ok(new { students= students, message="Found All Students"});
        }

        [HttpGet("{Ssn:int}")]
        public async Task<IActionResult> GetById(int Ssn) {
            var student = await studentService.GetByIdWithDetailsAsync(Ssn);
            return Ok(new { student = student, message = "Student found" });
        }

        [HttpGet("{Name:alpha}")]
        public async Task<IActionResult> GetByName(string  Name)
        {
            var students = await studentService.GetByNameWithDetailsAsync(Name);
            return Ok(new { students = students, message = "Students found" });
        }

        [HttpPost]
        [EnableCors("RestrictEdit")]
        public async Task<IActionResult> Add(AddStudentDto student) {

            var addedSsn = await studentService.AddAsync(student);
            return CreatedAtAction(nameof(GetById), new { Ssn = addedSsn },student);
        }

        [HttpPut]
        [EnableCors("RestrictEdit")]
        public async Task<IActionResult> Edit(UpdateStudentDto student) {
            await studentService.UpdateAsync(student);
            return Ok(new {message= "Student Updated Successfully" });
        }

        [HttpDelete("{Ssn}")]
        [EnableCors("RestrictEdit")]
        public async Task<IActionResult> Delete(int Ssn) {
            var student = await studentService.DeleteByIdAsync(Ssn);
            return Ok(new {DeletedStudent= student, message="Student is Deleted"});

        }



    }
}
