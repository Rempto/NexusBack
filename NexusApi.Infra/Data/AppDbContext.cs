using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Reflection;
using System.Text;

namespace NexusApi.Infra.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : Microsoft.AspNetCore.Identity.EntityFrameworkCore.IdentityDbContext<User, IdentityRole, string>(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().Property(e => e.Id).ValueGeneratedOnAdd();
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<Trip>()
            //    .HasOne(t => t.TripJourneyOutward)
            //    .WithOne(t => t.TripOutward)
            //    .HasForeignKey<TripJourney>(tj => tj.TripOutwardId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //modelBuilder.Entity<Trip>()
            //    .HasOne(t => t.TripJourneyBack)
            //    .WithOne(t => t.TripBack)
            //    .HasForeignKey<TripJourney>(tj => tj.TripBackId)
            //    .OnDelete(DeleteBehavior.Cascade);

        }

        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<TaskTag> TaskTags { get; set; }
        public virtual DbSet<Tag> Tags { get; set; }
        public virtual DbSet<Domain.Entities.Task> Tasks { get; set; }


    }

}
