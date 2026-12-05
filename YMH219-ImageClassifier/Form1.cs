namespace YMH219_ImageClassifier;

public partial class Form1 : Form
{
    private readonly ImageClassifier _classifier = new();
    private readonly Button _train = new() { Text = "Modeli Eğit", Dock = DockStyle.Top, Height = 40 };
    private readonly Button _pick = new() { Text = "Resim Seç", Dock = DockStyle.Top, Height = 40 };
    private readonly PictureBox _picture = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
    private readonly Label _result = new() { Dock = DockStyle.Bottom, Height = 120, Text = "Hazır" };

    public Form1()
    {
        Text = "Görüntü Sınıflandırıcı";
        ClientSize = new Size(600, 550);
        Controls.AddRange(new Control[] { _picture, _result, _pick, _train });
        _train.Click += TrainClick;
        _pick.Click += PickClick;
    }

    private async void TrainClick(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog { Description = "Veri klasörünü seçin" };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        _train.Enabled = _pick.Enabled = false;
        _result.Text = "Eğitiliyor, lütfen bekleyin...";
        try
        {
            // Arayüz donmasın diye eğitim arka planda çalışır.
            double accuracy = await Task.Run(() => _classifier.Train(dialog.SelectedPath));
            _result.Text = $"Eğitim tamamlandı. Doğruluk: {accuracy:P1}";
        }
        catch (Exception ex) { ShowError(ex); }
        finally { _train.Enabled = _pick.Enabled = true; }
    }

    private void PickClick(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "Resimler|*.jpg;*.jpeg;*.png" };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            // Kopyasını alıyoruz ki dosya kilitli kalmasın.
            using (var temp = Image.FromFile(dialog.FileName))
            {
                _picture.Image?.Dispose();
                _picture.Image = new Bitmap(temp);
            }
            var (label, scores) = _classifier.Predict(dialog.FileName);
            _result.Text = $"Tahmin: {label}\n" +
                string.Join("\n", scores.Select(s => $"{s.Name}: {s.Score:P1}"));
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void ShowError(Exception ex)
    {
        _result.Text = "İşlem başarısız.";
        MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}