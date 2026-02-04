using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace EmployeesWebApp.Web.Data;

public sealed class AppDbContext : DbContext
{
    public DbSet<Employees> EmployeeDetails { get; init; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "database=TestAppMain;server=localhost;user id=sa;password=Server@1;TrustServerCertificate=true;");
        base.OnConfiguring(optionsBuilder);
    }
}