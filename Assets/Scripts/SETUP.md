# OOP Laboratuvar Savaşı

## Kurulum ve oynanış

1. Projeyi Unity **6000.6.7f1** ile açın ve derlemenin tamamlanmasını bekleyin.
2. `Assets/Scenes/SampleScene.unity` sahnesini açıp Play'e basın. Alper Hoca'nın konuşması bitince **Başla** ile sınıfa geçin. Yazıyı hemen tamamlamak için konuşma kutusuna tıklayabilirsiniz.
3. **E** ile terminali açın. Solda görevi ve varsa örnek kodu inceleyin. Sağda yanıtınızı yazın. Hata sorusunda ayrıca üç seçenekten birini işaretleyin.
4. **İpucu** ile yardım alın. **Temizle** yanıtı ve seçimi sıfırlar. **Esc** terminali kapatır. Aynı soruya dönünce taslağınız korunur.
5. **Enter** yeni satıra geçer. **Ctrl + Enter** veya **Gönder** yanıtı gönderir. Boş yanıt ve eksik neden seçimi hasar vermez.
6. Yanıtı gönderince terminal kısa süreliğine çekilir. Kamera armudu kimin attığını ve isabet anını gösterir. Terminal geri geldiğinde örnek çözümü ve açıklamayı inceleyin. **Devam et** veya **Ctrl + Enter** ile ilerleyin. Aşama geçişleri ve oyun sonu otomatik açılır.

Eski sahneler Play sırasında yeni terminali ve eksik soru türlerini otomatik yükler. **Tools > Kurulumu Yap** mevcut sınıfı yeniden oluşturur. Bu işlem yalnızca kalıcı düzeni yeniden üretmek için gereklidir. **Tools > OOP Lab > Create Playable Lab Scene** ayrı bir sahne oluşturur.

## Alper Hoca'nın konuşmaları

`ProfessorSpeechUI` açılış metnini ve soru sırasında gösterilen iki mesajı içerir. İlk mesaj, terminal aynı soruda 20 saniyeden uzun süre açık kalınca gelir. İkincisi 40 saniyeden sonra görünür. **Esc** ile kapatıp açmak geçen süreyi korur. Yeni soru süreyi sıfırlar. Yanıt gönderilince mesaj kapanır. Çözüm inceleme süresi hesaba katılmaz.

## İki hoca ve zorluk

- İlk hoca **Alper Gülbe (OOP 1)**. Her doğru yanıt zorluğu bir artırır; 1–12 aralığı kullanılır. Yanlış yanıt öğrenciden 18 motivasyon götürür ve aynı zorlukta başka soru veya yeniden deneme sunar. Beklemek hasar vermez.
- Temel hasar `20 + 3 * DifficultyLevel` olarak artar. İlk armut x1 boyutunda gelir. Her doğru yanıt bir sonraki atışın çarpanına 0,25 ekler. Armudun eni, boyu ve verdiği hasar aynı çarpanla x3 sınırına kadar büyür. x2 ve üzeri atışlarda **KRİTİK!** görünür. Yanlış yanıt komboyu sıfırlar.
- Hoca sağlığı, fabrika verileriyle kesintisiz doğru bir turda bütün zorluklar görülecek şekilde hesaplanır. Kombo bozulursa son zorlukta ek doğru yanıtlar gerekebilir.
- Alper Hoca'nın canı sıfırlanınca **Alper Gülbe Dersi Geçildi! OOP 2 Boss'una Geçiliyor...** bildirimi görünür. 3,5 saniye boyunca gönderim kilitlenir; ardından hocanın canı yenilenir, kombo ve zorluk sıfırlanır ve düzenleyici yeniden açılır. Öğrencinin mevcut motivasyonu korunur.
- İkinci hoca **OOP 2 Boss (Yakında / Stage 2)**. Genişletilmeye hazır üç soruluk, üç zorluklu bir ön izleme içerir. Bu hocayı yenmek kazanma ekranını açar. Öğrencinin motivasyonunun bitmesi kaybetme ekranını açar.

## Sınıf görselleri

`Assets/Resources/Lab` klasöründe sınıfı oluşturan `NightCampus.png` ve `LabDetails.png` bulunur. `AlperDialogueLayout`, portreyi ve ismi `AlperDialogue.png` görselinin sol bölümünden alır. Masa ve koltuk konumları, kapı menteşesi ve hoca çizimleri sahneden gelir. Sınıfın piksel çizimlerini düzenlemek için `Tools/DrawLab.cjs` dosyasını değiştirip proje kökünde `node Tools/DrawLab.cjs` çalıştırabilirsiniz. Oynamak için Node.js gerekmez.

