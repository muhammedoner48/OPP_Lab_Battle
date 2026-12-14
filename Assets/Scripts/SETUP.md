# OOP Laboratuvar Savaşı

## Kurulum ve oynanış

1. Projeyi Unity **6000.6.7f1** ile açın ve derlemenin tamamlanmasını bekleyin.
2. Aktif sahnede **Tools > Kurulumu Yap** seçeneğini çalıştırın. Eski veya yarım kalmış üretilmiş laboratuvar kaldırılır; sınıf, karakterler, kamera, HUD, konuşma balonu ve yeni kod düzenleyicisi yeniden oluşturulur. İlgisiz sahne objeleri korunur. Kamera ve EventSystem uygunsa yeniden kullanılır. İşlem tek Undo adımıdır; hata durumunda önceki sahne objeleri geri getirilir.
3. Sahneyi kaydedin. Yeni, kaydedilmemiş bir sahnede çalışıyorsanız menüyü kaydettikten sonra bir kez daha kullanın; böylece sahne, yeniden başlatma için derleme listesine eklenir.
4. Game görünümünü **1600 x 1000** veya başka bir yatay çözünürlüğe ayarlayın. Play'e basın; **E** veya **TERMİNALİ AÇ [E]** ile terminali açın.
5. Hocanın istediği C# kodunu yeşil çerçeveli alana yazın. **Enter yeni satır açar; cevap göndermez.** **Ctrl+Enter**, **Ctrl+sayısal Enter** veya **KODU ÇALIŞTIR [CTRL+ENTER]** düğmesi kodu gönderir. Sol ve sağ Ctrl desteklenir. Üste/sola hizalı 24px yazı, 3px yanıp sönen imleç ve yaklaşık 7–8 satırlık alan kullanılır. Terminal açılırken ve yeni soruda alan bir kare gecikmeyle odaklanır. Gönderimden sonra temizlenip tekrar odaklanır; geri bildirim süresinde salt okunurdur.
6. **Escape** düzenleyiciyi kapatır. Sorularda süre sınırı yoktur; istediğiniz kadar düşünebilirsiniz. Paneli kapatmak veya hocanın yaklaşması soruyu sonlandırmaz ve hasar vermez. Doğru kod hocayı 0,65 saniye sersemletir. Yanıt sonrası geri bildirim ve hocalar arası geçiş animasyonlarının kısa beklemeleri korunur.

Eski çoktan seçmeli sahnelerin terminali, Play başladığında QuizPanelUI tarafından otomatik onarılır: eski dört düğme kaldırılır, yeşil çerçeveli kod alanı ve çalıştırma düğmesi oluşturulur. Kalıcı sahne verisini de yenilemek için **Tools > Kurulumu Yap** komutunu çalıştırıp sahneyi kaydedin. **Tools > OOP Lab > Create Playable Lab Scene** ayrı bir sahne üretir.

## İki hoca ve zorluk

- İlk hoca **Alper Gülbe (OOP 1)**. Her doğru kod zorluğu bir artırır; 1–12 aralığı kullanılır. Yanlış kod öğrenciden 18 motivasyon götürür ve aynı zorlukta başka soru veya yeniden deneme sunar. Beklemek hasar vermez.
- Temel hasar `20 + 3 * DifficultyLevel` olarak artar. Kombo sonraki doğru yanıtın hasarını 0,25 artırır ve x3 sınırına ulaşır; hata komboyu sıfırlar. x2 ve üzeri hasarda **KRİTİK DERLEME!** gösterilir.
- Hoca sağlığı, fabrika verileriyle kesintisiz doğru bir turda bütün zorluklar görülecek şekilde hesaplanır. Kombo bozulursa son zorlukta ek doğru yanıtlar gerekebilir.
- Alper Hoca'nın canı sıfırlanınca **Alper Gülbe Dersi Geçildi! OOP 2 Boss'una Geçiliyor...** bildirimi görünür. 3,5 saniye boyunca gönderim kilitlenir; ardından hocanın canı yenilenir, kombo ve zorluk sıfırlanır ve düzenleyici yeniden açılır. Öğrencinin mevcut motivasyonu korunur.
- İkinci hoca **OOP 2 Boss (Yakında / Stage 2)**. Genişletilmeye hazır üç soruluk, üç zorluklu bir ön izleme içerir. Bu hocayı yenmek kazanma ekranını açar. Öğrencinin motivasyonunun bitmesi kaybetme ekranını açar.

