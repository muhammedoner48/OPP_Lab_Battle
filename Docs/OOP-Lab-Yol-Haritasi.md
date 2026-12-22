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
- [x] **Sınıf** — Klavye sesleri 13–28 saniye arayla duyulur. Soru çözerken klavye ve ders müziği kısılır.
- [x] **Masaüstü** — Bilgisayar açıldığında ve uygulamalar arasında geçiş yapıldığında kısa sesler çalar.
- [x] **Sohbet** — Arka arkaya gelen mesajlarda tek bildirim çalar. Sınıf grubu ayrıca sessize alınabilir.
- [x] **Müzik** — Menü ve ders için ayrı döngüler, OOP 2 geçişi için kısa bir melodi var. Menüde müzik ve efekt düzeyleri ayrı ayarlanır ve kaydedilir.
- [ ] **Dinleme testi** — Son ses dengesini gerçek hoparlör ve kulaklıkla kontrol edelim.

Görselleri yeniden üretmek için `node Tools/DrawLab.cjs`, sesler için `node Tools/DrawSounds.cjs` çalıştırılır.

## 2. Sınıf arkadaşları · Kolay–orta

- [x] Mert kulaklıkla uyuklar. Ece defterine not alır. Deniz yan sıradan oyuncuya döner. Her öğrencinin dört pozdan oluşan bir animasyonu var.
- [x] İki doğru üst üste gelince Ece, seri bozulunca Deniz, kritik isabette Mert tepki verir. Terminal açıkken yalnızca en son tepki bekler. Sınıfa dönünce tek balon gösterilir. Menü, saldırı ve bölüm geçişinde balonlar kapanır.
- **Kontrol** — Öğretmenin modeli ve yürüyüş rotası, masa düzeni, kapı ve armutların isabeti değişmeden kaldı mı?

## 3. Alper Hoca'nın tahtası · Orta

- [x] İpucu istendiğinde hoca mevcut koridorları kullanarak tahtanın önüne gider. Yazı bitince kısa süre durup yürüyüşüne döner. Oyuncu her an cevap verebilir.
- [x] 107 sorunun her birinde bir tahta notu bulunur. Örneğin kalıtım için `class Kedi : Hayvan { }` gösterilir. Özel örnek girilmemişse mevcut ipucu kullanılır.
- [x] Terminaldeki önizleme hemen açılır. Esc ile sınıf izlenebilir. İpucu gizlendiğinde, cevap gönderildiğinde veya soru değiştiğinde tahta temizlenir.
- **Kontrol** — İpucu cevabı doğrudan veriyor mu? Saldırı başladığında hoca hareketine ve saldırısına devam edebiliyor mu?

## 4. Kullanılabilir bilgisayar · Orta–zor

- [x] E ile ilk açılışta masaüstü görünür. Görev çubuğu uygulamaları değiştirir. Açık uygulamanın simgesine tekrar basınca masaüstüne dönülür.
- [x] Kod yazma, ipucu ve değerlendirme **Terminal** içinde. Monitör çerçevesi tüm uygulamaları çevreler.
- [x] **Ders Notları** mevcut konuyu özetler. **Çöp Kutusu** içindeki `final_kesin_cikacaklar.txt` geri yüklenince o oyun boyunca Ders Notları'nda açılabilir.
- [x] Armut saldırısı sırasında ekran gizlenir. İsabetten sonra etkin pencere geri gelir. Esc ile sınıfa, E ile aynı pencereye dönülür.
- **Kontrol** — Yarım kod yazıp notlara geç, geri dön ve gönder. Taslak, imleç, seçilen hata nedeni ve soru korundu mu? Tek gönderimde yalnızca bir saldırı oldu mu?

## 5. Sınıfın WhatsApp grubu · Orta–zor

- [x] Masaüstündeki WhatsApp simgesi oyun içi sınıf grubunu açar. Mert, Deniz, Ece ve Alper Hoca kendi portreleriyle yazışır. Oyun dışına mesaj gönderilmez.
- [x] Bilgisayar ilk açıldığında Mert sınavı öğrenir. Alper Hoca katılınca Mert’in mesajı silinir. İlk ipucu, ilk hata, üç doğru ve OOP 2 geçişi de sohbeti tetikler.
- [x] Görev çubuğu okunmamış mesaj sayısını gösterir. Grup ekranında bildirimler sessize alınabilir ve geçmiş sayfalanabilir. Sohbet ve tercih o oyun boyunca korunur.
- [x] Açılış diyaloğundan sonra “Notlar kimde?” ve “Mert, uyandın mı?” seçenekleriyle konuşmaya katılmak mümkündür.
- **Kontrol** — Bildirim yazı yazarken klavye odağını alıyor mu? Hocanın konuşması ve isabet anıyla çakışıyor mu?

