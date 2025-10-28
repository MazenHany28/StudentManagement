using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WebApplication1.Entities;

namespace WebApplication1.DTOs.Students
{
    public class UpdateStudentDto
    {
        
        public int Ssn { get; set; }
      
        [StringLength(50, MinimumLength = 3), MinLength(3)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [Range(18, 24)]
        public int Age { get; set; }
        [RegularExpression("^[a-zA-Z]{2,30}$"
            , ErrorMessage = "Must Consist of characters only")]
        public string Address { get; set; } = string.Empty;
        [RegularExpression(@"^.+\.(jpg|png)$"
             , ErrorMessage = "Not A Valid image file format")]
        public string Image { get; set; } = string.Empty;
        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Gender Gender { get; set; }
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        //Foreign Key
        public int DeptId { get; set; }

    }
}
