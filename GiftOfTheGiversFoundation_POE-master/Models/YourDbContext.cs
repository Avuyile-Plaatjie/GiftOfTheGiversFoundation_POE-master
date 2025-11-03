using Microsoft.EntityFrameworkCore;
using DisasterAlleviation.Models;

namespace DisasterAlleviation.Data
{
    public class YourDbContext : DbContext   
    {
        public YourDbContext(DbContextOptions<YourDbContext> options)
            : base(options)
        {
        }

        public DbSet<IncidentReport> IncidentReports { get; set; }
    }
}
