
using EINCentroComputo.DATA.AutoMapper;
using EINCentroComputo.DATA.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperProfile>());                      
builder.Services.AddDbContext<BaseContext>(Options=>Options.UseSqlServer (builder.Configuration.GetConnectionString("DefaultConnection")));                                                                             

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
