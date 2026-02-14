using LewareTest.Client.Pages;
using LewareTest.Components;
using LewareTest.Components.Data;
using LewareTest.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure Data Protection to persist keys
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"/app/keys"));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

var mysqlHost = Environment.GetEnvironmentVariable("MYSQL_HOST") ?? "localhost";
var mysqlDatabase = Environment.GetEnvironmentVariable("MYSQL_DATABASE") ?? "AgentDb";
var mysqlUser = Environment.GetEnvironmentVariable("MYSQL_USER") ?? "root";
var mysqlPassword = Environment.GetEnvironmentVariable("MYSQL_ROOT_PASSWORD") ??
                    throw new InvalidOperationException("MYSQL_ROOT_PASSWORD environment variable is required");
var connectionString = $"Server={mysqlHost};Database={mysqlDatabase};User={mysqlUser};Password={mysqlPassword}";

builder.Services.AddDbContext<ProjectDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.AddScoped<AgentService>();
builder.Services.AddScoped<MessagesService>();

var app = builder.Build();

SeedProducts(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.UseStaticFiles();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(LewareTest.Client._Imports).Assembly);

app.Run();
return;

void SeedProducts(WebApplication webApplication)
{
    using var scope = webApplication.Services.CreateScope();
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ProjectDbContext>();

    context.Database.EnsureCreated();

    if (context.Products.Any())
    {
        return;
    }

    context.Products.AddRange(
        new Product
        {
            Name = "Royal Canin Adult Dog 15kg",
            Category = "Karma dla psów",
            Price = 289m,
            Description = "Premium karma dla dorosłych psów średnich ras"
        },
        new Product
        {
            Name = "Whiskas Adult Kurczak 7kg",
            Category = "Karma dla kotów",
            Price = 129m,
            Description = "Sucha karma dla dorosłych kotów z kurczakiem"
        },
        new Product
        {
            Name = "Tetra AquaSafe 500ml",
            Category = "Akwarystyka",
            Price = 45m,
            Description = "Uzdatniacz wody do akwarium, neutralizuje chlor"
        },
        new Product
        {
            Name = "Trixie Drapak XL 150cm",
            Category = "Akcesoria dla kotów",
            Price = 399m,
            Description = "Wysoki drapak z platformami i domkiem"
        },
        new Product
        {
            Name = "Kong Classic Large",
            Category = "Zabawki dla psów",
            Price = 69m,
            Description = "Wytrzymała zabawka do napełniania smakołykami"
        },
        new Product
        {
            Name = "Ferplast Klatka dla chomika",
            Category = "Gryzonie",
            Price = 189m,
            Description = "Klatka 60x40cm z wyposażeniem"
        },
        new Product
        {
            Name = "Flexi Smycz automatyczna 8m",
            Category = "Akcesoria dla psów",
            Price = 119m,
            Description = "Smycz zwijana dla psów do 50kg"
        },
        new Product
        {
            Name = "Brit Premium Kitten 8kg",
            Category = "Karma dla kotów",
            Price = 159m,
            Description = "Karma dla kociąt do 12 miesiąca życia"
        },
        new Product
        {
            Name = "JBL ProFlora CO2 Set",
            Category = "Akwarystyka",
            Price = 549m,
            Description = "Kompletny zestaw CO2 dla roślin akwariowych"
        },
        new Product
        {
            Name = "Vitapol Siano dla królików 1kg",
            Category = "Gryzonie",
            Price = 25m,
            Description = "Naturalne siano łąkowe, podstawa diety"
        }
    );
    context.SaveChanges();
}