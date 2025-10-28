using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.RegularExpressions;
using WebApplication1.DTOs.Department;
using WebApplication1.Entities;

namespace WebApplication1.Filters
{
        public class LocationActionFilter:ActionFilterAttribute
        {

            public override void OnActionExecuting(ActionExecutingContext context)
            {
                var dept = context.ActionArguments["department"] as AddDepartmentDto;
                if (dept == null) {
                    context.ModelState.AddModelError("body", "No department is passed in the body of the request");
                    context.Result= new BadRequestObjectResult(context.ModelState);
                    return;
                }     
                var location = dept.Location;
                Regex locationregex = new Regex("^(EG|USA)$");
                if (location == null || !locationregex.IsMatch(location)) {
                    context.ModelState.AddModelError("location", "Location Must be either USA or EG");
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
            }


       
        }
}
