using CoreWeb.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreWeb.Data
{
    public class ApplicationDBContext : DbContext
    {

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
     : base(options)
        {
        }


        public DbSet<User> Users { get; set; }
        public DbSet<TaskMst> Tasks_Mst { get; set; }



    }
}
