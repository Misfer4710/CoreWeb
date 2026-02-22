using CoreWeb.Data;
using CoreWeb.Models;
using CoreWeb.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksAPIController : ControllerBase
    {
        private readonly ApplicationDBContext db;

        public TasksAPIController(ApplicationDBContext db)
        {
            this.db = db;
        }

        [HttpPost("TaskSave")]
        public IActionResult TaskSave(AddTasksDTO addTask)
        {
            try
            {
                var TaskId = db.Tasks_Mst.Max(e => (int?)e.Task_Id ?? 0) + 1;

                var TaskEntity = new TaskMst()
                {
                    Task_Id = TaskId,
                    Task_UserId = addTask.Task_UserId,
                    Task_Status = addTask.Task_Status,
                    Task_Priority = addTask.Task_Priority,
                    Task_Title = addTask.Task_Title,
                    Task_Type = addTask.Task_Type,
                    Task_Description = addTask.Task_Description,
                    Task_StartDate = addTask.Task_StartDate,
                    Task_TimeTaken = addTask.Task_TimeTaken,
                    Task_DueDate = addTask.Task_DueDate
                };

                db.Tasks_Mst.Add(TaskEntity);
                db.SaveChanges();

                return Ok(new { Status = true, Message = "Task Added Successfully!!" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("TasksGet")]
        public IActionResult TasksGet(int userId)
        {
            //var tasks = db.Tasks_Mst.Where(t => t.Task_UserId == userId).ToList();

            var tasks = (from t in db.Tasks_Mst
                         where t.Task_UserId == userId
                         select new
                         {
                             t.Task_Id,
                             t.Task_UserId,
                             t.Task_Status,
                             t.Task_Priority,
                             t.Task_Title,
                             t.Task_Type,
                             t.Task_Description,
                             t.Task_StartDate,
                             t.Task_TimeTaken,
                             t.Task_DueDate
                         }).ToList();

            return Ok(new { Status = true, Message = "Tasks Retrieved Successfully!!", Data = tasks });


        }
    }
}
