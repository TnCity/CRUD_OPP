using CRUD_OPP.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_OPP.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }

        public DbSet<UserReg> UserReg { get; set; }
    }
}
