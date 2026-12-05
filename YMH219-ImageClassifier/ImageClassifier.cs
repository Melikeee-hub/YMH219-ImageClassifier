using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace YMH219_ImageClassifier;

public class ImageClassifier
{
    private readonly MLContext _ml = new(seed: 1);
    private PredictionEngine<ImageData, ImagePrediction>? _engine;
    private readonly string _modelPath = Path.Combine(AppContext.BaseDirectory, "model.zip");

    // Klasördeki resimlerle modeli eğitir, doğruluk oranını döndürür.
    public double Train(string dataFolder)
    {
        // Her resmin etiketi, bulunduğu klasörün adıdır.
        var images = Directory.EnumerateFiles(dataFolder, "*.*", SearchOption.AllDirectories)
            .Where(IsImage)
            .Select(p => new ImageData { ImagePath = p, Label = Directory.GetParent(p)!.Name })
            .ToList();

        if (images.Select(i => i.Label).Distinct().Count() < 2)
            throw new InvalidOperationException("En az iki kategori klasörü gerekli.");

        var data = _ml.Data.ShuffleRows(_ml.Data.LoadFromEnumerable(images), seed: 1);

        var prep = _ml.Transforms.Conversion.MapValueToKey("LabelKey", "Label")
            .Append(_ml.Transforms.LoadRawImageBytes("Image", null, "ImagePath"))
            .Fit(data);

        // Resimlerin %80'i eğitim, %20'si test için.
        var split = _ml.Data.TrainTestSplit(prep.Transform(data), testFraction: 0.2);

        var trainer = _ml.MulticlassClassification.Trainers.ImageClassification(
                new ImageClassificationTrainer.Options
                {
                    FeatureColumnName = "Image",
                    LabelColumnName = "LabelKey",
                    ValidationSet = split.TestSet
                })
            .Append(_ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        var model = trainer.Fit(split.TrainSet);
        var metrics = _ml.MulticlassClassification.Evaluate(
            model.Transform(split.TestSet), labelColumnName: "LabelKey");

        _ml.Model.Save(prep.Append(model), data.Schema, _modelPath);
        _engine = null;
        return metrics.MicroAccuracy;
    }

    // Tek bir resmin kategorisini ve tüm skorları döndürür.
    public (string Label, List<(string Name, float Score)> Scores) Predict(string imagePath)
    {
        if (!File.Exists(imagePath) || !IsImage(imagePath))
            throw new FileNotFoundException("Geçerli bir jpg/png dosyası seçin.");

        if (_engine == null)
        {
            if (!File.Exists(_modelPath))
                throw new FileNotFoundException("Model bulunamadı. Önce modeli eğitin.");

            var model = _ml.Model.Load(_modelPath, out _);
            _engine = _ml.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);
        }

        var result = _engine.Predict(new ImageData { ImagePath = imagePath });

        VBuffer<ReadOnlyMemory<char>> keys = default;
        _engine.OutputSchema["LabelKey"].GetKeyValues(ref keys);
        var scores = keys.DenseValues()
            .Select((k, i) => (Name: k.ToString(), Score: result.Score[i]))
            .OrderByDescending(s => s.Score)
            .ToList();

        return (result.PredictedLabel, scores);
    }

    private static bool IsImage(string path) =>
        Path.GetExtension(path).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png";
}