using EF_core_Assig4.inheritance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_core_Assig4.context
{
    internal class InheritanceContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database=user_DataBase; Trusted_Connection=True; TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<student>()
            //    .HasBaseType<user>();
            //modelBuilder.Entity<professor>()
            //    .HasBaseType<user>();

            modelBuilder.Entity<student>().ToTable("student");
            modelBuilder.Entity<professor>().ToTable("professor");

        }

        public DbSet<user> users { get; set; }
        public DbSet<student> students { get; set; }
        public DbSet<professor> professors { get; set; }
    }
}
