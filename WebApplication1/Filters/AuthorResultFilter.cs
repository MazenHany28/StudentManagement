using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.Filters
{
    public class AuthorResultFilter:ResultFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            context.HttpContext.Response.Headers.Append("author", context.HttpContext.Request.Host.ToString());
        }
    }
}
