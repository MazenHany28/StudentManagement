namespace WebApplication1.DTOs.Department
{
    public class GetDepartmentDto
    {

        public int DeptId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Manager { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;


    }
}
