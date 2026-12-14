# Hoca: volta ve armut

Değişen dosyalar: `Assets/Scenes/SampleScene.unity`, `Assets/HocaVolta.cs`, `Assets/Scripts/Characters/ProfessorBoss.cs`, `Assets/Scripts/Combat/CodingCombatController.cs`, `Assets/Scripts/Combat/CombatFeedback.cs`, `Assets/Scripts/Combat/PearProjectile.cs`, `Assets/Scripts/Editor/LabSceneSetup.cs`, `Assets/Editor/HocaSceneIntegration.cs`, `Assets/Editor/HocaFeatureVerification.cs` ve eski sağlık regresyonlarını ayrı tutan `Assets/Editor/LabSceneSetupRegressionTests.cs`. Ayrıca iki prefab, Animator Controller, üç yürüyüş klibi, iki yeni tek seferlik klip ve atlas/armut import ayarları kaydedildi.

Ana sahne `Assets/Scenes/SampleScene.unity` dosyasıdır. Tek öğretmen `Hoca` nesnesidir. `ProfessorBoss` bu nesnede sağlık ve eski oyun arayüzünü korur; konumu yalnızca `HocaVolta` değiştirir. Eski `Prof` / `Professor Boss` karakteri kaldırılmıştır. Yeniden sınıf oluşturma komutu da `Assets/Prefabs/Hoca.prefab` kullanır.

Volta köşeleri: (-5.5, 8.7), (5.5, 8.7), (5.5, -11.65), (-5.5, -11.65). Başlangıç yeni karakterin önceki konumuna yakındır; ilk hareket sağadır. Rota ön boşluğu, sağ koridoru, son sandalyelerin altını ve sol koridoru izler. Kurulum, hoca gövdesinin rotasını sahnedeki BoxCollider2D engellerine karşı örnekleyerek doğrular.

Atlas 4x5 olarak 128x128 karelere dilimlenir. Sprite pivotu ayak hizasındadır; filtre Point, sıkıştırma kapalıdır. Animator kök hareketi kapalıdır. Klipler 8 FPS kullanır:

| Durum | Üstten sıra | Döngü | Olay |
| --- | --- | --- | --- |
| Volta_Yatay | 1 | Evet | Sola giderken flipX |
| Volta_Asagi | 2 | Evet | Yok |
| Volta_Yukari | 3 | Evet | Yok |
| Armut_Atma | 4 | Hayır | 3. kare, 0.25 sn: ArmutuFirlat |
| Hasar_Alma_Armut | 5 | Hayır | 2. kare, 0.125 sn: ArmutKafaCarpmasi |

Tek seferlik klipler sonunda `EylemBitti` çağırıp volta durumuna döner. Animator'ın `Saldir` ve `Hasar` tetikleyicileri ilgili Any State geçişlerine bağlıdır. Saldırı/hasar boyunca hareket durur. Üçüncü kare için `2 / FPS`, ikinci kare için `1 / FPS` zamanları kullanılır; kare sayımı 1'den başlar.

Yanlış kod gönderimi mevcut saldırı tetikleyicisidir: artık anlık yumruk/hasar yerine hoca elinden gerçek armut çıkar. Doğru kod da monitörden hocaya armut gönderir. `PearProjectile`, atanmış hedefe temas ettiğinde yalnızca bir kez `LabCharacter.TakeDamage` çağırır; mermi sprite'ı ve collider'ı hemen kapatılır, nesne kaldırılır. Hocanın isabet ve sekme görselleri son atlas satırında hazırdır; ikinci bir çarpışan armut oluşturulmaz. Soru süresi sınırı yoktur.

Prefablar `Assets/Prefabs/Hoca.prefab` ve `Assets/Prefabs/Armut.prefab` altındadır. Öğrenci, HUD, savaş ve konuşma referansları sahnedeki yeni `ProfessorBoss` bileşenine taşınmıştır. Prefabın öğrenci referansı sahneye özgü olduğundan kurulum sırasında atanır.

Bağlantıları yeniden kurmak için **Tools > Hoca > Volta ve Armut Bağlantılarını Kur** kullanılabilir. Bu komut aktif sahneyi kaydeder. **Tools > Hoca > Play Mode Özelliklerini Doğrula** tam bir turu hızlandırılmış oyun zamanıyla test eder; saldırı ve hasar kontrollerini normal hızda yapar, sonunda Play Mode'dan çıkar. Sonuç `Temp/HocaVerification.result` dosyasına yazılır. Testler sırasında verilen hasar Play Mode sonlanınca geri alınır.
