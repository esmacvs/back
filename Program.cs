using Microsoft.OpenApi.Models;
var builder = WebApplication.CreateBuilder(args);

// Servisleri ekle
builder.Services.AddRazorPages(); // Eðer Razor Pages varsa
builder.Services.AddControllers(); // << controller servisini ekledik
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Product API",
        Version = "v1"
    });
});

var app = builder.Build();

// Geliþtirme ortamýnda Swagger'ý aç
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages(); // Razor Pages varsa
app.MapControllers();  // << controller rotalarýný haritaladýk
app.Run();
