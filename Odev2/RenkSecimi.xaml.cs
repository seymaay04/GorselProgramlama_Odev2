namespace Odev2;

public partial class RenkSecimi : ContentPage
{
    private Random _random = new Random();
    public RenkSecimi()
	{
		InitializeComponent();
    }

    private async void RenkKopyala(object sender, EventArgs e)
    {
        string Renk_Kodu = RenkKodu.Text;
        await Clipboard.SetTextAsync(Renk_Kodu);
        await DisplayAlert("Kopyalandý", $"{Renk_Kodu}", "Tamam");
    }

    private void Renk_Slider(object sender, ValueChangedEventArgs e)
    {
        RenkGuncelle();
    }

    private void RastgeleRenk(object sender, EventArgs e)
    {
        KirmiziSlider.Value = _random.Next(0, 256);
        YesilSlider.Value = _random.Next(0, 256);
        MaviSlider.Value = _random.Next(0, 256);
    }

    private void RenkGuncelle()
    {
        int K_Deger = (int)KirmiziSlider.Value;
        int Y_Deger = (int)YesilSlider.Value;
        int M_Deger = (int)MaviSlider.Value;

        KirmiziLabel.Text = K_Deger.ToString();
        YesilLabel.Text = Y_Deger.ToString();
        MaviLabel.Text = M_Deger.ToString();

        Color SecilenRenk = Color.FromRgb(K_Deger, Y_Deger, M_Deger);

        string HexKodu = SecilenRenk.ToHex();
        RenkKodu.Text = HexKodu;

        ColorPreviewBox.BackgroundColor = SecilenRenk;
    }
}