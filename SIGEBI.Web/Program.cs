using Microsoft.EntityFrameworkCore;
using SIGEBI.IOC;
using SIGEBI.Persistence.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SIGEBIContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SIGEBIConnection")));

builder.Services.AddSIGEBIDependencies();

builder.Services.AddControllersWithViews();

var app = builder.Build();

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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
