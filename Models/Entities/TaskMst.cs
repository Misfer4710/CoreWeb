using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;

namespace CoreWeb.Models.Entities
{
    public class TaskMst
    {
        // public Guid Id { get; set; }
        [Key]
        public required int Task_Id { get; set; }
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
