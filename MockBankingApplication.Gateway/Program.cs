var builder = WebApplication.CreateBuilder(args);

// 1. 🌟 FIXED: Tell the application container to read the YARP config from appsettings.json
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 2. 🌟 FIXED: Add CORS so your future Angular frontend can safely cross ports
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 3. 🌟 FIXED: Activate CORS rules before routing traffic
app.UseCors("AngularFrontend");

app.UseAuthorization();

app.MapControllers();

// 4. 🌟 FIXED: Turn on YARP to catch, match, and route traffic to your microservices!
app.MapReverseProxy();

app.Run();