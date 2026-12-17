using System;
using Microsoft.EntityFrameworkCore;

namespace Backend.Model;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Person> People { get; set; }

}
