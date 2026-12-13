using AppLauncher;                                         // DLL'imizi kullanmak için

namespace AppLauncherGU;                                   // Designer.cs ile AYNI olmalı (büyük U)

public partial class Form1 : Form                          // Form = pencere. Form1 bir pencere kalıbı
{
    // Pencerenin parçaları (kontroller)
    private Label _lblBilgi = new Label();                 // üstte yazan açıklama
    private TextBox _txtMod = new TextBox();               // mod adının yazılacağı kutu
    private Button _btnAc = new Button();                  // "Modu Aç" düğmesi
    private Label _lblSonuc = new Label();                 // altta sonucu gösteren yazı

    // DLL'imizden nesne: pencere açık kaldığı sürece aynısı kullanılır
    private UygulamaBaslatici _baslatici = new UygulamaBaslatici();

    public Form1()                                         // constructor: pencere doğarken çalışır
    {
        Text = "Uygulama Başlatıcı";                       // pencere başlığı
        Width = 400;                                       // genişlik
        Height = 220;                                      // yükseklik

        _lblBilgi.Text = "Mod yaz (calisma veya oyun):";   // açıklama yazısı
        _lblBilgi.Left = 10;                               // soldan 10 piksel
        _lblBilgi.Top = 15;                                // yukarıdan 15 piksel
        _lblBilgi.Width = 360;

        _txtMod.Left = 10;
        _txtMod.Top = 45;
        _txtMod.Width = 250;

        _btnAc.Text = "Modu Aç";                           // düğmenin üzerindeki yazı
        _btnAc.Left = 270;
        _btnAc.Top = 43;
        _btnAc.Width = 100;

        _lblSonuc.Left = 10;
        _lblSonuc.Top = 90;
        _lblSonuc.Width = 360;
        _lblSonuc.Height = 80;
        _lblSonuc.Text = "";                              // başta boş

        Controls.Add(_lblBilgi);                           // parçaları pencereye ekle, yoksa görünmezler
        Controls.Add(_txtMod);
        Controls.Add(_btnAc);
        Controls.Add(_lblSonuc);

        AcceptButton = _btnAc;                             // kutuda Enter'a basınca düğmeye basılmış gibi olsun
        _btnAc.Click += BtnAc_Click;                       // düğmeye tıklanınca BtnAc_Click metodu çalışsın
    }

    // "Modu Aç" tıklanınca (ya da Enter'a basılınca) çalışır
    private void BtnAc_Click(object? sender, EventArgs e)
    {
        string modAdi = _txtMod.Text;                      // kutuya yazılanı al

        if (modAdi.Trim() == "")                           // hiçbir şey yazılmadıysa
        {
            _lblSonuc.Text = "Önce bir mod adı yaz.";
            return;                                        // metottan çık
        }

        // DLL'e "bu modu aç" de. Cevap: açılan sayı + hata mesajı (out ile geliyor)
        int acilan = _baslatici.ModAc(modAdi, out string hata);

        if (hata != "")                                    // bir sorun varsa
        {
            _lblSonuc.Text = hata;                         // sorunu göster
        }
        else                                               // sorun yoksa
        {
            _lblSonuc.Text = modAdi + " modu açıldı. Açılan program: " + acilan;
        }
    }
}