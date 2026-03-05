using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Models
{
    public class TaskItem
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Pending";

        // Assignment
        public string? CreatedByUserId { get; set; }
        public string? AssignedToUserId { get; set; }

     


        // Auditing
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }

        // Soft delete
        public bool IsDeleted { get; set; } = false;
    }
}