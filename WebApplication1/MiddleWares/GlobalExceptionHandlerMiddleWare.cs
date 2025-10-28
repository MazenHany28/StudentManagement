using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Diagnostics;
using System.Net;
using WebApplication1.Exceptions;

namespace WebApplication1.MiddleWares
{
    public class GlobalExceptionHandlerMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleWare> _logger;
             
        public GlobalExceptionHandlerMiddleWare(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
             }

        public async Task InvokeAsync(HttpContext context) {

            try
            {
                await _next(context);
            }
            catch (Exception ex) {
                _logger.LogError($"an exception occured, {ex.Message}");
                await HandleExceptionAsync(context, ex);
            }
        }

        public async Task HandleExceptionAsync(HttpContext context , Exception exception) {

            var response = context.Response;
            var statuscode = HttpStatusCode.InternalServerError;
            string message = "An unexcpected error occured";

            if (exception is NotFoundException) { 
            statuscode = HttpStatusCode.NotFound;
                message = "Resource Not Found";
            }

            else if (exception is ValidationException)
            {
                statuscode = HttpStatusCode.BadRequest;
                message = "Data is Invalid";
            }

            response.StatusCode = (int)statuscode;
            response.ContentType = "application/json";

            var responsebody = new
            {
                error = message,
                status = statuscode
            };

            await response.WriteAsJsonAsync(responsebody);

        }
    }
}
