using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1?? הוספת שירותים
builder.Services.AddControllers();

// 2?? CORS – מאפשר ל־React לשלוח בקשות
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        builder => builder
            .WithOrigins("http://localhost:3000") // כתובת ה-React שלך
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// 3?? Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mail API", Version = "v1" });
});

var app = builder.Build();

// 4?? Middleware
app.UseHttpsRedirection();
app.UseCors("AllowReact"); // חשוב – לפני UseAuthorization
app.UseAuthorization();

// 5?? Swagger רק בסביבת פיתוח
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mail API V1");
    });
}

// 6?? ניתוב Controllers
app.MapControllers();

// 7?? הרצת האפליקציה
app.Run();

