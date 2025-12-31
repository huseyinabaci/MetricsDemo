using Prometheus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// 1. HTTP Request metriklerini (süre, sayým vb.) otomatik toplar
app.UseHttpMetrics();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// 2. Metrikleri /metrics adresinden yayýnlar
app.MapMetrics();

app.MapControllers();

//// Test için rastgele bir endpoint ekleyelim
//app.MapGet("/test-random", () =>
//{
//    // Rastgele bir gecikme simüle edelim
//    var delay = Random.Shared.Next(100, 500);
//    Thread.Sleep(delay);
//    return Results.Ok(new { message = "Ýþlem baþarýlý", duration = delay });
//});

//app.MapGet("/satis-yap", () =>
//{
//    var random = new Random();

//    // 1. Gecikme Simülasyonu (Latency)
//    // Ýþlem bazen 100ms, bazen 2 saniye sürsün.
//    int beklemeSuresi = random.Next(100, 2000);
//    Thread.Sleep(beklemeSuresi);

//    // 2. Hata Simülasyonu (Error Rate)
//    // %30 ihtimalle satýþ baþarýsýz olsun (500 Hatasý)
//    int sans = random.Next(1, 100);
//    if (sans <= 30)
//    {
//        // 500 Internal Server Error döner
//        return Results.Problem(
//            detail: "Ödeme servisine ulaþýlamadý!",
//            statusCode: 500
//        );
//    }

//    // %70 ihtimalle baþarýlý (200 OK)
//    return Results.Ok(new
//    {
//        mesaj = "Satýþ baþarýyla gerçekleþti.",
//        tutar = random.Next(100, 5000),
//        islemSuresi = $"{beklemeSuresi} ms"
//    });
//});

app.Run();
