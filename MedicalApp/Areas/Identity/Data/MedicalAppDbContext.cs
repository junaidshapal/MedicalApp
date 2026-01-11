using MedicalApp.Areas.Identity.Data;
using MedicalApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MedicalApp.Areas.Identity.Data;

public class MedicalAppDbContext : IdentityDbContext<MedicalAppUser>
{
    public MedicalAppDbContext(DbContextOptions<MedicalAppDbContext> options)
        : base(options)
    {
    }
    public DbSet<MedicalApp.Models.Doctor> Doctors { get; set; } = default!;
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Appointment> Appointments { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }
}
