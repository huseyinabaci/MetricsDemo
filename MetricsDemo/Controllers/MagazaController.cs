using Microsoft.AspNetCore.Mvc;
using Prometheus; // Bu kütüphaneyi kullanıyoruz
using System;
using System.Threading;

namespace MetricsDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MagazaController : ControllerBase
    {
        private static readonly Random _random = new Random();

        // -------------------------------------------------------------
        // 1. ÖZEL METRİKLERİMİZİ TANIMLIYORUZ (Business Metrics)
        // -------------------------------------------------------------

        // Bu sayaç her satışta 1 artacak (Adet Sayar)
        private static readonly Counter SatisSayaci = Metrics.CreateCounter(
            "magaza_satis_adedi_total",
            "Mağazada gerçekleşen toplam satış adedi."
        );

        // Bu sayaç satış tutarı kadar artacak (Para Sayar)
        private static readonly Counter CiroSayaci = Metrics.CreateCounter(
            "magaza_ciro_total",
            "Mağazada elde edilen toplam ciro (TL)."
        );

        // -------------------------------------------------------------

        [HttpGet("urunler")]
        public IActionResult UrunleriGetir()
        {
            return Ok(new[] { "Laptop", "Mouse", "Klavye" });
        }

        [HttpPost("siparis-ver")]
        public IActionResult SiparisOlustur()
        {
            // Rastgele bir tutar belirleyelim (100 TL ile 1000 TL arası)
            double tutar = _random.Next(100, 1000);

            // İşlem simülasyonu (biraz beklet)
            Thread.Sleep(200);

            // ---------------------------------------------------------
            // 2. METRİKLERİ GÜNCELLİYORUZ
            // ---------------------------------------------------------

            // Satış adedini 1 artır
            SatisSayaci.Inc();

            // Ciroyu satış tutarı kadar artır
            CiroSayaci.Inc(tutar);

            return Ok(new
            {
                Mesaj = "Sipariş alındı",
                Tutar = $"{tutar} TL",
                Bilgi = "Prometheus sayacı güncellendi!"
            });
        }

        // 4. Ödeme Yap (HATA ÜRETİR - Alarm Testi İçin Gerekli)
        [HttpPost("odeme-yap")]
        public IActionResult OdemeYap()
        {
            // %60 ihtimalle hata verelim ki alarm çabuk çalsın
            int sans = _random.Next(1, 100);

            // Hata oranını artırdım (%60)
            if (sans <= 60)
            {
                return StatusCode(500, new { Hata = "Bankaya ulaşılamadı! (Alarm testi)" });
            }

            return Ok(new { Mesaj = "Ödeme şans eseri başarılı oldu." });
        }
    }
}