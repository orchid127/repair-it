using Microsoft.EntityFrameworkCore;
using RepairIT.CustomersService;
using RepairIT.Shared;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var dbPath = Path.GetFullPath(
    Path.Combine(
        builder.Environment.ContentRootPath,
        "../RepairIT.Shared/repairitinfo.db"
    )
);

builder.Services.AddDbContext<RepairITDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}")
);

builder.Services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();
app.UseHttpsRedirection();


app.Run();
