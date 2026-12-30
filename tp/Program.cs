// Point d'entrée de l'application : configuration des services, puis du pipeline HTTP, puis démarrage.
using Microsoft.EntityFrameworkCore;
using tp.Models;
using tp.Services;

var builder = WebApplication.CreateBuilder(args);   // prépare l'application (lit appsettings.json, etc.)

// Chaîne de connexion à SQL Server (dans appsettings.json -> ConnectionStrings:tpContext)
var connectionString = builder.Configuration.GetConnectionString("tpContext") ?? throw new InvalidOperationException("Connection string 'tpContext' not found.");

// ----- 1) Enregistrement des services (injection de dépendances) -----
builder.Services.AddDbContext<tpContext>(options => options.UseSqlServer(connectionString));   // la base de données (Scoped : une par requête)
builder.Services.AddRazorPages();                                                              // active les Razor Pages

// Services de l'application
builder.Services.AddScoped<OrderService>();         // commandes (Scoped : un objet par requête HTTP)
builder.Services.AddHttpClient<OmdbService>();      // API OMDb (avec un HttpClient fourni)
builder.Services.AddHttpClient<EmailService>();     // emails via EmailJS (avec un HttpClient fourni)
// Le panier (CartService) est une classe statique : il lit/écrit le cookie "RpMovie.Cart".

var app = builder.Build();   // construit l'application

// ----- 2) Au démarrage : migrations + films de départ -----
using (var scope = app.Services.CreateScope())   // scope = "fausse requête" pour obtenir les services Scoped
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

// ----- 3) Pipeline HTTP (middlewares, exécutés dans l'ordre pour chaque requête) -----
if (!app.Environment.IsDevelopment())   // en production seulement
{
    app.UseExceptionHandler("/Error");   // page d'erreur propre au lieu du détail technique
    app.UseHsts();                       // force le navigateur à utiliser HTTPS
}

app.UseHttpsRedirection();   // redirige http -> https
app.UseRouting();            // trouve quelle page correspond à l'URL
app.UseAuthorization();      // vérifie les autorisations (aucune règle ici)

app.MapStaticAssets();                      // fichiers CSS / JS / images (wwwroot)
app.MapRazorPages().WithStaticAssets();     // associe les URL aux pages (Pages/...)

app.Run();   // démarre le serveur web
