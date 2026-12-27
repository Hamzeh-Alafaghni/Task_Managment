using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Dtos.Tasks
{
    public class UpdateTaskDto
    {
        [Required]
        public long Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateTime FromDate { get; set; }

        [Required]
        public DateTime ToDate { get; set; }

        [Required]
        public long StatusId { get; set; }
    }
}
