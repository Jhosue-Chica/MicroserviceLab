var builder = WebApplication.CreateBuilder(args);

// Agregar servicios para páginas Razor
builder.Services.AddRazorPages();

// Configurar YARP
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// Configurar el pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();

app.UseRouting();

// Mapear endpoints con prioridad específica
app.MapGet("/", () => Results.Redirect("/Index"));

// Mapear páginas Razor
app.MapRazorPages();

// Configurar el reverse proxy para rutas específicas
app.MapReverseProxy();

app.Run();