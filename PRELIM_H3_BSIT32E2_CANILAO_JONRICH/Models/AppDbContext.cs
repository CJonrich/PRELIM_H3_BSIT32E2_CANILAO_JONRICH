using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PRELIM_H3_BSIT32E2_CANILAO_JONRICH.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tanker> Tankers { get; set; }
    public virtual DbSet<Compartment> Compartments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. 
        => optionsBuilder.UseSqlite("Data Source=tanker.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
