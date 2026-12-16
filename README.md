# OOP Laboratuvar Savaşı

Unity ile geliştirilmiş bu 2D oyunda öğrenci, laboratuvar terminalinde C# sorularını çözer. Doğru yanıtlar hocanın canını, yanlış yanıtlar öğrencinin motivasyonunu azaltır. Amaç, motivasyon tükenmeden iki aşamayı da tamamlamaktır.

## Oyunu açma

1. Unity Hub üzerinden Unity **6000.6.7f1** sürümünü kurun.
2. Depoyu indirin ve Unity Hub'a `Assets`, `Packages` ve `ProjectSettings` klasörlerinin bulunduğu ana dizini ekleyin.
3. İlk açılışta paketlerin yüklenmesini ve derlemenin bitmesini bekleyin. Paketlerin indirilmesi için internet bağlantısı gerekebilir.
4. [SampleScene](Assets/Scenes/SampleScene.unity) sahnesini Unity'de açıp **Play** düğmesine basın. Önerilen Game görünümü 1600 × 1000 pikseldir.
5. Alper Hoca'nın açılış konuşmasını okuyup **Başla** düğmesine basın. Yazının tamamını hemen görmek için konuşma kutusuna tıklayabilirsiniz.

## Kontroller

| Tuş | İşlev |
| --- | --- |
| E | Terminali açar |
| Enter | Kod alanında yeni satıra geçer |
| Ctrl + Enter | Yanıtı gönderir veya sonuç ekranından devam eder |
| Esc | Taslağı koruyarak terminali kapatır |

OOP 1'de **12 seviye ve 48 soru** var. Her dört seviyede birer kez çıktı bulma, kod tamamlama, hata ayıklama ve kısa kod yazma görevleri gelir. Hata ayıklarken nedeni seçip düzeltilmiş kodu yazın. İpucu almak motivasyon kaybettirmez. Yanıtı gönderdikten sonra örnek çözümü inceleyip **Devam et** düğmesine basın.

Yanıtı gönderince terminal çekilir ve kamera armut atışını gösterir. İlk doğru yanıt x1 hasar verir. Her doğru yanıt bir sonraki armudun boyutunu ve hasar çarpanını 0,25 artırır. Kombo x3 ile sınırlıdır. Yanlış yanıtta hoca armut atar ve kombo sıfırlanır.

Sorularda süre sınırı yoktur. Aynı soruda 20 ve 40 saniyeyi geçtiğinizde Alper Hoca konuşur. Bu mesajlar yazmanızı engellemez ve motivasyonunuzu azaltmaz. Terminal kapalıyken süre durur.

Oyun, yazılan kodu çalıştırmadan kabul edilen yanıt kalıplarıyla karşılaştırır. Bu yüzden aynı sonucu veren farklı bir C# çözümü kabul edilmeyebilir.

## Geliştirme

- [Kurulum ve soru bankası](Assets/Scripts/SETUP.md) sahneyi yeniden oluşturma ve soru ekleme adımlarını açıklar. Kayıtlı sahneyi oynamak için yeniden kurulum gerekmez.
- [Hoca animasyonları ve armut etkileşimleri](Assets/Hoca_Kurulum.md) sahne bağlantılarını ve Play Mode testini açıklar.
