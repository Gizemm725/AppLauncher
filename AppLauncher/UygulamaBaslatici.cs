using System.Diagnostics;                                  // Process sınıfı için

namespace AppLauncher;                                     // bu kodlar "AppLauncher" paketinin parçası

public class UygulamaBaslatici                             // "UygulamaBaslatici" adında kalıp
{
    // Sözlük: sol taraf mod adı, sağ taraf o modda açılacak programlar (dizi)
    private Dictionary<string, string[]> _modlar = new Dictionary<string, string[]>();

    // Constructor: new UygulamaBaslatici() yazınca çalışır, modları tanımlar
    public UygulamaBaslatici()
    {
        _modlar.Add("calisma", new string[] { "code" });   // çalışma modu: Visual Studio Code
        _modlar.Add("çalışma", new string[] { "code" });   // Türkçe harfli yazılışı da aynı şeyi açsın
        _modlar.Add("oyun", new string[] { "chrome" });    // oyun modu: Chrome
    }

    // Modu açar. Dönen sayı: kaç program açıldı. hata: sorun olursa mesaj buraya yazılır
    public int ModAc(string modAdi, out string hata)
    {
        hata = "";                                         // başta hata yok

        string anahtar = modAdi.Trim().ToLower();          // baştaki/sondaki boşluğu at, küçük harfe çevir

        if (!_modlar.ContainsKey(anahtar))                 // sözlükte bu mod yoksa
        {
            hata = "Mod bulunamadı: " + modAdi;            // hata mesajını yaz
            return 0;                                      // 0 program açıldı, metottan çık
        }

        int acilan = 0;                                    // sayaç: şimdilik 0 program açıldı

        foreach (string program in _modlar[anahtar])       // modun listesindeki her program için
        {
            try                                            // dene
            {
                ProcessStartInfo bilgi = new ProcessStartInfo(program);   // "şu programı çalıştır" tarifi
                bilgi.UseShellExecute = true;              // Windows'un Win+R gibi bulmasını sağlar (code, chrome çalışsın diye)
                Process.Start(bilgi);                      // programı gerçekten aç
                acilan++;                                  // başardıysak sayacı 1 artır
            }
            catch (Exception ex)                           // açılamazsa (program yoksa) program çökmesin
            {
                hata = hata + program + " açılamadı: " + ex.Message + " ";   // hatayı biriktir
            }
        }

        return acilan;                                     // kaç program açıldığını geri ver
    }
}