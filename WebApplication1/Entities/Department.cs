using System.ComponentModel.DataAnnotations;
using WebApplication1.Validators;

namespace WebApplication1.Entities
{
    public class Department:IEntity
    {
        [Key]
        public int DeptId { get; set; }
        //Custom Validation attribute
        [UniqueDept]
        [Required]
        public string Name { get; set; } = string.Empty;  
        //Only Letters
        [RegularExpression("^[a-zA-Z]{3,15}$",ErrorMessage ="Manager Name should consist of at least three characters and 15 characters as maximum (Letters Only)")]
        public string Manager {  get; set; }=string.Empty;
        //Action Filter
        public string Location { get; set; }=string.Empty;

        //nav prop
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();

    }
}