## Soru bankası

OOP 1'de 12 seviyeye dağılmış 48 soru, OOP 2 ön izlemesinde 3 soru bulunur. Her OOP 1 seviyesinde çıktı bulma, kod tamamlama, hata ayıklama ve kısa kod yazma türlerinden birer soru vardır. Dört seviyelik her grupta her tür bir kez seçilir. Hata sonrası aynı seviyede farklı bir alıştırma gelir. Kurulum, `Assets/Scripts/Generated/Questions` altında OOP 1 için `Lab_OOP1_`, OOP 2 için `ML_OOP2_` önekli dosyalar üretir.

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

Yeni soru için **Assets > Create > OOP Lab > Kodlama Sorusu** kullanın. Aşamayı, seviyeyi ve `Kind` alanını seçin. `Topic`, `Title`, `QuestionPrompt`, gerekirse `CodeSnippet`, `CompilerHint`, `Explanation` ve `BaseDamage` alanlarını doldurun. `AcceptedExamples` dizisinin ilk öğesi sonuç ekranındaki örnektir. Çıktı sorularında kabul edilen metinleri bu diziye yazın. Kod sorularında ayrıca `ValidationPatterns` desenlerini girin. Hata sorularında `Causes` dizisinin ilk öğesi doğru neden, diğer ikisi çeldiricidir. Sıralama oyuncuya gösterilirken karıştırılır. Soruyu CodingCombatController bileşeninin Questions dizisine ekleyin.

`Generate Sample Question Assets` geçerli düzenlemeleri korur; bozuk regex veya eksik veri içeren fabrika varlıklarını onarır. Eski çoktan seçmeli soru varlıkları silinmez, ancak yeni sahneye bağlanmaz. Çalışma anında eksik aşama, seviye ve türler geçici fabrika sorularıyla tamamlanır.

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
2. QuizPanelUI, LabHud ve ProfessorSpeechUI bileşenlerini aktif Canvas kökünde tutun. QuizPanelUI için combat ve panel referansları gereklidir. TerminalEditorLayout denetimleri oluşturur ve eski denetimleri yeniden kullanır.
3. Giriş alanı düz metin ve en fazla 2000 karakter kabul eder. LabInput açma ve kapatma tuşlarını, QuizPanelUI gönderme ve devam tuşlarını işler. InputField.onEndEdit üzerinden gönderim bağlamayın.
4. LabHud'a iki can dolgusu, can/kombo/aşama etiketleri, sonuç paneli/yazıları ve geçiş paneli/yazısı atayın. Yeniden deneme düğmesi LabHud.Restart çağırır. QuizPanelUI, oyun başladığında ProfessorSpeechUI bağlantılarını ve eski sahnelerde eksik bileşeni otomatik kurar.
5. Canvas Screen Space Overlay, CanvasScaler Scale With Screen Size (1600x1000, Match=0,5) kullanır. EventSystem seçili giriş altyapısına uygun UI modülünü taşır. LabInput'a öğrenci ve QuizPanelUI atayın. CombatFeedback'e savaş, terminal, kamera sarsıntısı, kare sprite ve font bağlayın.

Oda x=-12..12, y=-13..13 boyutlarındadır. Sütunlar x=-9,-2,2,9; ana koridorlar x=-5,5 ve x=5,5 konumundadır. Sekiz sıra y=7,5'ten 2,35 aralıkla iner. Duvarlarda ve masalarda BoxCollider2D; sağ üst kapıda içeri dönen yaprak collider'ı bulunur. Oyuncu ikinci sıranın sol masasındadır. Hoca mobilyadan arındırılmış waypoint rotası izler; masa düzenini değiştirirseniz rotayı da güncelleyin.

## Piksel kamera ve kontroller

Sprite'lar 16 PPU, Point filtre, sıkıştırmasız ve mipmap kapalı üretilir. 2D Pixel Perfect paketini kurarsanız oluşturucu Pixel Perfect Camera'yı otomatik ekler: Assets PPU=16, Reference Resolution=480x480. Kamera orthographic size=15 kullanır. Kamera/URP anti-aliasing ve post-process yumuşatmasını kapatın. Yeni sanat eklerken Türkçe metin fontunu ayrı koruyun.

`Assets/Editor/LabSceneSetupRegressionTests.cs`, yalnızca `Temp/OopLabSetupVerification` adlı izole Unity projesinde batch çalışır. Ana sahnenizde test çalıştırmayı reddeder. Kontroller soru örneklerini, hatalı girdileri, Türkçe glifleri, kurulum/tekrar kurulum/Undo/Redo davranışını ve iki hocanın kazanma-kaybetme akışlarını kapsar.
