using System.Collections.Generic;
using UnityEngine;

namespace OopLab
{
    /// <summary>Four formats per tier, three playable code examples and the OOP 2 preview.</summary>
    public static class SampleQuestionFactory
    {
        public static int MaxDifficulty(CourseLevel stage) => stage == CourseLevel.OOP1 ? 12 : 3;
        public static int DamageAt(int level) => 20 + level * 3;
        public static int BossHealth(CourseLevel stage)
        {
            int health = 0;
            for (int i = 1; i <= MaxDifficulty(stage); i++)
                health += Mathf.RoundToInt(DamageAt(i) * (1f + Mathf.Min(i - 1, 8) * 0.25f));
            return health;
        }

        public static List<CodingQuestionSO> Create()
        {
            var bank = new List<CodingQuestionSO>();
            string topic = "";
            CodingQuestionSO Add(int level, QuestionKind kind, string title, string boardExample, string prompt, string snippet,
                string hint, string explanation, string[] causes, params string[] answers)
            {
                var question = ScriptableObject.CreateInstance<CodingQuestionSO>();
                question.name = "Lab_OOP1_" + level.ToString("00") + "_" + kind;
                question.CourseLevel = CourseLevel.OOP1;
                question.DifficultyLevel = level;
                question.Kind = kind;
                question.Title = title;
                question.BoardExample = boardExample;
                question.Topic = topic;
                question.QuestionPrompt = prompt;
                question.CodeSnippet = snippet;
                question.CompilerHint = hint;
                question.Explanation = explanation;
                question.Causes = causes;
                question.AcceptedExamples = answers;
                if (kind != QuestionKind.Output)
                    question.ValidationPatterns = System.Array.ConvertAll(answers, Pattern);
                question.BaseDamage = DamageAt(level);
                bank.Add(question);
                return question;
            }
            void Demonstrate(CodingQuestionSO question, CodeEffect effect)
            {
                question.Effect = effect;
                question.name += "_" + effect;
            }

            // 1. Konsol ve metin
            topic = "Konsol ve metin";
            Add(1, QuestionKind.Output, "Turnike", "Write(\"A\"); Write(\"B\");  // AB",
                "Ali, kartını okuttu. Konsolda tam olarak ne görünür?",
                "Console.Write(\"Lab\");\nConsole.Write(2);\nConsole.WriteLine(\" açık\");",
                "Write ile WriteLine arasındaki satır sonu farkına dikkat et.",
                "Write satır atlamaz. Son metnin başında bir boşluk var.", null,
                "Lab2 açık");
            Add(1, QuestionKind.Complete, "İsim kartı", "Read tek karakter okur. Ya satır?",
                "Öğrencinin yazdığı satırı ad değişkenine almak için boşluğa hangi metot adı gelmeli?",
                "string ad = Console.___();\nConsole.WriteLine(\"Hoş geldin \" + ad);",
                "Tek karakter yerine satırın tamamını oku.",
                "ReadLine, Enter tuşuna kadar girilen satırı metin olarak okur.", null,
                "ReadLine");
            Add(1, QuestionKind.Debug, "Yoklama", "\"renk\" -> metin    renk -> değer",
                "Ekranda Duru yazması beklenirken ad görünüyor. Neden? İkinci satırı düzelt.",
                "string ad = \"Duru\";\nConsole.WriteLine(\"ad\");",
                "Tırnak içinde yazılan şeyin değerini düşün.",
                "Tırnaklar içindeki ad sabit bir metindir. Değişkenin değerini göstermek için tırnakları kaldır.",
                new[] { "Değişken adı metin olarak yazılmış.", "İlk satırda değer atanmamış.", "WriteLine metin kabul etmiyor." },
                "Console.WriteLine(ad);");
            Add(1, QuestionKind.Write, "Laboratuvar açıldı", "WriteLine(\"A\") -> alt satıra geç",
                "İlk satıra OOP 1, ikinci satıra Hazır yazdır. İki Console.WriteLine çağrısı kullan.",
                "// Beklenen çıktı\nOOP 1\nHazır",
                "Her satır için ayrı bir çağrı kullan.",
                "Her WriteLine çağrısından sonra imleç bir sonraki satıra geçer.", null,
                "Console.WriteLine(\"OOP 1\");\nConsole.WriteLine(\"Hazır\");");

            // 2. Değişkenler ve işlemler
            topic = "Değişkenler ve işlemler";
            Add(2, QuestionKind.Output, "Paylaşım", "11 / 3 -> 3      11 % 3 -> 2",
                "Yedi armut iki gruba eşit paylaştırılıyor. Ekranda ne görünür?",
                "int armut = 7;\nConsole.Write(armut / 2);\nConsole.Write(\" + \");\nConsole.Write(armut % 2);",
                "Bölüm ile kalanı sırayla hesapla.",
                "İki int bölündüğünde bölüm 3 olur. % işleci kalan 1 armudu verir.", null,
                "3 + 1");
            Add(2, QuestionKind.Complete, "Kontenjan", "a = 5;  // Atama mı, eşitlik mi?",
                "Dolu masa sayısı kapasiteye eşitse labDoldu doğru olmalı. Boşluğa eşitlik işlecini yaz.",
                "int dolu = 8;\nint kapasite = 8;\nbool labDoldu = dolu ___ kapasite;",
                "Atama ve karşılaştırma işleçlerini ayır.",
                "== iki değeri karşılaştırır ve bool üretir.", null,
                "==");
            Add(2, QuestionKind.Debug, "Yarım puan", "5 / 2 -> 2      5.0 / 2 -> 2.5",
                "Ortalama 4,5 olmalı ama değişkende 4 var. Neden? Yalnızca ikinci satırı düzelt.",
                "int toplam = 9;\ndouble ortalama = toplam / 2;",
                "İşlemin sonucu hangi anda double oluyor?",
                "Bölme atamadan önce iki int ile yapılır. Bir tarafı double yapmak kesri korur. (double)toplam / 2 de geçerlidir.",
                new[] { "Bölme iki tam sayıyla yapılıyor.", "double kesir saklayamıyor.", "Atama sonucu yukarı yuvarlıyor." },
                "double ortalama = toplam / 2.0;",
                "double ortalama = (double)toplam / 2;",
                "double ortalama = toplam / 2d;",
                "double ortalama = toplam / (double)2;",
                "double ortalama = toplam / 2.0d;");
            Add(2, QuestionKind.Write, "Kalan süre", "26 / 10 -> 2     26 % 10 -> 6",
                "Bir oturum 125 saniye sürüyor. sure değişkeninin tam dakika kısmını dakika, artan saniyeyi saniye adlı iki int değişkene ata.",
                "int sure = 125;",
                "Bir dakika 60 saniyedir. Bölümü ve kalanı ayrı hesapla.",
                "Bölüm 2 dakikayı, kalan 5 saniyeyi verir. Sabit sonuçlar yerine sure üzerinden hesapla.", null,
                "int dakika = sure / 60;\nint saniye = sure % 60;",
                "int dakika = sure / 60, saniye = sure % 60;",
                "int dakika = sure / 60; int saniye = sure - dakika * 60;");

            // 3. Koşullar ve sınırlar
            topic = "Koşullar ve sınırlar";
            Add(3, QuestionKind.Output, "Son şans", "x = 2; x--;   // Şimdi x kaç?",
                "Bu iki koşulun ardından ekrana ne yazılır?",
                "int can = 1;\nif (can > 0) can--;\nif (can == 0) Console.Write(\"Bitti\");\nConsole.Write(\"!\");",
                "İki if de sırayla çalışıyor.",
                "İlk koşul canı sıfıra indirir. İkinci if güncel değeri kontrol eder. Ünlem her durumda yazılır.", null,
                "Bitti!");
            Add(3, QuestionKind.Complete, "Geçiş notu", "49: hayır    50: evet    51: evet",
                "50 puan da geçer sayılıyor. Tek bir karşılaştırma işleciyle koşulu tamamla.",
                "if (puan ___ 50)\n{\n    Console.WriteLine(\"Geçti\");\n}",
                "Geçme sınırının kendisi de kabul edilmeli.",
                "Eşitlik sınırını dahil etmek için büyük veya eşit kullanılır.", null,
                ">=");
            Add(3, QuestionKind.Debug, "Boş sınıf", "if (acik) { Baslat(); }",
                "Hiç öğrenci yokken bile Ders başladı yazıyor. Neden? Koşul satırını düzelt.",
                "int mevcut = 0;\nif (mevcut > 0);\n{\n    Console.WriteLine(\"Ders başladı\");\n}",
                "Koşulun hemen sonrasına bak.",
                "Koşuldan sonraki noktalı virgül boş bir komut oluşturur. Alttaki blok koşuldan bağımsız çalışır.",
                new[] { "Noktalı virgül if gövdesini bitiriyor.", "Koşul sıfır için doğru oluyor.", "Süslü parantezler koşulu tersine çeviriyor." },
                "if (mevcut > 0)");
            Add(3, QuestionKind.Write, "Bonus hakkı", "if (tur >= 4) yildiz += 2;",
                "int türünde seri ve puan hazır. Seri 3 veya daha fazlaysa puana 5 ekleyen bir if bloğu yaz.",
                "// Başlangıç puanı 20 ise\n// seri = 2     puan = 20\n// seri = 3     puan = 25",
                "Önce seri için alt sınırı kontrol et.",
                "Koşul 3 değerini de içerir. puan = puan + 5 de aynı sonucu verir.", null,
                WithAlternative("seri >= 3", "seri > 2",
                    "if (seri >= 3)\n{\n    puan += 5;\n}",
                    "if (seri >= 3) puan += 5;",
                    "if (seri >= 3) { puan = puan + 5; }",
                    "if (seri >= 3) puan = puan + 5;"));

            // 4. Karar dalları
            topic = "Karar dalları";
            Add(4, QuestionKind.Output, "Çıkış izni", "!false -> true",
                "Terminal hangi mesajı gösterir?",
                "bool kartVar = true;\nbool dersBitti = false;\nif (!kartVar) Console.Write(\"Kart yok\");\nelse if (dersBitti) Console.Write(\"Çık\");\nelse Console.Write(\"Bekle\");",
                "İlk koşul kartVar değerini tersine çeviriyor.",
                "Kart olduğu için ilk koşul, ders bitmediği için ikinci koşul yanlıştır. Son dal çalışır.", null,
                "Bekle");
            Add(4, QuestionKind.Complete, "Telafi grubu", "İki koşul da doğru olmalı.",
                "Yalnızca 40 ile 49 arasındaki tam sayılar telafiye girsin. Boşluğa gereken mantıksal işleci yaz.",
                "if (puan >= 40 ___ puan < 50)\n    Console.WriteLine(\"Telafi\");",
                "İki sınır da aynı anda sağlanmalı.",
                "Alt ve üst sınır aynı anda sağlanmalıdır. || kullanılsaydı her tam sayı koşulu sağlardı.", null,
                "&&",
                "&");
            Add(4, QuestionKind.Debug, "Kaybolan yıldız", "Önce özel durum, sonra genel",
                "95 alan öğrenciye Geçti yazıyor. Neden? 90 ve üstü için Yıldız, 50–89 için Geçti yazacak şekilde dalları düzelt.",
                "if (puan >= 50) Console.Write(\"Geçti\");\nelse if (puan >= 90) Console.Write(\"Yıldız\");",
                "95 için hangi dal önce doğru oluyor?",
                "İlk doğru dal çalışınca zincir biter. 90 ve üzerini önce kontrol etmek gerekir.",
                new[] { "İlk dal yüksek puanları da kapsıyor.", "İki dal da her zaman çalışıyor.", "Karşılaştırma 95 değerini değiştiriyor." },
                "if (puan >= 90) Console.Write(\"Yıldız\");\nelse if (puan >= 50) Console.Write(\"Geçti\");",
                "if(puan>=90){Console.Write(\"Yıldız\");}else if(puan>=50){Console.Write(\"Geçti\");}",
                "if(puan>=90){Console.WriteLine(\"Yıldız\");}else if(puan>=50){Console.WriteLine(\"Geçti\");}",
                "if(puan>=90)Console.Write(\"Yıldız\");else if(puan>=50)Console.Write(\"Geçti\");",
                "if(puan>=90)Console.WriteLine(\"Yıldız\");else if(puan>=50)Console.WriteLine(\"Geçti\");");
            Add(4, QuestionKind.Write, "Tek mi çift mi?", "8 % 2 -> 0     9 % 2 -> 1",
                "int türünde masa hazır. Çift numaralı masalar için Sol, diğerleri için Sağ yazdıran bir if-else bloğu yaz.",
                "// Örnek ekran çıktıları\n// masa = 2     Sol\n// masa = 7     Sağ",
                "İkiye bölümden kalanı kontrol et.",
                "İkiye bölündüğünde kalan sıfırsa sayı çifttir.", null,
                "if (masa % 2 == 0)\n    Console.Write(\"Sol\");\nelse\n    Console.Write(\"Sağ\");",
                "if(masa%2==0){Console.Write(\"Sol\");}else {Console.Write(\"Sağ\");}",
                "if(masa%2==0){Console.WriteLine(\"Sol\");}else {Console.WriteLine(\"Sağ\");}",
                "if(masa%2==0)Console.Write(\"Sol\");else Console.Write(\"Sağ\");",
                "if(masa%2==0)Console.WriteLine(\"Sol\");else Console.WriteLine(\"Sağ\");",
                "if(masa%2!=0){Console.Write(\"Sağ\");}else{Console.Write(\"Sol\");}",
                "if(masa%2!=0){Console.WriteLine(\"Sağ\");}else{Console.WriteLine(\"Sol\");}",
                "if(masa%2!=0)Console.Write(\"Sağ\");else Console.Write(\"Sol\");",
                "if(masa%2!=0)Console.WriteLine(\"Sağ\");else Console.WriteLine(\"Sol\");");

            // 5. Döngüler
            topic = "Döngüler";
            Demonstrate(Add(5, QuestionKind.Write, "Üçlü atış", "0, 1, 2   ->   3 tur",
                "int i sayacını 0’dan başlat. Her turda bir artır ve ArmutFirlat() metodunu tam üç kez çağıran bir for döngüsü yaz.",
                "// Her çağrı bir armut fırlatır.\nvoid ArmutFirlat() { /* hazır */ }\n\n// Döngünü yanıt alanına yaz.",
                "Sayaç 3 olduğunda döngüye tekrar girilmemeli.",
                "i sırasıyla 0, 1 ve 2 oldu. Her turda bir armut uçtu. Üç isabet tek cevabın hasarını paylaşır.", null,
                TripleThrowExamples()), CodeEffect.TripleThrow);
            Add(5, QuestionKind.Output, "Atlanan sıra", "continue -> sonraki tur",
                "Döngü sona erdiğinde ekranda yan yana hangi rakamlar görünür?",
                "for (int i = 1; i <= 5; i++)\n{\n    if (i == 3) continue;\n    Console.Write(i);\n}",
                "continue o turdaki yazdırmayı atlar.",
                "continue yalnızca o turdaki kalan komutları atlar. 3 yazılmaz ve döngü 4 ile devam eder.", null,
                "1245");
            Add(5, QuestionKind.Complete, "Geri sayım", "int pil = 5; pil--;",
                "Çıktı 321 olsun ve döngü dursun. Boşluğa sayıyı bir azaltan ifadeyi yaz.",
                "int kalan = 3;\nwhile (kalan > 0)\n{\n    Console.Write(kalan);\n    ___;\n}",
                "Her turda sıfıra biraz daha yaklaş.",
                "--kalan veya kalan -= 1 de burada aynı işi yapar. Sıfıra ulaşınca koşul yanlış olur.", null,
                "kalan--",
                "--kalan",
                "kalan -= 1",
                "kalan = kalan - 1");
            Add(5, QuestionKind.Debug, "Bitmeyen yoklama", "i++ -> sayaç bir artar",
                "Amaç 1, 2 ve 3 numaralı sıraları yazdırmak. Sayaç neden hedefi geçemiyor? Döngüdeki son komutu düzelt.",
                "int sira = 1;\nwhile (sira <= 3)\n{\n    Console.WriteLine(sira);\n    sira--;\n}",
                "İkinci turda sira kaç olur?",
                "Sayaç 3 sınırına doğru artmalı. Azalınca 1, 0, -1 şeklinde sınırdan uzaklaşır.",
                new[] { "Sayaç yanlış yönde değişiyor.", "Döngü koşulu bir kez kontrol ediliyor.", "WriteLine sayacı sıfırlıyor." },
                "sira++;",
                "++sira;",
                "sira += 1;",
                "sira = sira + 1;");
            Add(5, QuestionKind.Write, "Çift sıralar", "i += 3 -> 0, 3, 6, 9",
                "Bir for döngüsüyle 2, 4, 6 ve 8 sayılarını ayrı satırlarda yazdır. Sayaç her turda iki artsın. Sayaç için int i kullan.",
                "// Beklenen çıktı\n2\n4\n6\n8",
                "Sayaç 2 ile başlayıp ikişer artmalı.",
                "2 ile başla ve 8 değerini de döngüye dahil et. i < 9 koşulu da uygundur.", null,
                "for (int i = 2; i <= 8; i += 2)\n{\n    Console.WriteLine(i);\n}",
                "for(int i=2;i<=8;i+=2){Console.WriteLine(i);}",
                "for(int i=2;i<=8;i+=2)Console.WriteLine(i);",
                "for(int i=2;i<=8;i=i+2){Console.WriteLine(i);}",
                "for(int i=2;i<=8;i=i+2)Console.WriteLine(i);",
                "for(int i=2;i<9;i+=2){Console.WriteLine(i);}",
                "for(int i=2;i<9;i+=2)Console.WriteLine(i);",
                "for(int i=2;i<9;i=i+2){Console.WriteLine(i);}",
                "for(int i=2;i<9;i=i+2)Console.WriteLine(i);",
                "for(int i=2;i<10;i+=2){Console.WriteLine(i);}",
                "for(int i=2;i<10;i+=2)Console.WriteLine(i);",
                "for(int i=2;i<10;i=i+2){Console.WriteLine(i);}",
                "for(int i=2;i<10;i=i+2)Console.WriteLine(i);");

            // 6. Diziler ve listeler
            topic = "Diziler ve listeler";
            Add(6, QuestionKind.Output, "Bekleme listesi", "[A, B, C] -> RemoveAt(0) -> [B, C]",
                "İlk kayıt silinip yeni biri eklenince ekranda ne görünür?",
                "var sira = new List<string> { \"Ece\", \"Ali\", \"Nil\" };\nsira.RemoveAt(0);\nsira.Add(\"Can\");\nConsole.Write(sira[1] + \" \" + sira.Count);",
                "Silmeden sonra indeksleri yeniden yaz.",
                "Ece silinince Ali ve Nil sola kayar. Can sona eklenir. 1 numaralı indekste Nil vardır.", null,
                "Nil 3");
            Add(6, QuestionKind.Complete, "Son masa", "4 eleman -> indeksler 0, 1, 2, 3",
                "Dizi boş değil. Uzunluğu değişse de son elemanı seçmek için boşluğu Length kullanarak tamamla.",
                "int[] masalar = { 4, 8, 12 };\nConsole.Write(masalar[___]);",
                "İlk indeks sıfır.",
                "İlk indeks 0 olduğu için son indeks eleman sayısından bir eksiktir.", null,
                "masalar.Length - 1");
            Add(6, QuestionKind.Debug, "Fazladan tur", "i < 3 -> 0, 1, 2",
                "Kod iki notu yazdırıyor, ardından hata veriyor. Neden? for satırını düzelt.",
                "int[] notlar = { 80, 95 };\nfor (int i = 0; i <= notlar.Length; i++)\n    Console.WriteLine(notlar[i]);",
                "Son turdaki i değerini eleman sayısıyla karşılaştır.",
                "İndeks 2 olduğunda dizi sınırı aşılır. Geçerli indeksler yalnızca 0 ve 1.",
                new[] { "Döngü bir indeks fazla ilerliyor.", "Dizinin ilk indeksi 1 olmalı.", "Length son geçerli indeksi veriyor." },
                "for (int i = 0; i < notlar.Length; i++)",
                "for (int i = 0; i < notlar.Length; i++) Console.WriteLine(notlar[i]);",
                "for (int i = 0; i < notlar.Length; i++) { Console.WriteLine(notlar[i]); }");
            Add(6, QuestionKind.Write, "Geçenleri say", "if (yas >= 18) yetiskin++;",
                "Aşağıdaki dizide 50 ve üzeri kaç not olduğunu foreach ile bul. Sonucu gecen adlı int değişkende tut. Döngüdeki elemanın adı not olsun.",
                "int[] notlar = { 32, 50, 81, 49, 70 };",
                "Sayacı döngüden önce sıfırla. Eleman adı olarak not kullanabilirsin.",
                "50, 81 ve 70 koşulu sağlar. Sayaç döngüden sonra 3 olur.", null,
                WithAlternative("not >= 50", "not > 49",
                    "int gecen = 0;\nforeach (int not in notlar)\n{\n    if (not >= 50) gecen++;\n}",
                    "int gecen=0; foreach(int not in notlar){if(not >= 50)gecen++;}",
                    "int gecen=0; foreach(int not in notlar){if(not >= 50){gecen++;}}",
                    "int gecen=0; foreach(int not in notlar){if(not >= 50)gecen+=1;}",
                    "int gecen=0; foreach(int not in notlar){if(not >= 50){gecen+=1;}}",
                    "int gecen=0; foreach(int not in notlar){if(not >= 50)++gecen;}",
                    "int gecen=0; foreach(int not in notlar){if(not >= 50){++gecen;}}",
                    "int gecen=0; foreach(var not in notlar){if(not >= 50)gecen++;}",
                    "int gecen=0; foreach(var not in notlar){if(not >= 50){gecen++;}}",
                    "int gecen=0; foreach(var not in notlar){if(not >= 50)gecen+=1;}",
                    "int gecen=0; foreach(var not in notlar){if(not >= 50){gecen+=1;}}",
                    "int gecen=0; foreach(var not in notlar){if(not >= 50)++gecen;}",
                    "int gecen=0; foreach(var not in notlar){if(not >= 50){++gecen;}}"));

            // 7. Sınıflar ve nesneler
            topic = "Sınıflar ve nesneler";
            Add(7, QuestionKind.Output, "İki kart, tek kayıt", "a = b;  // Aynı nesneye bakarlar",
                "Kart bir sınıftır. Son satır ne yazdırır?",
                "var a = new Kart();\na.Puan = 10;\nvar b = a;\nb.Puan += 5;\nConsole.Write(a.Puan);\n\nclass Kart { public int Puan; }",
                "Yeni bir Kart nesnesi kaç kez oluşturulmuş?",
                "a ve b aynı nesneyi gösterir. b üzerinden yapılan değişiklik a üzerinden de görülür.", null,
                "15");
            Add(7, QuestionKind.Complete, "Yeni kayıt", "var kitap = new Kitap();",
                "Ogrenci sınıfında parametresiz bir kurucu ve public int No alanı var. Yeni bir örnek oluşturmak için boşluğu doldur.",
                "Ogrenci kisi = ___;\nkisi.No = 42;",
                "Nesne oluşturma anahtar sözcüğünü hatırla.",
                "new ile bağımsız bir nesne oluşturulur. Burada parametresiz kurucunun erişilebilir olduğu varsayılır.", null,
                "new Ogrenci()",
                "new Ogrenci {}",
                "new Ogrenci() {}",
                "new()");
            Add(7, QuestionKind.Debug, "Sınıf mı nesne mi?", "kalem.Renk = \"Mavi\";",
                "Masa sınıfında No, static olmayan public bir int alanıdır. Atama neden derlenmiyor? İkinci satırı düzelt.",
                "Masa secilen = new Masa();\nMasa.No = 7;",
                "No değeri hangi masaya ait?",
                "No her masaya ait bir örnek alanıdır. Erişim için oluşturulan nesneyi kullanmak gerekir.",
                new[] { "Örnek alanına sınıf adıyla erişiliyor.", "No alanı dışarıya kapalı.", "Kurucuya 7 vermek zorunlu." },
                "secilen.No = 7;");
            Add(7, QuestionKind.Write, "Etiket tasarımı", "class Ev { public int Kat; }",
                "Etiket adlı bir sınıf yaz. Ad adlı public string ve Sira adlı public int otomatik özellikleri dışarıdan okunup değiştirilebilsin.",
                "// Sınıfın örnek kullanımı\nvar kart = new Etiket();\nkart.Ad = \"Deniz\";\nkart.Sira = 4;",
                "Her özellik hem get hem set içermeli.",
                "get okumaya, set yeni değer atamaya izin verir. İki özellik de her nesnede ayrı tutulur.", null,
                "class Etiket\n{\n    public string Ad { get; set; }\n    public int Sira { get; set; }\n}",
                "class Etiket { public int Sira { get; set; } public string Ad { get; set; } }");

            // 8. Metotlar ve kurucular
            topic = "Metotlar ve kurucular";
            Demonstrate(Add(8, QuestionKind.Complete, "Buz armudu", "var top = new Top(\"Mavi\");",
                "Kurucuya \"Buz\" değerini vererek bir Armut nesnesi oluştur. Yalnızca boşluğa gelecek ifadeyi yaz.",
                "Armut atis = ___;\n\nclass Armut\n{\n    public string Tur;\n    public Armut(string tur) { Tur = tur; }\n}",
                "new ile sınıf adını yaz, türü parantez içinde metin olarak ver.",
                "Kurucu, Tur alanını Buz olarak ayarladı. Bu yüzden buz armudu oluştu.", null,
                "new Armut(\"Buz\")", "new Armut(tur: \"Buz\")", "new(\"Buz\")", "new(tur: \"Buz\")"), CodeEffect.IcePear);
            Add(8, QuestionKind.Output, "Kalan hak", "Azalt(5) -> 4   Azalt(4) -> 3",
                "Arka arkaya iki çağrı yapılıyor. Ekrana hangi sayı gelir?",
                "var kart = new Kart(5);\nkart.Kullan(2);\nkart.Kullan(1);\nConsole.Write(kart.Hak);\n\nclass Kart\n{\n    public int Hak;\n    public Kart(int adet) { Hak = adet; }\n    public void Kullan(int n) { Hak -= n; }\n}",
                "İlk değer kurucudan gelir. Sonra iki çıkarma işlemi var.",
                "Kurucu Hak değerini 5 yapar. İki çağrıdan sonra önce 3, ardından 2 hak kalır.", null,
                "2");
            Add(8, QuestionKind.Complete, "İlk değer", "Kutu(int n) { Boy = n; }",
                "Kurucuya gelen numara değerini nesnenin No alanına kaydet. Boşluğa tek bir atama yaz.",
                "class Masa\n{\n    public int No;\n    public Masa(int numara) { ___; }\n}",
                "Atamanın soluna saklanacak alanı koy.",
                "Sol tarafta nesneye ait alan, sağ tarafta kurucunun parametresi yer alır. this.No = numara da geçerli.", null,
                "No = numara",
                "this.No = numara");
            Add(8, QuestionKind.Debug, "Sonuç nerede?", "int Kare(int x) => x * x;",
                "Bu metot neden derlenmiyor? Toplamı çağırana iletmek için gövdeyi tek satırla düzelt.",
                "int Topla(int a, int b)\n{\n    Console.WriteLine(a + b);\n}",
                "Metodun dönüş türünü kontrol et.",
                "Metot int döndüreceğini bildiriyor. Ekrana yazmak çağırana bir değer döndürmez.",
                new[] { "Metot bir değer döndürmüyor.", "İki parametrenin türü aynı.", "int değerler toplanamıyor." },
                "return a + b;",
                "return b + a;");
            Add(8, QuestionKind.Write, "İndirim hesabı", "int Topla(int a, int b) => a + b;",
                "Bir sınıfın içine public int Kalan(int ucret, int indirim) metodunu yaz. İndirimi ücretten çıkar ve negatif sonuç yerine sıfır döndür. Ara değişken kullanırsan adını fark koy.",
                "// Beklenen sonuçlar\nKalan(50, 20);   // 30\nKalan(30, 30);   // 0\nKalan(30, 40);   // 0",
                "Ücret ile indirimin farkını sıfırla karşılaştır.",
                "Örneğin Kalan(30, 40) sıfır verir. if veya Math.Max(0, ucret - indirim) kullanan çözümler de uygundur.", null,
                "public int Kalan(int ucret, int indirim)\n{\n    int fark = ucret - indirim;\n    return fark < 0 ? 0 : fark;\n}",
                "public int Kalan(int ucret, int indirim) { return Math.Max(0,ucret-indirim); }",
                "public int Kalan(int ucret, int indirim) { return System.Math.Max(0,ucret-indirim); }",
                "public int Kalan(int ucret, int indirim) { return ucret < indirim ? 0 : ucret - indirim; }",
                "public int Kalan(int ucret, int indirim) { return ucret > indirim ? ucret - indirim : 0; }",
                "public int Kalan(int ucret, int indirim) { if (ucret < indirim) return 0; return ucret-indirim; }",
                "public int Kalan(int ucret, int indirim) { if(ucret<indirim){return 0;}return ucret-indirim; }",
                "public int Kalan(int ucret, int indirim) { int fark = ucret-indirim; if(fark<0) return 0; return fark; }",
                "public int Kalan(int ucret, int indirim) { return Math.Max(ucret-indirim,0); }",
                "public int Kalan(int ucret, int indirim) => Math.Max(0,ucret-indirim);");

            // 9. Kapsülleme ve kalıtım
            topic = "Kapsülleme ve kalıtım";
            Demonstrate(Add(9, QuestionKind.Debug, "Alevli armut", "class Kedi : Hayvan { }",
                "Çağrı neden derlenmez? AlevliArmut, Armut sınıfının Firlat metodunu devralsın. Yalnızca düzeltilmiş boş alt sınıfı yaz.",
                "new AlevliArmut().Firlat();\n\nclass Armut\n{\n    public void Firlat() { }\n}\nclass AlevliArmut { }",
                "Alt sınıfın adından sonra temel sınıfı belirt.",
                "AlevliArmut, Armut sınıfının public Firlat metodunu kalıtımla kazandı.",
                new[] { "AlevliArmut, Armut sınıfından türemiyor.", "Firlat mutlaka static olmalı.", "Boş sınıftan nesne oluşturulamaz." },
                "class AlevliArmut : Armut { }"), CodeEffect.FirePear);
            Add(9, QuestionKind.Output, "Geçersiz yükleme", "if (adet > 0) stok += adet;",
                "İki işlemden sonra kaç kredi görünür?",
                "var kart = new Kart();\nkart.Yukle(8);\nkart.Yukle(-3);\nConsole.Write(kart.Kredi);\n\nclass Kart\n{\n    public int Kredi { get; private set; }\n    public void Yukle(int n)\n    {\n        if (n > 0) Kredi += n;\n    }\n}",
                "İkinci yükleme koşulu sağlıyor mu?",
                "Kredi sıfırdan başlar. Metot yalnızca pozitif yüklemeleri kabul ettiği için ikinci çağrı değeri değiştirmez.", null,
                "8");
            Add(9, QuestionKind.Complete, "Asistan kartı", "class Kedi : Hayvan { }",
                "Asistan sınıfı Personel sınıfındaki Ad özelliğini devralsın. Boşluğu kalıtım bildirimiyle tamamla.",
                "class Personel\n{\n    public string Ad { get; set; }\n}\nclass Asistan ___ { }",
                "Taban sınıfın adından önce bir noktalama işareti gerekiyor.",
                "C# sınıf bildiriminde iki noktadan sonra taban sınıfın adı gelir.", null,
                ": Personel");
            Add(9, QuestionKind.Debug, "Kilitli puan", "depo.Doldur(3);",
                "İkinci satır neden derlenmez? Sınıfı değiştirmeden puanı 10 artıran çağrıyı yaz.",
                "var k = new Karne();\nk.Puan += 10;\n\nclass Karne\n{\n    public int Puan { get; private set; }\n    public void Ekle(int n) { Puan += n; }\n}",
                "Puan özelliğinin yazma iznini incele.",
                "Puan dışarıdan okunabilir. private set yüzünden dışarıdan atanamaz. Ekle metodu sınıfın içinden atama yapabilir.",
                new[] { "Puan dışarıdan yazmaya kapalı.", "Puan dışarıdan okunamıyor.", "Ekle metodu değer döndürmüyor." },
                "k.Ekle(10);", "k.Ekle(n: 10);");
            Add(9, QuestionKind.Write, "Kontrollü harcama", "if (adet > stok) return false;",
                "Kart sınıfında private int bakiye alanı hazır. public bool Harca(int tutar) metodunu yaz. Tutar pozitifse ve bakiye yetiyorsa düşüp true döndür. Diğer durumlarda bakiyeyi koruyup false döndür.",
                "// Her örnekte başlangıç bakiyesi 10\nHarca(4);    // true, kalan 6\nHarca(10);   // true, kalan 0\nHarca(12);   // false, kalan 10\nHarca(-2);   // false, kalan 10",
                "Geçersiz tutarları bakiyeyi değiştirmeden önce ele.",
                "Bakiyenin tamamını harcamak geçerli. Sıfır ve negatif tutarlar bakiyeyi değiştirmeden reddedilmeli.", null,
                "public bool Harca(int tutar)\n{\n    if (tutar <= 0 || tutar > bakiye)\n        return false;\n    bakiye -= tutar;\n    return true;\n}",
                "public bool Harca(int tutar) { if(tutar<=0 || tutar>bakiye){return false;} bakiye-=tutar; return true; }",
                "public bool Harca(int tutar) { if(tutar>0 && tutar<=bakiye){bakiye-=tutar; return true;} return false; }",
                "public bool Harca(int tutar) { if(tutar>0 && bakiye>=tutar){bakiye-=tutar; return true;}return false; }");

            // 10. Çok biçimlilik ve arayüzler
            topic = "Çok biçimlilik ve arayüzler";
            Add(10, QuestionKind.Output, "Kimin sesi?", "Hayvan h = new Kedi(); h.Ses();",
                "Değişkenin türü Hoca. Çağrı ekrana ne yazdırır?",
                "Hoca kisi = new Asistan();\nConsole.Write(kisi.Rol());\n\nclass Hoca\n{\n    public virtual string Rol() => \"Hoca\";\n}\nclass Asistan : Hoca\n{\n    public override string Rol() => \"Asistan\";\n}",
                "Sanal metotlarda oluşturulan nesnenin türüne bak.",
                "Rol sanal bir metottur. Çalışma anındaki nesne Asistan olduğu için onun override ettiği sürüm çalışır.", null,
                "Asistan");
            Add(10, QuestionKind.Complete, "Alan hesabı", "Soyut metot -> alt sınıfta gövde",
                "Kare sınıfı soyut Alan metodunu gerçekleştiriyor. Eksik anahtar sözcüğü yaz.",
                "abstract class Sekil\n{\n    public abstract int Alan();\n}\nclass Kare : Sekil\n{\n    public ___ int Alan() => 16;\n}",
                "Soyut metodu alt sınıfta yeniden tanımlıyorsun.",
                "Türetilmiş sınıf, taban sınıftaki soyut metodu override ederek uygular.", null,
                "override");
            Add(10, QuestionKind.Debug, "Görünmeyen metot", "public void Cal() { }",
                "Yazici sınıfı IYaz arayüzünü neden karşılamıyor? Metodu dışarıdan da çağrılabilecek şekilde düzelt.",
                "interface IYaz { void Yaz(); }\nclass Yazici : IYaz\n{\n    void Yaz() { Console.Write(\"OK\"); }\n}",
                "Sınıf üyelerinin varsayılan erişim düzeyini düşün.",
                "Sınıftaki metot erişim belirleyicisi olmadan private olur. Arayüzü bu biçimde uygulayan metot public olmalıdır.",
                new[] { "Yaz metodu herkese açık değil.", "Arayüzde gövde bulunmuyor.", "Metot bir metin döndürmeli." },
                "public void Yaz() { Console.Write(\"OK\"); }",
                "public void Yaz() => Console.Write(\"OK\");");
            Add(10, QuestionKind.Write, "Kapı sensörü", "class Lamba : IIsik { ... }",
                "Verilen arayüzü uygulayan Kapi adlı bir sınıf yaz. AcikMi metodu her çağrıda true döndürsün.",
                "interface ISensor\n{\n    bool AcikMi();\n}",
                "Arayüzdeki imzayı koru ve metodu herkese açık yap.",
                "Metot adı, parametreleri ve dönüş türü arayüzle uyuşur. Gövde içinde return true kullanan çözüm de geçerlidir.", null,
                "class Kapi : ISensor\n{\n    public bool AcikMi() => true;\n}",
                "class Kapi : ISensor {public bool AcikMi(){return true;}}");

            // 11. Hata yönetimi
            topic = "Hata yönetimi";
            Add(11, QuestionKind.Output, "Hatalı giriş", "try -> hata -> catch -> finally",
                "Ekrana gelen harfleri sırasıyla yaz.",
                "try\n{\n    Console.Write(\"A\");\n    int.Parse(\"iki\");\n    Console.Write(\"B\");\n}\ncatch (FormatException) { Console.Write(\"C\"); }\nfinally { Console.Write(\"D\"); }",
                "Dönüşüm başarısız olduğunda try içindeki kalan komutlar atlanır.",
                "A yazıldıktan sonra dönüşüm başarısız olur. B atlanır, catch C yazar ve finally D ile tamamlar.", null,
                "ACD");
            Add(11, QuestionKind.Complete, "Boş grup", "int n = 0; int pay = 10 / n;",
                "kisiSayisi bir int ve değeri sıfır. Yalnızca sıfıra bölme hatasını yakalayan tür adını yaz.",
                "try\n{\n    int pay = 10 / kisiSayisi;\n}\ncatch (___)\n{\n    Console.Write(\"Grup boş\");\n}",
                "İşlemin iki tarafı da tam sayı.",
                "Tam sayı sıfıra bölündüğünde DivideByZeroException oluşur.", null,
                "DivideByZeroException",
                "System.DivideByZeroException");
            Add(11, QuestionKind.Debug, "Yanlış yakalama", "int.Parse(\"x\") -> biçim hatası",
                "abc girişi neden bu catch bloğuna düşmüyor? Yalnızca biçim hatasını yakalayacak şekilde catch satırını düzelt.",
                "try { int.Parse(\"abc\"); }\ncatch (OverflowException)\n{\n    Console.Write(\"Geçersiz sayı\");\n}",
                "Sayı çok büyük mü, yoksa metin sayı biçiminde mi?",
                "abc bir tam sayı biçiminde değildir. OverflowException ise sayı biçimi geçerli olup değer int aralığını aştığında oluşur.",
                new[] { "Yakalanan istisna türü yanlış.", "Parse hata yerine sıfır döndürüyor.", "catch için finally de zorunlu." },
                "catch (FormatException)",
                "catch (FormatException ex)",
                "catch (System.FormatException)");
            Add(11, QuestionKind.Write, "Oturumu kapat", "finally -> her iki yolda çalışır",
                "Kaydet() çağrısını try içine al. InvalidOperationException oluşursa Hata yazdır. Her iki durumda da sonunda Kapat() çağrılsın. İki metot da hazır.",
                "// Başarılı akış\n// Kaydet, sonra Kapat\n\n// InvalidOperationException oluşursa\n// Hata yazdır, sonra Kapat",
                "Kapat çağrısını her iki yolda da çalışan bloğa koy.",
                "Kapat çağrısının finally içinde olması hem başarı hem de hata yolunda çalışmasını sağlar.", null,
                "try\n{\n    Kaydet();\n}\ncatch (InvalidOperationException)\n{\n    Console.WriteLine(\"Hata\");\n}\nfinally\n{\n    Kapat();\n}",
                "try { Kaydet(); } catch (InvalidOperationException ex) { Console.WriteLine(\"Hata\"); } finally { Kapat(); }");

            // 12. Enum, record ve struct
            topic = "Enum, record ve struct";
            Add(12, QuestionKind.Output, "İkinci koordinat", "struct -> kopya bağımsızdır",
                "Bu kez Nokta bir struct. Çıktı ne olur?",
                "var a = new Nokta { X = 4 };\nvar b = a;\nb.X++;\nConsole.Write(a.X + \" \" + b.X);\n\nstruct Nokta { public int X; }",
                "Bir struct atandığında değeri kopyalanır.",
                "struct değer türüdür. Atamada kopya oluşur. b.X artar, a.X aynı kalır.", null,
                "4 5");
            Add(12, QuestionKind.Complete, "Teslim durumu", "Renk secim = Renk.Mavi;",
                "Durum enum türünün Bekliyor ve TeslimEdildi üyeleri var. Boşluğa teslim edilen durumu gösteren tam ifadeyi yaz.",
                "Durum durum = ___;\nif (durum == Durum.TeslimEdildi)\n    Console.Write(\"Kaydedildi\");",
                "Üyeyi türün adı üzerinden seç.",
                "Üyeye enum türünün adı üzerinden erişilir. Metin olarak yazılan bir değer bu türe doğrudan atanamaz.", null,
                "Durum.TeslimEdildi");
            Add(12, QuestionKind.Debug, "Kopya kimlik", "var b = a with { Yas = 7 };",
                "İkinci satır neden derlenmiyor? ilk değişmeden kalsın. Ad değeri Bora olan ikinci adlı yeni bir kayıt oluştur.",
                "var ilk = new Kisi(\"Ada\");\nilk.Ad = \"Bora\";\n\nrecord Kisi(string Ad);",
                "Bu özellik nesne oluşturulurken atanabilir.",
                "Ad özelliği init erişimcisine sahiptir. with, kopya oluştururken yeni değeri atar. Yeni bir Kisi örneği oluşturmak da burada geçerlidir.",
                new[] { "Ad yalnızca oluşturma sırasında atanabilir.", "Record içinde metin saklanamaz.", "ilk değişkeni bir sayıya dönüştürülmeli." },
                "var ikinci = ilk with { Ad = \"Bora\" };",
                "var ikinci = new Kisi(\"Bora\");",
                "Kisi ikinci = new Kisi(\"Bora\");",
                "Kisi ikinci = ilk with {Ad=\"Bora\"};");
            Add(12, QuestionKind.Write, "Son teslim", "record Urun(string Ad, Renk Ton);",
                "TeslimDurumu adlı bir enum tanımla. Üyeler Bekliyor ve Tamam olsun. Ardından string Ad ve TeslimDurumu Durum değerlerini konumsal parametre olarak alan Odev adlı bir record bildir.",
                "// Örnek kullanım\nvar odev = new Odev(\"Lab\", TeslimDurumu.Tamam);\nConsole.Write(odev.Ad);   // Lab",
                "Önce enum üyelerini, ardından record parametrelerini bildir.",
                "Konumsal record bildirimi kurucuyu ve özellikleri üretir. Durum parametresinin enum türünde olması beklenen değerleri açıkça gösterir.", null,
                WithAlternative("Bekliyor, Tamam", "Bekliyor = 0, Tamam = 1",
                    "enum TeslimDurumu { Bekliyor, Tamam }\n\nrecord Odev(string Ad, TeslimDurumu Durum);",
                    "enum TeslimDurumu { Bekliyor, Tamam } record class Odev(string Ad,TeslimDurumu Durum);"));

            Q2(bank, 1, "Kalitim", "Asistan sınıfını OgretimUyesi sınıfından türeten tam boş sınıfı yazın.", "class Asistan : OgretimUyesi { }");
            Q2(bank, 2, "Soyut", "abstract Ders sınıfı içine public abstract void Degerlendir(); bildirimini yazın.", "abstract class Ders { public abstract void Degerlendir(); }");
            Q2(bank, 3, "Override", "Ders sınıfından türeyen OopDersi sınıfında Degerlendir metodunu override edip 'Tamamlandı' yazdırın.",
                "class OopDersi : Ders\n{\n    public override void Degerlendir()\n    {\n        Console.WriteLine(\"Tamamlandı\");\n    }\n}");
            return bank;
        }

