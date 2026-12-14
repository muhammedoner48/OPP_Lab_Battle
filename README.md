# OOP Laboratuvar Savaşı

Unity ile geliştirilmiş bu 2D oyunda öğrenci, laboratuvar terminalinde C# sorularını çözer. Doğru yanıtlar hocanın canını, yanlış yanıtlar öğrencinin motivasyonunu azaltır. Amaç, motivasyon tükenmeden iki aşamayı da tamamlamaktır.

## Oyunu açma

1. Unity Hub üzerinden Unity **6000.6.7f1** sürümünü kurun.
2. Depoyu indirin ve Unity Hub'a `Assets`, `Packages` ve `ProjectSettings` klasörlerinin bulunduğu ana dizini ekleyin.
3. İlk açılışta paketlerin yüklenmesini ve derlemenin bitmesini bekleyin. Paketlerin indirilmesi için internet bağlantısı gerekebilir.
4. [SampleScene](Assets/Scenes/SampleScene.unity) sahnesini Unity'de açıp **Play** düğmesine basın. Önerilen Game görünümü 1600 × 1000 pikseldir.

## Kontroller

| Tuş | İşlev |
| --- | --- |
| E | Terminali açar |
| Enter | Kod alanında yeni satıra geçer |
| Ctrl + Enter | Yanıtı gönderir |
| Esc | Terminali kapatır |

Sorularda süre sınırı yoktur. Oyun, yazılan kodu çalıştırmadan kabul edilen yanıt kalıplarıyla karşılaştırır. Bu yüzden aynı sonucu veren farklı bir C# çözümü kabul edilmeyebilir.

## Geliştirme

- [Kurulum ve soru bankası](Assets/Scripts/SETUP.md) sahneyi yeniden oluşturma ve soru ekleme adımlarını açıklar. Kayıtlı sahneyi oynamak için yeniden kurulum gerekmez.
- [Hoca animasyonları ve armut etkileşimleri](Assets/Hoca_Kurulum.md) sahne bağlantılarını ve Play Mode testini açıklar.
