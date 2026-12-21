# OPP Lab Battle geliştirme planı

İlk adım sınıf atmosferi ve temel sesler. Diğer özelliklerin sırası, ilk oynanabilir sürümleri için tahmini zorluğa göre belirlendi.

## 1. Ders ilerledikçe değişen sınıf · Kolay

- [x] OOP1 sabah ışığıyla başlar. OOP2 geçişinde sınıfın sağından gün batımı ışığı gelir.
- [x] Bölüm geçişi sırasında arka plan 2,4 saniyede değişir. Terminal, kod renkleri ve can göstergeleri korunur.
- [ ] OOP3 oynanabilir olduğunda mevcut gece görünümünde yağmur ve monitör ışıklarını deneyelim.
- **Kontrol** — Yeni oyun sabah başlıyor mu? Gün batımında armut ve karakterler hâlâ ayırt ediliyor mu?

### Sesleri ne zaman ekleyelim?

- [x] **İlk aşama** — Başla, terminal açılışı, doğru ve yanlış cevap, iki farklı armut isabeti, bölüm geçişi, zafer ve yenilgi. Menüdeki ses düğmesi ve F8 aynı ayarı değiştirir. Ayar sonraki oyunda korunur.
- [x] **Tahta** — Yazı başladığında kısa bir tebeşir sesi çalar. Menüdeki ses ayarı bu efekti de kapsar.
- [ ] **Sınıf** — Seyrek klavye seslerini deneyelim. Ders çalışırken rahatsız etmemeleri için soru ekranında azaltalım.
- [ ] **Masaüstü ve sohbet** — Pencere, dosya ve mesaj sesleri ekleyelim. Arka arkaya gelen mesajlarda tek bildirim çalalım.
- [ ] **Oynanış oturduğunda** — Menü müziği ve düşük sesli ders döngülerini deneyelim. Müzik ve efekt seviyeleri ayrı ayarlanabilsin. Son ses dengesini gerçek hoparlör ve kulaklıkla kontrol edelim.

Görselleri yeniden üretmek için `node Tools/DrawLab.cjs`, sesler için `node Tools/DrawSounds.cjs` çalıştırılır.

## 2. Sınıf arkadaşları · Kolay–orta

- [x] Mert kulaklıkla uyuklar. Ece defterine not alır. Deniz yan sıradan oyuncuya döner. Her öğrencinin dört pozdan oluşan bir animasyonu var.
- [x] İki doğru üst üste gelince Ece, seri bozulunca Deniz, kritik isabette Mert tepki verir. Terminal açıkken yalnızca en son tepki bekler. Sınıfa dönünce tek balon gösterilir. Menü, saldırı ve bölüm geçişinde balonlar kapanır.
- **Kontrol** — Öğretmenin modeli ve yürüyüş rotası, masa düzeni, kapı ve armutların isabeti değişmeden kaldı mı?

## 3. Alper Hoca'nın tahtası · Orta

- [x] İpucu istendiğinde hoca mevcut koridorları kullanarak tahtanın önüne gider. Yazı bitince kısa süre durup yürüyüşüne döner. Oyuncu her an cevap verebilir.
- [x] 51 sorunun her birinde ayrı bir tahta notu bulunur. Örneğin kalıtım için `class Kedi : Hayvan { }` gösterilir. Özel örnek girilmemişse mevcut ipucu kullanılır.
- [x] Terminaldeki önizleme hemen açılır. Esc ile sınıf izlenebilir. İpucu gizlendiğinde, cevap gönderildiğinde veya soru değiştiğinde tahta temizlenir.
- **Kontrol** — İpucu cevabı doğrudan veriyor mu? Saldırı başladığında hoca hareketine ve saldırısına devam edebiliyor mu?

## 4. Kullanılabilir bilgisayar · Orta–zor

Oyunun ana arayüzü için en yüksek öncelikli özellik. Önce tek bir çalışan masaüstü akışı kuralım.

- [ ] Bilgisayara oturunca masaüstü açılsın. Görev çubuğundan açık pencereye dönülebilsin.
- [ ] **Terminal** görev metnini ve sonuçları göstersin. **Kod Editörü** aynı sorunun taslağını açsın. İkisinde de tek bir gönderim ve değerlendirme akışı kullanılsın.
- [ ] **Ders Notları** aktif konunun kısa özetini açsın. **Çöp Kutusu** içindeki silinmiş bir not geri yüklenebilsin. Örnek dosya adı `final_kesin_cikacaklar.txt`.
- [ ] Saldırıda masaüstü geçici olarak küçülsün. İsabetten sonra oyuncu aynı pencereye dönsün. Sınıfı izlemek için elle küçültme de olsun.
- **Kontrol** — Yarım kod yazıp notlara geç, geri dön ve gönder. Taslak, imleç, seçilen hata nedeni ve soru korundu mu? Tek gönderimde yalnızca bir saldırı oldu mu?

## 5. Sınıfın WhatsApp grubu · Orta–zor

- [ ] Masaüstüne sınıf sohbetini ekleyelim. İkinci adımda tanıştığımız öğrenciler kendi isimleri ve portreleriyle yazsın. Mesajlar oyun içinde hazırlanmış diyaloglardan gelsin.
- [ ] İlk terminal açılışında “Beyler, hoca sınıfta mı?” mesajı gelsin. Ardından “Sınav başladı.” ve “NE SINAVI” yanıtları görünsün. Alper Hoca katılınca bir mesaj silinsin.
- [ ] Bildirimleri sessize alma, okunmamış mesaj sayısı ve sohbet geçmişi olsun. Açılış esprisi aynı oyunda bir kez oynasın.
- **Kontrol** — Bildirim yazı yazarken klavye odağını alıyor mu? Hocanın konuşması ve isabet anıyla çakışıyor mu?

## 6. Yazdığın kodun sonucunu sınıfta gör · Zor

- [ ] Önce tek bir döngü sorusu hazırlayalım. Oyuncudan üç armut gönderen döngüyü yazmasını isteyelim. Doğru cevapta üç armut sırayla uçsun.
- [ ] İlk sürümde doğrulanmış cevaba bağlı, önceden tanımlanmış bir oyun etkisi kullanalım. Oyuncunun C# metnini doğrudan çalıştırmayalım.
- [ ] Toplam hasarı üç isabete paylaştıralım. Kalanı son isabete ekleyelim. Seri bir kez artsın. Son isabetten önce yeni soru açılmasın.
- [ ] Sonraki örneklerde kurucu metot armudu oluştursun, kalıtım özel bir armut türünü açsın.
- **Kontrol** — 140 hasar 46 + 46 + 48 olarak uygulanıyor mu? Yanlış cevapta öğrenci saldırısı engelleniyor mu? Hoca ilk isabette yenilirse bölüm yalnızca bir kez değişiyor mu?

## Sonraya ayrılan fikirler

- Alper Hoca yenildiğinde “Demek ki dersi dinleyenler de varmış.” desin.
- Geçerli alternatif çözümleri daha geniş kapsamda tanıyan cevap değerlendirmesi.
- Yanlışlarım defterinde soru, öğrencinin cevabı, hata nedeni ve açıklamalı çözüm. Masaüstünden açılabilir.
- Oyun sonu harf notu ve karne. Notlandırma yöntemi henüz seçilmedi.

Birden fazla oyun sonu kapsam dışında. Diğer fikirler yeniden değerlendirilene kadar bu plana dahil değil.
