using System.Globalization;

namespace Odev2;

public partial class KrediHesaplama : ContentPage
{
    public KrediHesaplama()
	{
        InitializeComponent();
	}

   
    private void Vade_Slider(object sender, ValueChangedEventArgs e)
    {
        int ay = (int)e.NewValue;

        // Slider deðeri deðiþince labeli ve entryi güncelle
        VadeLabel.Text = ay + " Ay";
        VadeEntry.Text = ay.ToString();
    }

    private void Hesapla(object sender, EventArgs e)
    {
        //Girdileri alma ve kontrol etme
        if (KrediTuruPicker.SelectedIndex == -1)
        {
            DisplayAlert("Hata", "Lütfen bir kredi türü seçin.", "OK");
            return;
        }
        string KrediTuru = KrediTuruPicker.SelectedItem as string;

        // . yerine , girildiðinde hata vermemesi için
        string Kredi = KrediEntry.Text?.Replace(",", ".");
        string Faiz = FaizEntry.Text?.Replace(",", ".");

        // Krediyi double bir þekilde Tutara aktarmak için
        if (!double.TryParse(Kredi, CultureInfo.InvariantCulture, out double Tutar) || Tutar <= 0)
        {
            DisplayAlert("Hata", "Geçersiz kredi tutarý.", "OK");
            return;
        }

        // Faizi double bir þekilde Orana aktarmak için
        if (!double.TryParse(Faiz, CultureInfo.InvariantCulture, out double Oran) || Oran <= 0)
        {
            DisplayAlert("Hata", "Geçersiz faiz oraný.", "OK");
            return;
        }

        // VadeEntryi int bir þekilde Vadeye aktarmak için
        if (!int.TryParse(VadeEntry.Text, out int Vade) || Vade <= 0)
        {
            DisplayAlert("Hata", "Geçersiz vade.", "OK");
            return;
        }

        // Vergi oranlarýný belirleme
        double KKDF = 0;
        double BSMV = 0;

        switch (KrediTuru)
        {
            case "Ýhtiyaç Kredisi":
                KKDF = 0.15;
                BSMV = 0.10;
                break;
            case "Konut Kredisi":
                KKDF = 0;
                BSMV = 0;
                break;
            case "Taþýt Kredisi":
                KKDF = 0.15;
                BSMV = 0.05;
                break;
            case "Ticari Kredisi":
                KKDF = 0;
                BSMV = 0.05;
                break;
        }

        // Hesaplama
        double BrutFaiz = ((Oran + (Oran * BSMV) + (Oran * KKDF)) / 100);
        double Taksit = ((Math.Pow(1 + BrutFaiz, Vade) * BrutFaiz) / (Math.Pow(1 + BrutFaiz, Vade) - 1)) * Tutar;
        double Toplam = Taksit * Vade;
        double ToplamFaiz = Toplam - Tutar;

        // Hesaplanan sonuçlarý yazdýrma
        AylikTaksitLabel.Text = Taksit.ToString("F2");
        ToplamOdemeLabel.Text = Toplam.ToString("F2");
        ToplamFaizLabel.Text = ToplamFaiz.ToString("F2");
    }
}