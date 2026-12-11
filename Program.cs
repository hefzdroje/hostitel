using BlazorServerAplikace;
using BlazorServerAplikace.Components;
using Microsoft.EntityFrameworkCore;
using BlazorServerAplikace.Data; // <-- PŘIDEJTE TENTO ŘÁDEK

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<RuntimeComponentCompiler>();     


// Načtení připojovacího řetězce
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//// Registrace DbContextu (pro Blazor Server se doporučuje AddDbContextFactory)
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

//builder.Services.AddDbContextFactory<AppDbContext>(options =>
//    options.UseSqlite("Data Source=Aplikace.db"));

//builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
//    options.UseSqlite("Data Source=Aplikace.db"));




//    options.UseSqlServer(connectionString));



var app = builder.Build();


/*
// --- AUTOMATICKÉ NAPLNĚNÍ DATABÁZE PŘI STARTU ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        DbInitializer.Seed(context);
    }
    catch (Exception ex)
    {
        // Pokud by se něco pokazilo (např. špatné připojení k DB), vypíše se chyba do konzole
        Console.WriteLine($"Chyba při inicializaci databáze: {ex.Message}");
    }
}

*/

// --- AUTOMATICKÉ NAPLNĚNÍ DATABÁZE PŘI STARTU ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // 1. Vyžádáme si továrnu (Factory), nikoliv kontext přímo
        var factory = services.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        
        // 2. Pomocí továrny vytvoříme dočasný kontext a předáme ho do Seed metody
        using var context = factory.CreateDbContext();
        
        DbInitializer.Seed(context);
    }
    catch (Exception ex)
    {
        // Pokud by se něco pokazilo (např. špatné připojení k DB), vypíše se chyba do konzole
        Console.WriteLine($"Chyba při inicializaci databáze: {ex.Message}");
    }
}





/*
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    // Zde místo "MujDbContext" napište název VAŠÍ třídy kontextu (např. ApplicationDbContext)  ApplicationDbContext.cs
    var context = services.GetRequiredService<ApplicationDbContext>(); 
    
    // Tento příkaz zkontroluje SQL Server a pokud databáze nebo tabulky neexistují, hned je vytvoří
    context.Database.EnsureCreated(); 
}
*/


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
//app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
