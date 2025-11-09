using DataAccess.DAOs;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Interfaces;
using Repository.Implementations;
using Service.Interfaces;
using Service.Implementations;
using Microsoft.AspNetCore.Authentication.Cookies;
using StudentNameRazorPages.Hubs;
using Microsoft.AspNetCore.Identity; // Required for IPasswordHasher

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Configure DbContext
builder.Services.AddDbContext<FUNewsManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FUNewsManagementDB")));

// Configure Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8); // Cookie expires in 8 hours
        options.SlidingExpiration = true; // Renew cookie if half of expiration time has passed
    });

// Configure Authorization
builder.Services.AddAuthorization(options =>
{
    // Read role values from configuration
    var adminRoleValue = builder.Configuration.GetValue<int>("Roles:Admin");
    var staffRoleValue = builder.Configuration.GetValue<int>("Roles:Staff");
    var lecturerRoleValue = builder.Configuration.GetValue<int>("Roles:Lecturer");

    options.AddPolicy("AdminOnly", policy => policy.RequireRole(adminRoleValue.ToString()));
    options.AddPolicy("StaffOnly", policy => policy.RequireRole(staffRoleValue.ToString()));
    options.AddPolicy("LecturerOnly", policy => policy.RequireRole(lecturerRoleValue.ToString()));
});

// Register Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>)); // Generic Repository
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<INewsArticleRepository, NewsArticleRepository>();
builder.Services.AddScoped<INewsTagRepository, NewsTagRepository>();
builder.Services.AddScoped<ISystemAccountRepository, SystemAccountRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();

// Register Services
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<INewsArticleService, NewsArticleService>();
builder.Services.AddScoped<ISystemAccountService, SystemAccountService>();
builder.Services.AddScoped<ITagService, TagService>();

// Register PasswordHasher
builder.Services.AddSingleton<IPasswordHasher<BusinessObjects.Models.SystemAccount>, PasswordHasher<BusinessObjects.Models.SystemAccount>>();

// Add SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Must be before UseAuthorization
app.UseAuthorization();

// Seed default admin account
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var accountService = services.GetRequiredService<ISystemAccountService>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var passwordHasher = services.GetRequiredService<IPasswordHasher<BusinessObjects.Models.SystemAccount>>();

        var adminEmail = configuration["AdminAccount:Email"];
        var adminPassword = configuration["AdminAccount:Password"];
        var adminRoleValue = configuration.GetValue<int>("Roles:Admin"); // Read from config

        var adminAccount = accountService.GetAccountByEmail(adminEmail!);

        if (adminAccount == null)
        {
            var newAdminAccount = new BusinessObjects.Models.SystemAccount
            {
                AccountID = 999,
                AccountName = "Default Admin",
                AccountEmail = adminEmail,
                AccountRole = adminRoleValue,
                AccountPassword = passwordHasher.HashPassword(new BusinessObjects.Models.SystemAccount(), adminPassword!)
            };
            accountService.AddAccount(newAdminAccount);
            Console.WriteLine("Default admin account created.");
        }
        else
        {
            var verificationResult = passwordHasher.VerifyHashedPassword(adminAccount, adminAccount.AccountPassword!, adminPassword!);
            if (verificationResult == PasswordVerificationResult.Failed)
            {
                adminAccount.AccountPassword = passwordHasher.HashPassword(adminAccount, adminPassword!);
                accountService.UpdateAccount(adminAccount);
                Console.WriteLine("Default admin account password updated (hashed).");
            }
            else
            {
                Console.WriteLine("Default admin account already exists and password is up-to-date.");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while seeding the database: {ex.Message}");
    }
}


app.MapRazorPages();
app.MapHub<NewsHub>("/newsHub");
app.MapHub<AccountHub>("/accHub");
app.Run();
