using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Profiles
    {
        public int ProfilesId { get; set; }
        public string Biography { get; set; }
        public string WebsiteUrl { get; set; }
        public string LogoUrl { get; set; }
    }
}

//protected override void OnModelCreating(ModelBuilder modelBuilder)
//{
//    modelBuilder.Entity<Attendees>(En =>
//    {
//        En.ToTable("Attendees").HasKey(E => E.AttendeeId);  
//        En.Property(E=>E.FullName).HasColumnType("Varchar")
//        .HasMaxLength(50);

//    });
//}
//ModelBuilder
