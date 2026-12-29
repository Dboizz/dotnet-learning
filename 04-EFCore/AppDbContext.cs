using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
public class AppDbContext : DbContext {
    public DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(
            @"Server=DESKTOP-UBV2GQI\MSSQLSERVER01;Database=WarehouseDb;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
}

class Program {
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("WarehouseApp");
    }
}
