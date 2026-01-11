using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using MedicalApp.Areas.Identity.Data;
using System.Configuration;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddDefaultIdentity<MedicalAppContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("MedicalAppContext") ?? throw new InvalidOperationException("Connection string 'MedicalAppContext' not found.")));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MedicalAppDbContext>(options =>
               options.UseSqlServer(connectionString));


builder.Services.AddIdentity<MedicalAppUser, IdentityRole>()
                .AddEntityFrameworkStores<MedicalAppDbContext>()
                .AddDefaultTokenProviders().AddDefaultUI();

//builder.Services.AddDefaultIdentity<MedicalAppUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddEntityFrameworkStores<MedicalAppDbContext>();

//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication(); ;

app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
    endpoints.MapRazorPages();
});

app.MapRazorPages();
app.Run();
