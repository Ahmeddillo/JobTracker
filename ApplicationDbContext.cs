using Microsoft.EntityFrameworkCore;
using JobTracker.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace JobTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<JobApplication> JobApplications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            modelBuilder.Entity<JobApplication>().HasData(
                new JobApplication
                {
                    Id = 1,
                    CompanyName = "Tech Corp",
                    Position = "Junior Developer",
                    AppliedDate = DateTime.Now.AddDays(-5),
                    Status = Enums.ApplicationStatus.Applied,
                    Notes = "CV sent, waiting for response"
                },
                new JobApplication
                {
                    Id = 2,
                    CompanyName = "Startup XYZ",
                    Position = "Full Stack Developer",
                    AppliedDate = DateTime.Now.AddDays(-10),
                    Status = Enums.ApplicationStatus.Interview,
                    Notes = "Technical interview on May 15th"
                }
            );
        }
    }
}