        private static string[] WithAlternative(string original, string alternative, params string[] examples)
        {
            var result = new List<string>(examples);
            foreach (string example in examples) result.Add(example.Replace(original, alternative));
            return result.ToArray();
        }

        private static string[] TripleThrowExamples()
        {
            var examples = new List<string>();
            foreach (string condition in new[] { "i < 3", "i <= 2", "i != 3" })
            foreach (string step in new[] { "i++", "++i", "i += 1", "i = i + 1" })
            {
                string header = $"for (int i = 0; {condition}; {step})";
                examples.Add(header + "\n{\n    ArmutFirlat();\n}");
                examples.Add(header + " ArmutFirlat();");
            }
            return examples.ToArray();
        }
        private static string Pattern(string code)
        {
            // Optional public declarations and qualified Console names do not alter the requested behavior.
            return CodeValidator.ExactPattern(code).Replace("class\\ ", "(?:public )?class\\ ")
                .Replace("interface\\ ", "(?:public )?interface\\ ")
                .Replace("record\\ ", "(?:public )?record\\ ")
                .Replace("struct\\ ", "(?:public )?struct\\ ")
                .Replace("enum\\ ", "(?:public )?enum\\ ")
                .Replace("abstract\\ (?:public )?class", "(?:public )?abstract\\ class")
                .Replace("Console", @"(?:System \. )?Console");
        }
        private static void Q2(List<CodingQuestionSO> bank, int tier, string id, string prompt, string code)
        {
            var q = ScriptableObject.CreateInstance<CodingQuestionSO>();
            q.name = "ML_OOP2_" + tier.ToString("00") + "_" + id;
            q.CourseLevel = CourseLevel.OOP2;
            q.Title = "OOP 2";
            q.BoardExample = tier == 1 ? "class Kedi : Hayvan { }" :
                tier == 2 ? "public abstract int Alan();" : "public override int Alan() => 9;";
            q.DifficultyLevel = tier;
            q.QuestionPrompt = prompt;
            q.CompilerHint = "Sınıf bildirimini ve metot gövdesini eksiksiz yaz.";
            q.Explanation = "Doğru, sıradaki uygulamaya geçebiliriz.";
            q.AcceptedExamples = new[] { code };
            q.ValidationPatterns = new[] { Pattern(code) };
            q.BaseDamage = DamageAt(tier);
            bank.Add(q);
        }
    }
}
