using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CoreWeb.Data
{
    public class ApplicationDBContextFactory
        : IDesignTimeDbContextFactory<ApplicationDBContext>
    {
        public ApplicationDBContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDBContext>();

            optionsBuilder.UseSqlServer(
                "Server=NITRO\\SQLEXPRESS;Database=ToDo;Trusted_connection=true;TrustServerCertificate=true;");

            return new ApplicationDBContext(optionsBuilder.Options);
        }
    }
}
