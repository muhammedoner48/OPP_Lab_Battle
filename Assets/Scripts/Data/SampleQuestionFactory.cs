using System.Collections.Generic;
using UnityEngine;

namespace OopLab
{
    /// <summary>Three exercises per OOP 1 tier, escalating from statements to complete type definitions.</summary>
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
            Q(bank, 1, "Merhaba", "ekrana Merhaba Dünya yazdıran komutu yazın.",
                "Console.WriteLine(\"Merhaba Dünya\");", "Çift tırnak ve noktalı virgül kullanın.");
            Q(bank, 1, "Oku", "konsoldan bir satır metin okuyan komutu yazın.",
                "Console.ReadLine();", "ReadLine metodunun parametre listesi boştur.");
            Q(bank, 1, "AdOku", "konsoldan okunan metni 'ad' isimli string değişkenine atayın.",
                "string ad = Console.ReadLine();", "string ad değişkenine Console.ReadLine() sonucunu atayın.");
            Q(bank, 2, "Yas", "'yas' adında int değişkenini 20 değeriyle tanımlayın.",
                "int yas = 20;", "Tür, isim, atama ve noktalı virgül sırasını izleyin.");
            Q(bank, 2, "Ortalama", "'ortalama' adında double değişkenini 3.45 değeriyle tanımlayın.",
                "double ortalama = 3.45;", "C# ondalık sabitlerinde nokta kullanılır.");
            Q(bank, 2, "GectiMi", "'gectiMi' adında bool değişkenine true atayın.",
                "bool gectiMi = true;", "Mantıksal değer true tırnak içine alınmaz.");
            Q(bank, 3, "Puan", "'puan' 50 ve üzeriyse ekrana 'Geçti' yazdıran tam bir if bloğu yazın (süslü parantezlerle).",
                "if (puan >= 50)\n{\n    Console.WriteLine(\"Geçti\");\n}", "Koşul puan >= 50 olmalı; gövdeyi süslü paranteze alın.");
            Q(bank, 3, "Pozitif", "'x' sıfırdan büyükse 'Pozitif' yazdıran tam if bloğunu yazın.",
                "if (x > 0)\n{\n    Console.WriteLine(\"Pozitif\");\n}", "x > 0 koşulunun gövdesine yazdırma komutunu ekleyin.");
            Q(bank, 3, "Tebrik", "'gectiMi' doğruysa 'Tebrikler' yazdıran tam if bloğunu yazın.",
                "if (gectiMi)\n{\n    Console.WriteLine(\"Tebrikler\");\n}", "Mantıksal değişken doğrudan koşul olabilir.",
                "if (gectiMi == true) { Console.WriteLine(\"Tebrikler\"); }");
            Q(bank, 4, "CiftTek", "'sayi' çift ise 'Çift', değilse 'Tek' yazdıran tam if-else bloğunu yazın.",
                "if (sayi % 2 == 0)\n{\n    Console.WriteLine(\"Çift\");\n}\nelse\n{\n    Console.WriteLine(\"Tek\");\n}", "Çiftlik için sayi % 2 == 0 kullanın; else gövdesini de yazın.");
            Q(bank, 4, "GectiKaldi", "'puan' 50 ve üzeriyse 'Geçti', değilse 'Kaldı' yazdıran tam if-else bloğunu yazın.",
                "if (puan >= 50)\n{\n    Console.WriteLine(\"Geçti\");\n}\nelse\n{\n    Console.WriteLine(\"Kaldı\");\n}", "Her iki dalın da süslü parantezlerini tamamlayın.");
            Q(bank, 4, "Isaret", "'x' pozitifse 'Pozitif', sıfırsa 'Sıfır', değilse 'Negatif' yazdıran if / else if / else yapısını yazın.",
                "if (x > 0) { Console.WriteLine(\"Pozitif\"); }\nelse if (x == 0) { Console.WriteLine(\"Sıfır\"); }\nelse { Console.WriteLine(\"Negatif\"); }", "İkinci kontrol else if (x == 0) olmalıdır.");
            Q(bank, 5, "For", "1'den 5'e kadar (5 dahil) sayıları yazdıran tam for döngüsünü int i değişkeniyle yazın.",
                "for (int i = 1; i <= 5; i++)\n{\n    Console.WriteLine(i);\n}", "i = 1 ile başlayın, i <= 5 koşulunu ve i++ artışını kullanın.");
            Q(bank, 5, "While", "'sayac' 3'ten küçükken değerini yazdırıp 1 artıran tam while döngüsünü yazın.",
                "while (sayac < 3)\n{\n    Console.WriteLine(sayac);\n    sayac++;\n}", "Yazdırmadan sonra sayac++ eklemeyi unutmayın.");
            Q(bank, 5, "Foreach", "'notlar' dizisindeki her 'not' elemanını var kullanarak yazdıran tam foreach döngüsünü yazın.",
                "foreach (var not in notlar)\n{\n    Console.WriteLine(not);\n}", "foreach (var not in notlar) başlığını kullanın.",
                "foreach (int not in notlar) { Console.WriteLine(not); }");
            Q(bank, 6, "Dizi", "int[] notlar dizisini 50, 75, 100 değerleriyle oluşturup foreach (int not in notlar) ile yazdırın.",
                "int[] notlar = { 50, 75, 100 };\nforeach (int not in notlar)\n{\n    Console.WriteLine(not);\n}", "Dizi bildirimi ve tam döngü aynı çözümde bulunmalıdır.",
                "int[] notlar = new int[] { 50, 75, 100 }; foreach (int not in notlar) { Console.WriteLine(not); }");
            Q(bank, 6, "Liste", "List<int> sayilar listesini 1, 2, 3 ile oluşturup foreach (int sayi in sayilar) ile yazdırın. Gerekli using hazır.",
                "List<int> sayilar = new List<int> { 1, 2, 3 };\nforeach (int sayi in sayilar)\n{\n    Console.WriteLine(sayi);\n}", "Listeyi new List<int> ile oluşturun; tüm elemanları döngüde yazdırın.",
                "List<int> sayilar = new List<int>() { 1, 2, 3 }; foreach (int sayi in sayilar) { Console.WriteLine(sayi); }");
            Q(bank, 6, "Toplam", "int toplam = 0 ile başlayıp foreach (int not in notlar) içinde notları toplama ekleyin; döngüden sonra toplamı yazdırın.",
                "int toplam = 0;\nforeach (int not in notlar)\n{\n    toplam += not;\n}\nConsole.WriteLine(toplam);", "Yazdırma komutu döngünün dışında olmalıdır.",
                "int toplam = 0; foreach (int not in notlar) { toplam = toplam + not; } Console.WriteLine(toplam);");
            Q(bank, 7, "Ogrenci", "public string Ad ve public int Yas otomatik property'leri bulunan tam Ogrenci sınıfını yazın.",
                "class Ogrenci\n{\n    public string Ad { get; set; }\n    public int Yas { get; set; }\n}", "Her iki özellikte get; set; olmalıdır.",
                "class Ogrenci { public int Yas { get; set; } public string Ad { get; set; } }");
            Q(bank, 7, "Kitap", "public string Baslik alanı ve string baslik parametresini Baslik alanına atayan public kurucusu bulunan tam Kitap sınıfını yazın.",
                "class Kitap\n{\n    public string Baslik;\n    public Kitap(string baslik)\n    {\n        Baslik = baslik;\n    }\n}", "Kurucunun adı Kitap olmalı ve dönüş türü bulunmamalıdır.",
                "class Kitap { public string Baslik; public Kitap(string baslik) { this.Baslik = baslik; } }");
            Q(bank, 7, "Sayac", "public int Deger alanı ve Deger'i 1 artıran public void Artir() metodu olan tam Sayac sınıfını yazın.",
                "class Sayac\n{\n    public int Deger;\n    public void Artir()\n    {\n        Deger++;\n    }\n}", "Metot gövdesinde Deger++ kullanın.");
            Q(bank, 8, "Topla", "iki int parametre (a ve b) alıp toplamını döndüren public int Topla metodunu içeren Hesap sınıfını yazın.",
                "class Hesap\n{\n    public int Topla(int a, int b)\n    {\n        return a + b;\n    }\n}", "Topla metodu return a + b; ile sonuç döndürmelidir.");
            Q(bank, 8, "Kurucu", "Ogrenci sınıfına public string Ad ve public int Yas özelliklerini ekleyin; public kurucuda string ad ve int yas parametrelerini atayın.",
                "class Ogrenci\n{\n    public string Ad { get; set; }\n    public int Yas { get; set; }\n    public Ogrenci(string ad, int yas)\n    {\n        Ad = ad;\n        Yas = yas;\n    }\n}", "Önce özellikleri tanımlayıp kurucuda Ad = ad; Yas = yas; yazın.");
            Q(bank, 8, "KareAl", "public int KareAl(int sayi) metodu sayinin kendisiyle çarpımını döndüren tam Matematik sınıfını yazın.",
                "class Matematik\n{\n    public int KareAl(int sayi)\n    {\n        return sayi * sayi;\n    }\n}", "Metot sonucunu return sayi * sayi; ile döndürün.");
            Q(bank, 9, "Bakiye", "private double bakiye alanı ve bakiyeye miktar ekleyen public void ParaYatir(double miktar) metodu olan Hesap sınıfını yazın.",
                "class Hesap\n{\n    private double bakiye;\n    public void ParaYatir(double miktar)\n    {\n        bakiye += miktar;\n    }\n}", "Alan private olmalı, public metot bakiyeye miktar eklemelidir.",
                "class Hesap { private double bakiye; public void ParaYatir(double miktar) { bakiye = bakiye + miktar; } }");
            Q(bank, 9, "Kapsulleme", "Hesap sınıfında private double bakiye alanı, sadece get ile bakiyeyi döndüren public double Bakiye özelliği ve ParaYatir(double miktar) metodu yazın.",
                "class Hesap\n{\n    private double bakiye;\n    public double Bakiye { get { return bakiye; } }\n    public void ParaYatir(double miktar)\n    {\n        bakiye += miktar;\n    }\n}", "Bakiye özelliğinde set kullanmayın; değişiklik yalnızca ParaYatir üzerinden yapılsın.");
            Q(bank, 9, "Kalitim", "Arac sınıfından türeyen Araba sınıfını yazın; public string Marka özelliği ve Markayı yazdıran public void Tanit() metodu olsun.",
                "class Araba : Arac\n{\n    public string Marka { get; set; }\n    public void Tanit()\n    {\n        Console.WriteLine(Marka);\n    }\n}", "Kalıtımda iki nokta, metotta Console.WriteLine(Marka) kullanın.");
            Q(bank, 10, "Kedi", "Hayvan sınıfından türeyen ve virtual SesCikar() metodunu override ederek 'Miyav' yazdıran tam Kedi sınıfını yazın.",
                "class Kedi : Hayvan\n{\n    public override void SesCikar()\n    {\n        Console.WriteLine(\"Miyav\");\n    }\n}", "İmza public override void SesCikar() olmalıdır.");
            Q(bank, 10, "Arayuz", "ICizilebilir arayüzünü (void Ciz();) ve bu arayüzü uygulayıp Ciz metodunda 'Daire' yazdıran Daire sınıfını yazın.",
                "interface ICizilebilir\n{\n    void Ciz();\n}\nclass Daire : ICizilebilir\n{\n    public void Ciz() { Console.WriteLine(\"Daire\"); }\n}", "Arayüz bildirimi ve public Ciz uygulaması birlikte bulunmalıdır.");
            Q(bank, 10, "Soyut", "public abstract int Alan() bildirimi olan abstract Sekil sınıfını ve Alan metodunu override edip 4 döndüren Kare sınıfını yazın.",
                "abstract class Sekil\n{\n    public abstract int Alan();\n}\nclass Kare : Sekil\n{\n    public override int Alan() { return 4; }\n}", "Soyut bildirimde noktalı virgül, override gövdesinde return 4; kullanın.");
            Q(bank, 11, "TryFinally", "try içinde int x = int.Parse(girdi); çalıştıran, catch içinde 'Hata', finally içinde 'Bitti' yazdıran tam yapıyı yazın.",
                "try\n{\n    int x = int.Parse(girdi);\n}\ncatch\n{\n    Console.WriteLine(\"Hata\");\n}\nfinally { Console.WriteLine(\"Bitti\"); }", "try, catch ve finally gövdelerini tam yazın.",
                "try { int x = int.Parse(girdi); } catch (Exception ex) { Console.WriteLine(\"Hata\"); } finally { Console.WriteLine(\"Bitti\"); }");
            Q(bank, 11, "FormatHatasi", "try içinde int sayi = int.Parse(metin); yazın. catch (FormatException ex) içinde 'Geçersiz sayı', finally içinde 'Tamam' yazdırın.",
                "try\n{\n    int sayi = int.Parse(metin);\n}\ncatch (FormatException ex)\n{\n    Console.WriteLine(\"Geçersiz sayı\");\n}\nfinally { Console.WriteLine(\"Tamam\"); }", "FormatException türünü ve her iki mesajı doğru yazın.");
            Q(bank, 11, "BolmeHatasi", "try içinde int sonuc = a / b; çalıştırın. catch (DivideByZeroException ex) içinde 'Sıfıra bölme', finally içinde 'İşlem bitti' yazdırın.",
                "try\n{\n    int sonuc = a / b;\n}\ncatch (DivideByZeroException ex)\n{\n    Console.WriteLine(\"Sıfıra bölme\");\n}\nfinally { Console.WriteLine(\"İşlem bitti\"); }", "İstisna türü DivideByZeroException olmalıdır.");
            Q(bank, 12, "DersSonucu", "DersDurumu (Gecti, Kaldi) enum'ını ve public string Ad ile public DersDurumu Durum otomatik özellikleri olan DersSonucu sınıfını yazın.",
                "enum DersDurumu\n{\n    Gecti, Kaldi\n}\nclass DersSonucu\n{\n    public string Ad { get; set; }\n    public DersDurumu Durum { get; set; }\n}", "Enum elemanlarını virgülle ayırın ve Durum özelliğinin türünü DersDurumu yapın.");
            Q(bank, 12, "Kayit", "public string Ad ve public int Yas özelliklerini get; init; erişimcileriyle içeren tam Kisi record'unu yazın.",
                "record Kisi\n{\n    public string Ad\n    {\n        get; init;\n    }\n    public int Yas { get; init; }\n}", "record Kisi ve her özellik için get; init; kullanın.");
            Q(bank, 12, "Yapi", "public int X ve public int Y otomatik özellikleri olan Nokta struct'ını ve x,y parametrelerini bu özelliklere atayan public kurucusunu yazın.",
                "struct Nokta\n{\n    public int X { get; set; }\n    public int Y { get; set; }\n    public Nokta(int x, int y)\n    {\n        X = x;\n        Y = y;\n    }\n}", "Kurucuda her iki özelliğe de değer atayın.");
            Q2(bank, 1, "Kalitim", "Asistan sınıfını OgretimUyesi sınıfından türeten tam boş sınıfı yazın.", "class Asistan : OgretimUyesi { }");
            Q2(bank, 2, "Soyut", "abstract Ders sınıfı içine public abstract void Degerlendir(); bildirimini yazın.", "abstract class Ders { public abstract void Degerlendir(); }");
            Q2(bank, 3, "Override", "Ders sınıfından türeyen OopDersi sınıfında Degerlendir metodunu override edip 'Tamamlandı' yazdırın.",
                "class OopDersi : Ders\n{\n    public override void Degerlendir()\n    {\n        Console.WriteLine(\"Tamamlandı\");\n    }\n}");
            return bank;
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
        private static void Q(List<CodingQuestionSO> bank, int tier, string id, string prompt,
            string code, string hint, params string[] alternatives)
        { Add(bank, CourseLevel.OOP1, tier, id, prompt, code, hint, alternatives); }
        private static void Q2(List<CodingQuestionSO> bank, int tier, string id, string prompt, string code)
        { Add(bank, CourseLevel.OOP2, tier, id, prompt, code, "Sınıf bildirimini ve metot gövdesini eksiksiz yazın.", new string[0]); }
        private static void Add(List<CodingQuestionSO> bank, CourseLevel stage, int tier, string id,
            string prompt, string code, string hint, string[] alternatives)
        {
            var q = ScriptableObject.CreateInstance<CodingQuestionSO>();
            q.name = "ML_" + stage + "_" + tier.ToString("00") + "_" + id;
            q.CourseLevel = stage; q.DifficultyLevel = tier; q.QuestionPrompt = "Arkadaşlar, " + prompt;
            q.CodeSnippet = "// " + (tier <= 2 ? "Tek satırlık C# komutunu yazın." : "Başlık yeterli değil; istenen kod bloğunu eksiksiz yazın.");
            q.CompilerHint = hint; q.Explanation = "Güzel! Sıradaki uygulamaya geçiyoruz.";
            var examples = new List<string> { code }; examples.AddRange(alternatives);
            q.AcceptedExamples = examples.ToArray();
            var patterns = new List<string>(); foreach (string example in examples) patterns.Add(Pattern(example));
            q.ValidationPatterns = patterns.ToArray(); q.BaseDamage = DamageAt(tier); bank.Add(q);
        }
    }
}
