using Microsoft.EntityFrameworkCore;
using WorldAPI.Model;

namespace WorldAPI.Data
{
    public class ApplicationDbContext:DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Country> Countries { get; set; }
        
        public DbSet<States> States { get; set; }
        public DbSet<Student> StudentList { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<States>()
                .HasOne(s => s.Country)          // States → Country
                .WithMany()                      // Country → Many States
                .HasForeignKey(s => s.CountryId) // FK column
                .IsRequired()                    // CountryId MUST
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
