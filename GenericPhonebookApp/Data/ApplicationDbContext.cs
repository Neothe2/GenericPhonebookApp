// Standard db context

using GenericPhonebookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GenericPhonebookApp.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<PhonebookEntry> PhonebookEntries { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PhonebookEntry>().HasKey(p => p.id);
    }
}
