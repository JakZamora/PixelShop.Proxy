using Microsoft.Extensions.Caching.Memory;
using PixelShop.Domain;   
using PixelShop.Services; 

var builder = WebApplication.CreateBuilder(args);

// ---------------- Servicios ----------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Servicios necesarios para el proxy
builder.Services.AddHttpContextAccessor();   
builder.Services.AddMemoryCache();           


builder.Services.AddScoped<ProductoService>();

// Vinculamos la interfaz IProductoService al proxy
builder.Services.AddScoped<IProductoService>(sp =>
{
    var real = sp.GetRequiredService<ProductoService>();
    var cache = sp.GetRequiredService<IMemoryCache>();
    var logger = sp.GetRequiredService<ILogger<ProductoServiceProxy>>();
    var ctx = sp.GetRequiredService<IHttpContextAccessor>();
    return new ProductoServiceProxy(real, cache, logger, ctx);
});



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.UseDefaultFiles();  
app.UseStaticFiles();   

app.MapControllers();

app.Run();
