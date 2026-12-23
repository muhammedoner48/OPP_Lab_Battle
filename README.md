# OPP Lab Battle 🍐

**C# sorularını çöz, armutları fırlat, Alper Hoca’nın iki sınavını da geç.** Türkçe, tek oyunculu bir piksel sanat oyunu. Laboratuvarda her doğru cevap bir saldırı, her yanlış cevap hocaya karşılık verme fırsatı demek.

## [Windows 64 bit için indir · v1.1 · 53,8 MB](https://github.com/muhammedoner48/OPP_Lab_Battle/releases/download/v1.1/OPP-Lab-Battle-1.1-Windows-x64.zip)

[Kurulum](#kurulum) · [Kontroller](#kontroller) · [Ekran görüntüleri](#ekran-görüntüleri) · [Sürüm notları](https://github.com/muhammedoner48/OPP_Lab_Battle/releases/tag/v1.1)

![Gün batımında göl manzaralı hareketli ana menü](Docs/images/menu.jpg)

## Kurulum

1. Yukarıdaki Windows paketini indir ve ZIP dosyasına sağ tıklayıp **Tümünü ayıkla** seçeneğini kullan.
2. Çıkan klasörde **OPP Lab Battle.exe** dosyasını aç. Oyunu taşırken klasörün tamamını birlikte taşı. Unity kurmana gerek yok.
3. **Oyuna Başla** seçeneğine tıkla. Alper Hoca’nın konuşmasını tamamlamak için metne tıklayıp **Derse gir** düğmesine bas.
4. Sınıfta **E** ile bilgisayarı aç ve masaüstünden **Terminal**’i seç.

## Nasıl oynanır?

OOP 1’de 12, OOP 2’de 14 seviye var. **107 soruluk havuzdan** seçilen görevlerde kodun çıktısını bulur, eksik ifadeleri tamamlar, hatanın nedenini seçip düzeltir veya kısa C# kodları yazarsın. OOP 2’de koleksiyonlar, olaylar, kalıtım ve arayüzler gibi konularla karşılaşırsın.

- **Kombo** — Her doğru cevap bir sonraki armudun hasar çarpanını 0,25 artırır. Armut büyüdükçe hasar 3 kata kadar çıkar. Üçlü atış, buz ve alev armutları için özel sorular var.
- **İpucu** — Takılırsan hocanın tahtaya yazdığı örneğe bak. Süre sınırı yok. Hoca arada bir yorum yapabilir.
- **Yanlışlarım** — Bilgisayarda son 40 yanlış yanıtını örnek çözümle karşılaştırabilirsin. Ders notları ve sınıf sohbeti de aynı masaüstünde.
- **Hedef** — Motivasyonun tükenmeden iki karşılaşmayı da kazan. Bu sürüm OOP 2 ile bitiyor.

> Oyun yazdığın kodu çalıştırmadan kabul edilen çözüm kalıplarıyla karşılaştırır. Geçerli bir alternatifin reddedilirse [soru başlığı ve örnek cevabınla bildir](https://github.com/muhammedoner48/OPP_Lab_Battle/issues/new).

## Kontroller

| Tuş | İşlev |
| --- | --- |
| **E** | Sınıfta bilgisayarı aç |
| **Enter** | Kod yazarken yeni satıra geç |
| **Ctrl + Enter** | Yanıtı gönder veya sonraki soruya geç |
| **Esc** | Taslağını koruyarak sınıfa dön veya menüde geri git |
| **F8** | Sesi kapat veya aç |
| **F11** | Pencere ve tam ekran arasında geçiş yap |

[**Ayarlar**](Docs/images/ayarlar.png) ekranında müzik ve efekt seviyelerini ayrı ayrı değiştirebilirsin. Çözünürlük ve ekran modunu seçtikten sonra **Uygula**’ya bas. 12 saniye içinde **Koru**’yu seçmezsen önceki görüntü ayarına dönersin.

## Ekran görüntüleri

| Laboratuvar | Terminalde hata ayıklama |
| --- | --- |
| ![Sabah dersinde sınıf ve öğrenciler](Docs/images/sinif.jpg) | ![Hata nedenini seçme ve kodu düzeltme](Docs/images/terminal.jpg) |
| **Sınıf sohbeti** | **Yanlışlarım defteri** |
| ![Oyun içi sınıf mesajları](Docs/images/sohbet.jpg) | ![Yanlış yanıt ve örnek çözüm](Docs/images/yanlislar.jpg) |
| **Hocanın karşı saldırısı** | **OOP 2 karşılaşması** |
| ![Alper Hoca armut fırlatırken](Docs/images/armut.jpg) | ![OOP 2’de kritik isabet](Docs/images/oop2.jpg) |

## Geliştirme

Unity Hub üzerinden **Unity 6000.6.7f1** ve Windows Build Support bileşenini kur. Depoyu klonlayıp proje kökünü Unity Hub’a ekle. Paketler yüklendiğinde [SampleScene](Assets/Scenes/SampleScene.unity) sahnesini aç ve **Play**’e bas.

- Sorular için [OOP 1](Assets/Scripts/Data/SampleQuestionFactory.cs) ve [OOP 2](Assets/Scripts/Data/SampleQuestionFactory.Second.cs) dosyalarına bak.
- [Cevap kontrolü](Assets/Scripts/Combat/CodeValidator.cs) ve [oyun dengesi](Assets/Scripts/Combat/CombatBalance.cs) ayrı dosyalarda. Denge simülasyonunu Unity’de **Tools → OOP Lab → Oyun Dengesini Test Et** ile çalıştırabilirsin.
- Windows sürümü için **File → Build Profiles** üzerinden Windows x86-64 hedefini seç ve SampleScene’in sahne listesinde etkin olduğunu kontrol et.

## Yapımcılar

TURTLE · ASTRA6.3 · OPUS5.5 · NEON · MUHAMMED ÖNER
