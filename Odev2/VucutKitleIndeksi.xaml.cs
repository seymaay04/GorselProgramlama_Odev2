namespace Odev2;

public partial class VucutKitleIndeksi : ContentPage
{
    bool SliderGuncelleme = false;
    public VucutKitleIndeksi()
	{
		InitializeComponent();
	}

    private void Kilo_Slider(object sender, ValueChangedEventArgs e)
    {
        SliderGuncelleme = true;
        double Kilo = (double)e.NewValue;
        KiloLabel.Text = $"{Kilo:F2} kg";

        if (!KiloEntry.IsFocused)  // Entry ve slider birbirini engellemesin önlemek için
        {
            KiloEntry.Text = Kilo.ToString("F2");
        }
        VKI_Hesapla();
        SliderGuncelleme = false;
    }

    private void Boy_Slider(object sender, ValueChangedEventArgs e)
    {
        SliderGuncelleme = true;
        double Boy = (double)e.NewValue;
        BoyLabel.Text = $"{Boy:F2} cm";

        if (!BoyEntry.IsFocused)   // Entry ve slider birbirini engellemesin önlemek için
        {
            BoyEntry.Text = Boy.ToString("F2");
        }
        VKI_Hesapla();
        SliderGuncelleme = false;
    }

    private void VKI_Hesapla()
    {
        double Kilo = KiloSlider.Value;
        double Boy = BoySlider.Value;

        // 0'a bölme hatasý olmamasý için kontrol ediyoruz
        if (Boy > 0)
        {
            Boy = Boy / 100;
            double VKI = Kilo / (Boy * Boy);

            if (VKI < 16)
                vkiDurumu.Text = "Ýleri Düzeyde Zayýf";
            else if (VKI < 16.99)
                vkiDurumu.Text = "Orta Düzeyde Zayýf";
            else if (VKI < 18.49)
                vkiDurumu.Text = "Hafif Düzeyde Zayýf";
            else if (VKI < 24.9)
                vkiDurumu.Text = "Normal Kilolu.";
            else if (VKI < 29.99)
                vkiDurumu.Text = "Hafif Þiþman / Fazla Kilolu";
            else if (VKI < 34.99)
                vkiDurumu.Text = "1. Derecede Obez";
            else if (VKI < 39.99)
                vkiDurumu.Text = "2. Derecede Obez";
            else
                vkiDurumu.Text = "3. Derecede Obez / Morbid Obez";

            vkiDegeri.Text = VKI.ToString("F2");
        }
        else
        {
            vkiDegeri.Text = "0.00";
        }
    }

    private void KiloEntry_Degis(object sender, TextChangedEventArgs e)
    {
        if (SliderGuncelleme)
            return;

        string KiloText = KiloEntry.Text.Replace(".", ",");

        if (double.TryParse(KiloText, out double YeniKilo))
        {
            if (YeniKilo >= KiloSlider.Minimum && YeniKilo <= KiloSlider.Maximum)
            {
                KiloSlider.Value = YeniKilo;
            }
        }
    }

    private void BoyEntry_Degis(object sender, TextChangedEventArgs e)
    {
        if (SliderGuncelleme) 
            return;

        string BoyText = BoyEntry.Text.Replace(".", ",");

        if (double.TryParse(BoyText, out double YeniBoy))
        {
            if (YeniBoy >= BoySlider.Minimum && YeniBoy <= BoySlider.Maximum)
            {
                BoySlider.Value = YeniBoy;
            }
        }
    }
}