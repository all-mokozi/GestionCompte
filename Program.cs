using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DevoirC_.DevoirCDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add services to the container.
builder.Services.AddControllersWithViews();

// Register application services
builder.Services.AddScoped<DevoirC_.Services.ITransactionService, DevoirC_.Services.impl.TransactionService>();
builder.Services.AddScoped<DevoirC_.Services.ICompteService, DevoirC_.Services.impl.CompteService>();

// Register DbContext if not already configured externally


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var compteService = scope.ServiceProvider.GetRequiredService<DevoirC_.Services.ICompteService>();
    await compteService.GenerateAsync();
}



if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
   
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Compte}/{action=Index}/{id?}");

app.Run();
