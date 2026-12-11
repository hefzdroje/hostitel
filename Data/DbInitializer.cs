using Microsoft.EntityFrameworkCore;

namespace BlazorServerAplikace.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        // Automaticky vytvoří databázi nebo aplikuje chybějící migrace
        context.Database.Migrate();

        // Pokud už v tabulce nějaké produkty jsou, nebudeme nic vkládat
        if (context.Produkty.Any())
        {
            return; 
        }

        // Definice počátečních testovacích dat
        var pocatecniProdukty = new List<Produkt>
        {
//            new Produkt { Nazev = "Notebook Pro 10", Cena = 24999.00m },
//            new Produkt { Nazev = "Bezdrátová myš", Cena = 890.00m },
//            new Produkt { Nazev = "4K Monitor 27\"", Cena = 7450.00m }
//
            new Produkt { Weby = "web_1", Razory = "Notebook Pro 10" },
            new Produkt { Weby = "web_2", Razory = "Myška" },
            new Produkt { Weby = "web_3", Razory = "Monitor" }
        };

        // Vložení dat a uložení změn do databáze
        context.Produkty.AddRange(pocatecniProdukty);
        context.SaveChanges();
    }
}
