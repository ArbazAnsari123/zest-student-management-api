using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
namespace StudentManagementAPI
{
    

        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

            public DbSet<Student> Students { get; set; }
        }
    }
