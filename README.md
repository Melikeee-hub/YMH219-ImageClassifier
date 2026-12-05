# YMH219 Image Classifier
Seçilen resmin kedi, köpek veya kelebek olduğunu tahmin eden Windows Forms uygulaması.

## Teknolojiler
C#, .NET, Windows Forms, Microsoft.ML, Microsoft.ML.Vision,
Microsoft.ML.ImageAnalytics, SciSharp.TensorFlow.Redist 2.10.0

## Veri seti ve eğitim ortamı
- Kaynak: Kaggle Animals-10
- 3 kategori, her birinde yaklaşık 50 resim
- Eğitim: CPU
- Ölçülen doğruluk: %96,8

## Kurulum ve çalıştırma
1. Depoyu klonlayıp Visual Studio'da açın (platform: x64).
2. kedi, kopek, kelebek klasörlerini içeren bir veri klasörü hazırlayın.
3. F5 ile çalıştırın, "Modeli Eğit" ile veri klasörünü seçin.
4. "Resim Seç" ile tahmin alın.

İlk eğitimde model dosyası indirilemezse
https://aka.ms/mlnet-resources/meta/resnet_v2_50_299.meta
dosyasını indirip %TEMP%\MLNET klasörüne koyun.

## Özellikler
- Model eğitimi ve doğruluk gösterimi
- Resim gösterme, tahmin ve tüm sınıfların skorları
- Toplu tahmin ve sonuçları CSV'ye kaydetme
- Hata yönetimi

## Ekran görüntüleri
![Tahmin 1](screenshots/resim1.png)
![Tahmin 2](screenshots/resim2.png)

## Bilinen sınırlamalar
- Yalnızca jpg ve png desteklenir.
- Üç kategori dışındaki resimler de bunlardan birine atanır.
- Veri seti küçüktür; doğruluk az sayıda resimle ölçülmüştür ve
  aynı ayrım eğitimde doğrulama için de kullanılmıştır.

## Öğrenci
Ad Soyad: Melike Keke
Öğrenci No:250541003
