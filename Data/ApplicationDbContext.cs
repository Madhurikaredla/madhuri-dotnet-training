using Microsoft.EntityFrameworkCore;
using SampleApp.Api.Models;

namespace SampleApp.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {}
    public DbSet<Customer> Customers { get; set; }
}
