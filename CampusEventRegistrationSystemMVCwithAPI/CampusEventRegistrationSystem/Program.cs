
using CampusEventRegistrationSystem.Data;
using CampusEventRegistrationSystem.Exporters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

// Register DbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);


#region api connect 
builder.Services.AddHttpClient("CampusEventAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7217/");
});


#endregion


builder.Services.AddScoped<CsvRegistrationExporter>();
builder.Services.AddScoped<JsonRegistrationExporter>();
builder.Services.AddScoped<XmlRegistrationExporter>();

var app = builder.Build();

// Configure HTTP request pipeline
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
     //pattern: "{controller=Home}/{action=Index}/{id?}");
     pattern: "{controller=Events}/{action=Index}/{id?}");

app.Run();
