var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Add Razor Pages for this project
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
//wwwroot
app.UseStaticFiles();


app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
//Razor Pages Direction.
app.MapRazorPages();

app.Run();
