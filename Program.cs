using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ParcelTrack.Data;
using ParcelTrack.Middleware;
using ParcelTrack.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ParcelTrackDb")));

// EF Core: any controller that asks for an AppDbContext gets one,
// connected to the database named in appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ParcelTrackDb")));

// Identity: user accounts and roles, stored through AppDbContext.
// RequireConfirmedAccount = false: this app can't send email.
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

// Delivery Fee Service
builder.Services.AddScoped<
    IDeliveryFeeCalculator,
    DeliveryFeeCalculator>();


// A policy: "CanManageParcels" = Admin or Staff.
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],

                ValidateAudience = true,
                ValidAudience = builder.Configuration["Jwt:Audience"],

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]!))
            };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageParcels", policy =>
    {
        policy.AuthenticationSchemes.Add(
            JwtBearerDefaults.AuthenticationScheme);

        policy.RequireRole("Admin", "Staff");
    });

    options.AddPolicy("AdminOnlyApi", policy =>
    {
        policy.AuthenticationSchemes.Add(
            JwtBearerDefaults.AuthenticationScheme);

        policy.RequireRole("Admin");
    });
});

var app = builder.Build();
builder.Services.AddScoped<IDeliveryFeeCalculator,DeliveryFeeCalculator>()
// Start-up seed: the roles and the two demo accounts. A scope, because there is no request yet.
using (IServiceScope scope = app.Services.CreateScope())
{
    await RoleSeed.Run(scope.ServiceProvider, app.Configuration);
}

// Configure the HTTP request pipeline.


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    // Our custom request logging middleware
    app.UseMiddleware<RequestLoggingMiddleware>();

    app.UseRouting();

    // Who are you? first, then: are you allowed? The order matters.
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    // The Register, Log in and Log out pages come with the Identity.UI package.
    app.MapRazorPages();

    app.Run();
}
