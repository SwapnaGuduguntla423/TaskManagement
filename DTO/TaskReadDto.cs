namespace TaskManagement.DTO
{
    public class TaskReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; } 
        public string Status { get; set; }

        public string CreatedByUserId { get; set; }
        public string AssignedToUserId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
