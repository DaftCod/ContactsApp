using ContactsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactsApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Contact> Contacts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>().HasData(
            new Contact { Id = 1, Name = "Alice Johnson", MobilePhone = "+1 (555) 123-4567", JobTitle = "Software Engineer", BirthDate = new DateOnly(1990, 3, 15) },
            new Contact { Id = 2, Name = "Bob Smith", MobilePhone = "+1 (555) 987-6543", JobTitle = "Product Manager", BirthDate = new DateOnly(1985, 7, 22) },
            new Contact { Id = 3, Name = "Carol White", MobilePhone = "+1 (555) 456-7890", JobTitle = "UX Designer", BirthDate = new DateOnly(1993, 11, 5) }
        );
    }
}
