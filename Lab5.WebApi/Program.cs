WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

int sessionDurationMinutes = builder.Configuration.GetValue("SessionSettings:DurationMinutes", 30);
string adminPassword = builder.Configuration.GetValue<string>("SessionSettings:AdminPassword", "admin123");

builder.Services.AddControllers();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

WebApplication app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();