using System.Text.Json.Serialization;
using WebApplication1.Entities;

namespace WebApplication1.DTOs.Students
{
    public class GetStudentDto
    {

        public int Ssn { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Address { get; set; } = string.Empty;
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Gender Gender { get; set; }


    }
}
