using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorHttpClientServices.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorHttpClientServices.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<Regency> Regencies { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<Village> Villages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}