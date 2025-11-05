using Blog;
using Microsoft.EntityFrameworkCore;
using Shared.DataAccess.DbContexts;
using Shared.DataAccess.Interfaces;
using Technical_Interview.Mediators;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<TechnicalInterviewDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IDbContext_Blog>(provider => provider.GetService<TechnicalInterviewDbContext>());

builder.Services.AddBlogModule();

builder.Services.AddScoped<OdyxMobileApplicationMediator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