## Soru bankası

Kurulum **36 OOP 1** ve **3 OOP 2** sorusunu `Assets/Scripts/Generated/Questions` altında üretir. Her OOP 1 seviyesinde üç farklı alıştırma bulunur. Yeni çok satırlı banka `ML_` önekli varlıklarla üretilir; eski soru dosyaları silinmez ancak yeni sahneye bağlanmaz. Yeni havuzu yüklemek için **Tools > Kurulumu Yap** komutunu çalıştırın. OOP 1 sıralaması:

| Zorluk | Konu |
| --- | --- |
| 1 | Konsola yazma ve konsoldan okuma |
| 2 | int, double ve bool değişkenleri |
| 3 | Süslü parantezli tam if blokları |
| 4 | if-else ve else-if karar blokları |
| 5 | Tam for, while ve foreach döngüleri |
| 6 | Dizi/liste oluşturma, döngü ve toplama |
| 7 | Sınıf, alan, özellik ve kurucu |
| 8 | Metot içeren sınıflar ve parametreli kurucular |
| 9 | Kapsülleme, kalıtım ve bakiyeyi koruyan sınıflar |
| 10 | override, arayüz uygulaması ve soyut sınıflar |
| 11 | Tam try-catch-finally blokları |
| 12 | Enum + sınıf, record ve kuruculu struct |

Yeni soru için **Assets > Create > OOP Lab > Kodlama Sorusu** kullanın. `CourseLevel`, `DifficultyLevel`, Türkçe `QuestionPrompt`, `CompilerHint`, `Explanation` ve `BaseDamage` alanlarını doldurun. `AcceptedExamples` test edilebilir geçerli örnekleri, `ValidationPatterns` ise normalleştirilmiş kodu kabul eden düzenli ifadeleri içerir. Soruyu CodingCombatController'ın Questions dizisine ekleyin. Soruların süre alanı yoktur.

`Generate Sample Question Assets` geçerli düzenlemeleri korur; bozuk regex veya eksik veri içeren fabrika varlıklarını onarır. Eski çoktan seçmeli soru varlıkları silinmez, ancak yeni sahneye bağlanmaz. Çalışma anında eksik aşama/zorluk hücreleri geçici fabrika sorularıyla tamamlanır.

## Kod doğrulama

Kod derlenmez ve çalıştırılmaz. `CodeValidator` önce C# benzeri token'lara ayırır; sonra tüm girdiyi kapsayan regex desenlerini kontrol eder. Boşluklar token'lar arasında normalleştirilir, metin sabitlerinin içeriği ve büyük/küçük harf korunur. Böylece `int a=5 ;` kabul edilirken `inta;`, `int A;` veya sondan eklenen ilgisiz kod reddedilir. Türkçe Unicode metin NFC biçimine getirilir. Girdi 2000 karakterle sınırlıdır ve regex eşleşmelerinin zaman aşımı vardır.

`CodeValidator.ExactPattern(...)` çok satırlı bir örnekten de desen oluşturur. Token'lar dışındaki girinti, sekme, CRLF/LF ve ardışık boşluklar tek boşluğa normalleştirilir; metin sabitlerinin içindeki boşluklar korunur. Böylece okunaklı blok ve tek satıra sıkıştırılmış eşdeğeri aynı sonucu verir. `+=` gibi birleşik işleçler tek token'dır; hatalı `+ =` yazımı kabul edilmez. Yeni blok sorularında yalnızca başlık yazmak yeterli değildir. Bu sistem genel amaçlı bir C# derleyicisi değildir; istenen alıştırma yapısını ve belgelenen alternatiflerini doğrular.

## Türkçe yazı tipi

Bütün UI Text, InputField, konuşma balonu ve uçan yazılar Unity'nin paketlenmiş dinamik `LegacyRuntime.ttf` yazı tipini kullanır. `TurkishFontSupport`, `çÇğĞıİöÖşŞüÜ` karakterlerinin bulunduğunu kurulumda doğrular. Uçan metinler de glifleri dinamik atlas için ister. Font aktarımı veya işletim sistemi fontuna bağımlılık gerekmez. Farklı bir piksel fontu atarsanız bu karakterleri kapsadığından emin olun.

## Mimari ve Inspector

