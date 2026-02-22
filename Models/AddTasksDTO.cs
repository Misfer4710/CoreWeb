namespace CoreWeb.Models
{
    public class AddTasksDTO
    {
        public required int Task_UserId { get; set; }
        public required int Task_Status { get; set; }
        public required int Task_Priority { get; set; }
        public required string Task_Title { get; set; }
        public required string Task_Type { get; set; }
        public required string Task_Description { get; set; }
        public required DateTime Task_StartDate { get; set; }
        public required DateTime Task_TimeTaken { get; set; }
        public DateTime? Task_DueDate { get; set; }
    }
}
