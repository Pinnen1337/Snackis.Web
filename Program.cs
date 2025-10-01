using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snackis.Core.Data;
using Snackis.Core.Models;
using Snackis.Web.Seed;
using Snackis.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Hämtar databaskopplingen från inställningarna
var cs = builder.Configuration.GetConnectionString("Default") ?? throw new Exception("Connectionstring saknas");
builder.Services.AddDbContext<ApplicationDbContext>(opt => opt.UseSqlServer(cs));

builder.Services
    .AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddScoped<IForumService, ForumService>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddHttpClient<IMessageService, MessageService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:44382/api/"); // min basadress till API:et
});


builder.Services.AddRazorPages();

var app = builder.Build();

// Fyller databasen med "startdata"
await SeedData.EnsureSeedDataAsync(app.Services);

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();

