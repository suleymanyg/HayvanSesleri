namespace Soru2_HayvanSesleri;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        cmbTur.Items.Add("Köpek");
        cmbTur.Items.Add("Ördek");
        cmbTur.SelectedIndex = 0;
    }

    void Ekle(object sender, EventArgs e)
    {
        string ad = txtAd.Text.Trim();
        if (ad == "") { MessageBox.Show("Lütfen bir ad girin."); return; }

        Hayvan h = cmbTur.SelectedIndex == 0 ? new Kopek(ad) : new Ordek(ad);
        lstHayvan.Items.Add(h);
        lstHayvan.SelectedItem = h;
        txtAd.Clear();
    }

    void KayitSec(object sender, EventArgs e)
    {
        if (lstHayvan.SelectedItem is not Hayvan h) { MessageBox.Show("Önce bir hayvan seçin."); return; }

        using var dlg = new OpenFileDialog { Filter = "WAV dosyası|*.wav" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        h.SesDosyasi = dlg.FileName;
        lstGecmis.Items.Insert(0, $"{h.Ad} için ses kaydedildi.");
    }

    void Cal(object sender, EventArgs e)
    {
        if (lstHayvan.SelectedItem is not Hayvan h) { MessageBox.Show("Önce bir hayvan seçin."); return; }

        lstGecmis.Items.Insert(0, $"{h.Ad}: {h.SesCikar()}");
        try { h.Cal(); }
        catch (Exception ex) { MessageBox.Show("Ses çalınamadı: " + ex.Message); }
    }
}
