using AakritiAI.Helper;

var builder = WebApplication.CreateBuilder(args);

// ✅ Register Controllers
builder.Services.AddControllers();

// ✅ Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Register your custom services
builder.Services.AddTransient<DAUtils>();

// ✅ Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") // React dev server
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// ✅ Use Swagger in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ✅ Enable CORS before Authorization
app.UseCors("AllowReactApp");

app.UseAuthorization();

// ✅ Map Controllers
app.MapControllers();

app.Run();
