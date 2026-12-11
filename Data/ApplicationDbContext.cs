using Microsoft.EntityFrameworkCore;

namespace BlazorServerAplikace.Data; // <-- Přidejte tento řádek

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Produkt> Produkty { get; set; }
}
