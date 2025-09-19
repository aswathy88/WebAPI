
using WebAPI.DBContext;
using WebAPI.Repository;
using WebAPI.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using WebAPI.BusinessLogic.IBusinessLogic;
using WebAPI.BusinessLogic;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using WebAPI.BusinessLogic.AutoMapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure EF + DI
builder.Services.AddDbContext<DbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IJobBusinessLogic, JobBusinessLogic>();
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);


var app = builder.Build();

// Configure the HTTP request pipeline.middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
