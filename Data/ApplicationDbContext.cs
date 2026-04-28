using Microsoft.EntityFrameworkCore;
using WokhaConflictPortal.Models;

namespace WokhaConflictPortal.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ConflictReport> ConflictReports => Set<ConflictReport>();
}
