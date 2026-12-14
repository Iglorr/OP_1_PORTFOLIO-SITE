using CoreApi.Data;
using CoreApi.Domain;
using CoreApi.Features.Auth;
using Microsoft.AspNetCore.Identity;
using CoreApi.Features.Blogposts;
using CoreApi.Features.Projects;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PortfolioDBContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("PortfolioDB")));

builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IBlogpostRepository, BlogpostRepository>();

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddValidation();
builder.Services.AddIdentityApiEndpoints<User>(options => options.User.RequireUniqueEmail = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PortfolioDBContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "Portfolio.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = 401;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = 403;
        return Task.CompletedTask;
    };
});
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanWrite", policy => policy.RequireRole("Editor", "Admin"));

var app = builder.Build();

if (args.Contains("--assign-role"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Rollen toekennen mag alleen lokaal in Development.");
    await RoleSetup.AssignAsync(app.Services, builder.Configuration["email"], builder.Configuration["role"]);
    return;
}

await RoleSetup.SeedAsync(app.Services);
app.UseAuthentication();
app.UseAuthorization();
app.MapAuthEndpoints();

app.MapAllBlogpostsEndpoints();
app.MapAllProjectsEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.Run();

public partial class Program { }
