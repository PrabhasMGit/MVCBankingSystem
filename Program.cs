using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MVCBankingSystem;
using MVCBankingSystem.Data;
using MVCBankingSystem.Interfaces;
using MVCBankingSystem.IRepos;
using MVCBankingSystem.Repositories;
using MVCBankingSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- FIXED: AUTHENTICATION CONFIGURATION ---
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.LoginPath = "/Auth/Login";
		options.AccessDeniedPath = "/Auth/AccessDenied";
		options.Cookie.Name = "BankingAuthCookie";
	});

// --- FIXED: SESSION CONFIGURATION ---
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromMinutes(30);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
	options.Cookie.Name = ".BankingSystem.Session";
});

// 2. Register Repository and Service (Dependency Injection)
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<BankAccountService>();
builder.Services.AddScoped<AuditLogService>();
builder.Services.AddScoped<KycService>();
builder.Services.AddScoped<RiskService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ComplianceService>();

// Repositories
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IBankAccountRepository, BankAccountRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IKycRepository, KycRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IRiskRepository, RiskRepository>();
builder.Services.AddScoped<IComplianceRepository, ComplianceRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed Database
using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
	DataSeeder.SeedAdmin(db);
}

// 4. Standard Middleware
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();        // 1. Session first
app.UseAuthentication(); // 2. Then Authentication
app.UseAuthorization();  // 3. Then Authorization

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();