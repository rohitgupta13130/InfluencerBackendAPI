using InternifyWebAPI.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;


namespace WebAPIApplication.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<StudentsLead> StudentsLeads { get; set; }
        //public DbSet<Logs> Logs { get; set; }
        public DbSet<Professions> Professions { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrderStatus> OrderStatus { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<UserType> UserTypes { get; set; }

      

    }


}
