using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using ThePlatformCore.Data;
using ThePlatformCore.Middleware;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Authentication;
using ThePlatformCore.Services.Licensing;
using ThePlatformCore.Services.Sms;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

DbProviderFactories.RegisterFactory("System.Data.SqlClient", System.Data.SqlClient.SqlClientFactory.Instance);

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<AdministrationAccess>();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<WorkspaceEmailSender>();
builder.Services.AddTransient<IEmailSender>(services => services.GetRequiredService<WorkspaceEmailSender>());
builder.Services.AddTransient<AccountEmailLinks>();
builder.Services.AddScoped<IUserAuthenticationMethodService, UserAuthenticationMethodService>();
builder.Services.Configure<SmsOptions>(builder.Configuration.GetSection("Sms"));
builder.Services.AddHttpClient<ISmsSender, UrlTemplateSmsSender>(client =>
    client.Timeout = TimeSpan.FromSeconds(10)).RemoveAllLoggers();
builder.Services.AddRazorPages(options =>
    options.Conventions.AuthorizeAreaFolder("Identity", "/Account/Manage"));
builder.Services.Configure<LicensingOptions>(builder.Configuration.GetSection("Licensing"));
builder.Services.AddSingleton<IRsaLicenseSigner, RsaLicenseSigner>();
builder.Services.AddSingleton<IMachineBindingProvider, MachineBindingProvider>();
builder.Services.AddSingleton<IActiveUserTracker, InMemoryActiveUserTracker>();
builder.Services.AddSingleton<ILicenseStore, FileLicenseStore>();
builder.Services.AddSingleton<ILicenseValidationService, OfflineLicenseValidationService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseMiddleware<IdentityDatabaseSelectionMiddleware>();
app.UseAuthentication();
app.UseMiddleware<LicenseEnforcementMiddleware>();
app.UseAuthorization();
app.UseMiddleware<EntityProfileMiddleware>();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
