using Microsoft.EntityFrameworkCore;

public class EmployeeApiContext(DbContextOptions<EmployeeApiContext> options) : DbContext(options)
{
    public DbSet<EmployeeApi.Models.Employee> Employee { get; set; } = default!;
}
