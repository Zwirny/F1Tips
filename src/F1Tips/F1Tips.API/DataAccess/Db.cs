using F1Tips.API.DataAccess.Model;
using Microsoft.EntityFrameworkCore;

namespace F1Tips.API.DataAccess;

public class Db : DbContext
{
    public Db(DbContextOptions<Db> options) : base(options)
    {
        Database.EnsureCreated();
    }
    public DbSet<Race> Races { get; set; }
    public DbSet<RaceResult> RaceResults { get; set; }
    public DbSet<Tip> Tips { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }

    /// <summary>
    /// Adds default roles
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = Policies.User },
            new Role { Id = 2, Name = Policies.Admin }
            );
    }
}
