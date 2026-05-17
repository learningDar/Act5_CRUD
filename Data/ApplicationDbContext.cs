using Microsoft.EntityFrameworkCore;
using Act5_CRUD.Models.Entities;

namespace Act5_CRUD.Data
{
    public class ApplicationDbContext : DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Account> Accounts { get; set; }
    }
}
