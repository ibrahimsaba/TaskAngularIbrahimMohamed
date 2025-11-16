using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LastITI.Models;

namespace LastITI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<LastITI.Models.Student> Student { get; set; } = default!;
        public DbSet<LastITI.Models.Department> Department { get; set; } = default!;
    }
}
