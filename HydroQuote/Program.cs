using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using HydroQuote.Data;
using HydroQuote.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var dataDir = "/data";
Directory.CreateDirectory(dataDir);

var dbPath = Path.Combine(dataDir, "hydroquote.db");

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}"));


builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<EstimateService>();
builder.Services.AddScoped<ExcelImportService>();
builder.Services.AddScoped<PdfService>();


// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.MapGet("/estimates/{id:int}/pdf", async (int id, HydroQuote.Services.EstimateService estimateService, HydroQuote.Services.PdfService pdfService) =>
{
    var est = await estimateService.GetEstimateAsync(id);
    if (est is null) return Results.NotFound();

    var pdf = pdfService.GenerateEstimatePdf(est);
    return Results.File(pdf, "application/pdf", $"{est.Number}.pdf");
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}


app.Run();
