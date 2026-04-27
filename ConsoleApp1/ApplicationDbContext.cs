using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using ConsoleApp1.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp1.Models

{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=G_NET_9_EF01;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Attendees>(entity =>
            {
                entity.ToTable("Attendees").HasKey(e => e.AttendeeId);
                entity.Property(e => e.FullName).HasColumnType("Varchar").HasMaxLength(50);
            });
            //modelBuilder.Entity<Attendees>(
            //    entity =>
            //    {
            //        entity.HasMany(e => e.Registrations)
            //        .WithOne(r => r.Attendee)
            //        .HasForeignKey(r => r.AttendeeId);
            //    });
            //    modelBuilder.Entity<Events>(
            //        entity =>
            //    {
            //        entity.HasMany(e => e.Registrations)
            //        .WithOne(r => r.Event)
            //        .HasForeignKey(r => r.EventId);
            //    });
            //modelBuilder.Entity<Events>(
            //    entity =>
            //    {
            //        entity.HasOne(e => e.Organizer)
            //        .WithMany(o => o.Events)
            //        .HasForeignKey(e => e.OrganizerId);
            //    });


            //modelBuilder.Entity<Events>(    
            //    entity =>
            //    {
            //        entity.HasOne(e => e.Badge)
            //        .WithOne(b => b.Event)
            //        .HasForeignKey<Badges>(b => b.EventId);
            //    });
            //modelBuilder.Entity<Events>(
            //    entity =>
            //    {
            //        entity.HasOne(e => e.Profile)
            //        .WithOne(p => p.Event)
            //        .HasForeignKey<Profiles>(p => p.EventId);
            //    });
            //modelBuilder.Entity<Events>(
                    
            //    entity =>
            //    {
            //        entity.HasMany(e => e.Attendees)
            //        .WithMany(a => a.Events)
            //        .UsingEntity<Registrations>(
            //            j => j.HasOne(r => r.Attendee).WithMany().HasForeignKey(r => r.AttendeeId),
            //            j => j.HasOne(r => r.Event).WithMany().HasForeignKey(r => r.EventId),
            //            j =>
            //            {
            //                j.HasKey(r => r.RegistrationId);
            //                j.Property(r => r.RegistrationDate).HasDefaultValueSql("GETDATE()");
            //            });
            //    });


        }


          
                
            
              

        public DbSet<Attendees> Attendees { get; set; }
        public DbSet<Events> Events { get; set; }
        public DbSet<Organizers> Organizers { get; set; }
        public DbSet<Profiles> Profiles { get; set; }
        public DbSet<Badges> Badges { get; set; }
        public DbSet<Registrations> Registrations { get; set; }

    }
}

