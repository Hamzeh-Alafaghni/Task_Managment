using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.Dtos.Tasks
{
    public class TaskIdRequestDto
    {
        [FromRoute(Name = "id")]
        public long Id { get; set; }
    }
}