## 6. Yazdığın kodun sonucunu sınıfta gör · Zor

- [x] OOP 1’in 5. seviyesinde üçlü atış döngüsü yazılır. Her atışta sayaç ve atış sırası görünür.
- [x] Doğrulanmış cevap önceden tanımlanmış bir oyun etkisini tetikler. Oyuncunun C# metni doğrudan çalıştırılmaz.
- [x] Toplam hasar üç isabete bölünür, kalan son isabete eklenir. Seri bir kez artar. Atışlar bitene kadar yeni soru açılmaz.
- [x] 8. seviyede kurucuya verilen tür buz armudunu oluşturur. 9. seviyede kalıtım hatası düzeltilince alevli armut fırlatılır. İki tür de aynı hasar kurallarını kullanır.
- **Kontrol** — 140 hasar 46 + 46 + 48 olarak uygulanıyor mu? Yanlış cevapta öğrenci saldırısı engelleniyor mu? Hoca ilk isabette yenilirse bölüm yalnızca bir kez değişiyor mu?

## 7. Alper Hoca’nın yenilgi konuşması

- [x] Son isabetin ardından kamera hocaya yaklaşır ve “Demek ki dersi dinleyenler de varmış...” diye başlayan konuşma açılır.
- [x] Konuşma kutusuna tıklamak yazıyı tamamlar. “OOP 2’ye geç” düğmesiyle veya metin tamamlandıktan beş saniye sonra geçiş başlar.

## 8. Yanlışlarım defteri

- [x] Masaüstünden ve görev çubuğundan açılır. Son 40 yanlış deneme bu cihazda saklanır, en yeni deneme önce gösterilir.
- [x] Soru, gönderilen yanıt, hata açıklaması ve örnek çözüm birlikte görünür. Hata ayıklama sorularında seçilen neden ile doğru neden ayrıca gösterilir.

## 9. Oyun dengesi

- [x] OOP 1’de yanlış yanıt 1–4. seviyelerde 14, 5–8. seviyelerde 16, 9–12. seviyelerde 18 motivasyon götürür. Yanlışta aynı seviyede kalınır.
- [x] Doğru cevap çarpanı 0,25 artırır. Yanlış cevap 0,50 azaltır. Çarpan 1 ile 3 arasında kalır. Üçlü atış tek cevap sayılır.
- [x] Alper Hoca 1096 canla başlar. Hatasız oyuncu 12 seviyenin hepsini görür. Çarpan kaybı son seviyede ek soru gerektirebilir.
- [x] OOP 2 başlarken motivasyon 100’e tamamlanır. İkinci bölümde Alper Hoca 1453 canla başlar. 1–5. haftalarda yanlış cevap 16, 6–10. haftalarda 18, 11–14. haftalarda 20 motivasyon götürür.

Unity’de **Tools → OOP Lab → Oyun Dengesini Test Et** seçeneği her doğruluk oranı için 10.000 oyunu simüle eder. Sonuçlar Console penceresinde görünür. Model varsayılan soru hasarlarını kullanır ve her cevapta doğru yanıt olasılığını sabit tutar. Gerçek oyuncu verisi içermez.

## 10. OOP 2 · Alper Hoca’nın ikinci sınavı

[Iğdır Üniversitesi Nesneye Dayalı Programlama II öğretim planı](https://ogrenci.igdir.edu.tr/ogrenci/ebp/course.aspx?zs=1&mod=1&kultur=tr-tr&program=509&did=20709&mid=31408&pmid=1009) esas alındı. Sorular oyun için özgün olarak yazıldı.

- [x] 14 haftanın her birinde kod yazma, çıktı bulma, hata ayıklama ve kod tamamlama türlerinden birer soru var. İlk denemelerde sırasıyla 7, 3, 3 ve 1 soru seçilir. Hata ayıklamada neden seçimi ve kod düzeltmesi birlikte değerlendirilir.
- [x] 1–5. haftalarda koleksiyonlar, 6–8. haftalarda temsilciler ve olaylar, 9–14. haftalarda sınıflar, kalıtım, çok biçimlilik ve arayüzler işlenir. Son hafta ilk görev soyut bir sınıftan türeyen somut bir sınıf yazmaktır.
- [x] Gün batımı müziği, hareketli mor halka, kristaller ve özel armut yalnızca ikinci bölüme aittir. OOP 3 final bölümü olarak ayrılmıştır.

## Sonraya ayrılan fikirler

- Geçerli alternatif çözümleri daha geniş kapsamda tanıyan cevap değerlendirmesi.
- Oyun sonu harf notu ve karne. Notlandırma yöntemi henüz seçilmedi.

Birden fazla oyun sonu kapsam dışında. Diğer fikirler yeniden değerlendirilene kadar bu plana dahil değil.
