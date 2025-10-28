using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace WebApplication1.Entities
{
    public enum Gender:byte {M,F}
    
    
    public class Student:IEntity
    {
        [Key]
        public int Ssn { get; set; }
        //[Display(Name = "Full name")]
        //[JsonPropertyName("Full name")]
        [StringLength(50, MinimumLength = 3), MinLength(3)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [Range(18, 24)]
        public int Age { get; set; }
        [RegularExpression("^[a-zA-Z]{2,30}$"
            ,ErrorMessage = "Must Consist of characters only")]
        public string Address { get; set; }=string.Empty;
        [RegularExpression(@"^.+\.(jpg|png)$"
             ,ErrorMessage ="Not A Valid image file format")]
        public string Image { get; set; } = string.Empty;
        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Gender Gender { get; set; }
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        //Foreign Key
        public int DeptId { get; set; }

        //nav prop
        public Department? Department { get; set; }
    }
}   
