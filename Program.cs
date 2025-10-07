//using Microsoft.EntityFrameworkCore;
//using SmartPerformanceAPI.Data;
//using SmartPerformanceAPI.Repositories.Implementations;
//using SmartPerformanceAPI.Repositories.Interfaces;
//using SmartPerformanceAPI.Services;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new() { Title = "SmartPerformanceAPI", Version = "v1" });
//});

//// Configure DbContext (update connection string in appsettings.json if needed)
//var conn = builder.Configuration.GetConnectionString("DefaultConnection");
//            //"Server=(localdb)\\MSSQLLocalDB;Database=SmartPerformanceDb;Trusted_Connection=True;";
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(conn));

//// Register repositories
//builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
//builder.Services.AddScoped<IPerformanceMetricRepository, PerformanceMetricRepository>();
//builder.Services.AddScoped<IEmployeePerformanceRepository, EmployeePerformanceRepository>();

//// Register services **ﬁ»·** BackgroundService
//builder.Services.AddScoped<IEmailService, EmailService>();

////builder.Services.AddScoped<IEmailService, EmailService>();


//// Register BackgroundService
//builder.Services.AddHostedService<PerformanceBackgroundService>();
////builder.Services.AddHostedService<PerformanceBackgroundService>();





//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseDeveloperExceptionPage();
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();
//app.UseAuthorization();
//app.MapControllers();

//app.Run();



using Microsoft.EntityFrameworkCore;
using SmartPerformanceAPI.Data;
using SmartPerformanceAPI.Repositories.Implementations;
using SmartPerformanceAPI.Repositories.Interfaces;
using SmartPerformanceAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "SmartPerformanceAPI", Version = "v1" });
});

// Configure DbContext (update connection string in appsettings.json if needed)
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(conn));

// Register repositories
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IPerformanceMetricRepository, PerformanceMetricRepository>();
builder.Services.AddScoped<IEmployeePerformanceRepository, EmployeePerformanceRepository>();

// Register services BEFORE BackgroundService
builder.Services.AddScoped<IEmailService, EmailService>();

// Register BackgroundService
builder.Services.AddHostedService<PerformanceBackgroundService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SmartPerformanceAPI v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();


