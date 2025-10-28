using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WebApplication1.Entities;
using WebApplication1.Services;

namespace WebApplication1.Validators
{
    public class UniqueDeptAttribute : ValidationAttribute
    {
        protected override  ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var departmentservice = validationContext.GetService<IDepartmentService>()!;
            var name = value as string;
            var departments = departmentservice.GetAllAsync().Result;
            
            if (String.IsNullOrWhiteSpace(name)) {
                return new ValidationResult("Department Must have a name");
            }
            
            if (departments.Any(d => d.Name.Equals(name,StringComparison.OrdinalIgnoreCase))) {
                return new ValidationResult("there is already a department with this name");
            }

            return ValidationResult.Success;
        }
    }
}
