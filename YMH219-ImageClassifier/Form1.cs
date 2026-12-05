namespace YMH219_ImageClassifier;

public partial class Form1 : Form
{
    private readonly ImageClassifier _classifier = new();
    private readonly Button _train = new() { Text = "Modeli Eğit", Dock = DockStyle.Top, Height = 40 };
    private readonly Button _pick = new() { Text = "Resim Seç", Dock = DockStyle.Top, Height = 40 };
    private readonly Button _batch = new() { Text = "Klasörü Toplu Tahmin Et", Dock = DockStyle.Top, Height = 40 };
    private readonly PictureBox _picture = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
    private readonly Label _result = new() { Dock = DockStyle.Bottom, Height = 120, Text = "Hazır" };

    public Form1()
    {
        Text = "Görüntü Sınıflandırıcı";
        ClientSize = new Size(600, 550);
        Controls.AddRange(new Control[] { _picture, _result, _batch, _pick, _train });
        _train.Click += TrainClick;
        _pick.Click += PickClick;
        _batch.Click += BatchClick;
    }

    private async void TrainClick(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog { Description = "Veri klasörünü seçin" };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        SetButtons(false);
        _result.Text = "Eğitiliyor, lütfen bekleyin...";
        try
        {
            // Arayüz donmasın diye eğitim arka planda çalışır.
            double accuracy = await Task.Run(() => _classifier.Train(dialog.SelectedPath));
            _result.Text = $"Eğitim tamamlandı. Doğruluk: {accuracy:P1}";
        }
        catch (Exception ex) { ShowError(ex); }
        finally { SetButtons(true); }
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

    private async void BatchClick(object? sender, EventArgs e)
    {
        using var folder = new FolderBrowserDialog { Description = "Tahmin edilecek klasörü seçin" };
        if (folder.ShowDialog() != DialogResult.OK) return;

        using var save = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "sonuclar.csv" };
        if (save.ShowDialog() != DialogResult.OK) return;

        SetButtons(false);
        _result.Text = "Tahmin ediliyor...";
        try
        {
            int count = await Task.Run(() => PredictFolder(folder.SelectedPath, save.FileName));
            _result.Text = $"{count} resim işlendi.\nSonuçlar: {save.FileName}";
        }
        catch (Exception ex) { ShowError(ex); }
        finally { SetButtons(true); }
    }

    // Klasördeki resimleri tahmin eder, sonuçları CSV dosyasına yazar.
    private int PredictFolder(string folderPath, string csvPath)
    {
        var lines = new List<string> { "Dosya;Tahmin;Skor" };

        foreach (var file in Directory.GetFiles(folderPath))
        {
            var ext = Path.GetExtension(file).ToLowerInvariant();
            if (ext is not (".jpg" or ".jpeg" or ".png")) continue;

            try
            {
                var (label, scores) = _classifier.Predict(file);
                lines.Add($"{Path.GetFileName(file)};{label};{scores[0].Score:P1}");
            }
            catch (Exception ex)
            {
                // Bozuk bir dosya diğerlerini durdurmasın.
                lines.Add($"{Path.GetFileName(file)};HATA;{ex.Message}");
            }
        }

        File.WriteAllLines(csvPath, lines, System.Text.Encoding.UTF8);
        return lines.Count - 1;
    }

    private void SetButtons(bool enabled) =>
        _train.Enabled = _pick.Enabled = _batch.Enabled = enabled;

    private void ShowError(Exception ex)
    {
        _result.Text = "İşlem başarısız.";
        MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}