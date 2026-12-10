using CafeSalvador.Api.Models;
using CafeSalvador.Api.Models.Data;
using CafeSalvador.Api.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IGenericRepository<Product>, GenericRepository<Product>>();
builder.Services.AddScoped<IGenericRepository<Category>, GenericRepository<Category>>();
builder.Services.AddIdentityCore<AppUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 10;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager();

builder.Services.AddAuthentication(IdentityConstants.BearerScheme)
    .AddBearerToken(IdentityConstants.BearerScheme);

builder.Services.AddAuthorization();
var app = builder.Build();

if (app.Environment.IsDevelopment() &&
    app.Configuration["BootstrapAdminId"] is string adminId)
{
    using var scope = app.Services.CreateScope();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    var admin = await users.FindByIdAsync(adminId)
        ?? throw new InvalidOperationException("Yönetici hesabı bulunamadı. ID'yi kontrol et.");

    if (!await roles.RoleExistsAsync("Admin"))
    {
        var result = await roles.CreateAsync(new IdentityRole("Admin"));
        if (!result.Succeeded)
            throw new InvalidOperationException("Admin rolü oluşturulamadı.");
    }

    if (!await users.IsInRoleAsync(admin, "Admin"))
    {
        var result = await users.AddToRoleAsync(admin, "Admin");
        if (!result.Succeeded)
            throw new InvalidOperationException("Admin rolü hesaba atanamadı.");
    }

    app.Logger.LogInformation("Seçilen hesabın Admin rolü doğrulandı.");
}


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/api/admin/check", () => Results.Ok("Yönetici erişimi başarılı."))
    .RequireAuthorization(policy => policy.RequireRole("Admin"));
app.Run();
