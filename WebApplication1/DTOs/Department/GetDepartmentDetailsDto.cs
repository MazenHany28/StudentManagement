using System.ComponentModel.DataAnnotations;
using WebApplication1.Entities;

namespace WebApplication1.DTOs.Department
{
    public class GetDepartmentDetailsDto
    {
        public int DeptId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Manager { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int StudentsNumber { get; set; }
        public string color {  get; set; } = string.Empty;
        public string message {  get; set; } = string.Empty;
    }
}