```text
Assets/Editor/                     Türkçe kurulum menüsü ve izole regresyon kontrolleri
Assets/Scripts/Core/               Etkileşim, giriş, oda ve kapı
Assets/Scripts/Characters/         Sağlık modeli, öğrenci ve hoca
Assets/Scripts/AI/                 Dört hoca durumu
Assets/Scripts/Combat/             Kod doğrulama, savaş, görsel geri bildirim
Assets/Scripts/Data/               Sorular ve aşamalı soru fabrikası
Assets/Scripts/UI/                 Kod girişi, HUD, Türkçe font ve konuşma balonu
Assets/Scripts/Editor/             Paylaşılan sahne/varlık üretimi
Assets/Scripts/Generated/          Üretilen sahne, sprite ve soru varlıkları
```

Kurulum referansları otomatik bağlar. Elle düzenlerken:

1. CodingCombatController'a Student, Professor ve Questions atayın. ProfessorBoss'a öğrenci ile altı koridor waypoint'ini; StudentPlayer'a kendi ComputerTerminal'ini bağlayın. ComputerTerminal'a Combat, Quiz, Owner ve monitor Muzzle atayın.
2. QuizPanelUI, LabHud ve ProfessorSpeechUI bileşenlerini sürekli aktif Canvas kökünde tutun. Kod paneli ve sonuç/geçiş panelleri ayrı çocuk objelerdir. QuizPanelUI'ya prompt, kod bağlamı, feedback, `codeInput` ve `runButton` atayın. Geri sayım etiketi ve çubuğu kullanılmaz; eski sahnelerde otomatik temizlenir.
3. InputField'ın içerik türü Standard, satır türü MultiLineNewline, karakter sınırı 2000 olsun. Text bileşeninde Rich Text kapalı, hizalama UpperLeft olmalıdır. Kod alanı 1080x240, metin alanı 1052x216 boyutundadır. Run düğmesi QuizPanelUI.SubmitCode çağırır; Ctrl+Enter'ı yalnızca QuizPanelUI.Update yönetir. Normal Enter'ı InputField yeni satır için işler. LabInput sadece E/Escape kısayollarını işler. Open düğmesi StudentPlayer.UseTerminal, Close düğmesi QuizPanelUI.Hide çağırır. InputField.onEndEdit üzerinden gönderim bağlamayın.
4. LabHud'a iki can dolgusu, can/kombo/aşama etiketleri, sonuç paneli/yazıları ve geçiş paneli/yazısı atayın. Retry düğmesi LabHud.Restart çağırır. ProfessorSpeechUI'ya Combat, sahne kamerası, balon RectTransform'u ve konuşma Text'i atayın.
5. Canvas Screen Space Overlay, CanvasScaler Scale With Screen Size (1600x1000, Match=0,5) kullanır. EventSystem seçili giriş altyapısına uygun UI modülünü taşır. LabInput'a öğrenci ve QuizPanelUI atayın. CombatFeedback'e savaş, terminal, kamera sarsıntısı, kare sprite ve font bağlayın.

Oda x=-12..12, y=-13..13 boyutlarındadır. Sütunlar x=-9,-2,2,9; ana koridorlar x=-5,5 ve x=5,5 konumundadır. Sekiz sıra y=7,5'ten 2,35 aralıkla iner. Duvarlarda ve masalarda BoxCollider2D; sağ üst kapıda içeri dönen yaprak collider'ı bulunur. Oyuncu ikinci sıranın sol masasındadır. Hoca mobilyadan arındırılmış waypoint rotası izler; masa düzenini değiştirirseniz rotayı da güncelleyin.

## Piksel kamera ve kontroller

Sprite'lar 16 PPU, Point filtre, sıkıştırmasız ve mipmap kapalı üretilir. 2D Pixel Perfect paketini kurarsanız oluşturucu Pixel Perfect Camera'yı otomatik ekler: Assets PPU=16, Reference Resolution=480x480. Kamera orthographic size=15 kullanır. Kamera/URP anti-aliasing ve post-process yumuşatmasını kapatın. Yeni sanat eklerken Türkçe metin fontunu ayrı koruyun.

`Assets/Editor/LabSceneSetupRegressionTests.cs`, yalnızca `Temp/OopLabSetupVerification` adlı izole Unity projesinde batch çalışır. Ana sahnenizde test çalıştırmayı reddeder. Kontroller soru örneklerini, hatalı girdileri, Türkçe glifleri, kurulum/tekrar kurulum/Undo/Redo davranışını ve iki hocanın kazanma-kaybetme akışlarını kapsar.
