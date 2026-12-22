using System.Collections.Generic;
using UnityEngine;

namespace OopLab
{
    // Iğdır Üniversitesi, 230106005100. One level per teaching week.
    public static partial class SampleQuestionFactory
    {
        private static string[] PassingTotals()
        {
            var answers = new List<string>();
            foreach (string type in new[] { "int", "var" })
            foreach (string condition in new[] { "p >= 50", "p > 49" })
            foreach (string add in new[] { "toplam += p;", "toplam = toplam + p;" })
            foreach (string body in new[] { add, "{ " + add + " }" })
            {
                string test = $"if ({condition}) {body}";
                string loop = $"foreach ({type} p in puanlar)";
                answers.Add($"{loop} {{ {test} }}");
                answers.Add($"{loop} {test}");
            }
            return answers.ToArray();
        }

        private static string[] FinalClassAnswers()
        {
            var answers = new List<string>();
            foreach (string method in new[] { "=> n * 2;", "{ return n * 2; }", "=> 2 * n;", "{ return 2 * n; }" })
            foreach (string property in new[] { "=> \"OOP\";", "{ get { return \"OOP\"; } }", "{ get => \"OOP\"; }", "{ get; } = \"OOP\";" })
                answers.Add("sealed class Oop : Ders {\n    public override int Puan(int n) " + method +
                    "\n    public override string Ad " + property + "\n}");
            return answers.ToArray();
        }

        private static void AddSecondCourse(List<CodingQuestionSO> bank)
        {
            int level = 0;
            string topic = "", board = "";
            void Week(string subject, string example)
            {
                level++;
                topic = subject;
                board = example;
            }
            void Add(QuestionKind kind, string title, string prompt, string source, string hint,
                string explanation, string[] causes, params string[] examples)
            {
                var item = ScriptableObject.CreateInstance<CodingQuestionSO>();
                item.name = $"Lab_OOP2_{level:00}_{kind}";
                item.CourseLevel = CourseLevel.OOP2;
                item.DifficultyLevel = level;
                item.Kind = kind;
                item.Title = title;
                item.Topic = topic;
                item.BoardExample = board;
                item.QuestionPrompt = prompt;
                item.CodeSnippet = source;
                item.CompilerHint = hint;
                item.Explanation = explanation;
                item.Causes = causes;
                item.AcceptedExamples = examples;
                if (kind != QuestionKind.Output)
                    item.ValidationPatterns = System.Array.ConvertAll(examples, Pattern);
                item.BaseDamage = DamageAt(level);
                bank.Add(item);
            }

            Week("Koleksiyonlar ve döngüler", "foreach (var x in dizi) toplam += x;");
            Add(QuestionKind.Write, "Geçenlerin toplamı",
                "Yalnızca 50 ve üzeri puanları toplam değişkenine ekleyen foreach döngüsünü yaz. Döngü değişkenin p olsun.",
                "int[] puanlar = { 42, 50, 78, 33 };\nint toplam = 0;",
                "Eşiği geçen her elemanı bir kez ekle.",
                "50 ve 78 koşulu sağlar. Döngü bittiğinde toplam 128 olur.",
                null,
                PassingTotals());
                Add(QuestionKind.Output, "İki filtre",
                "Dizideki her sayıyı iki koşula göre kontrol et. Döngü bittiğinde t değişkeninin hangi değeri yazdırılır?",
                "int[] d = { 2, 9, 4, 7, 6 };\nint t = 0;\nforeach (int x in d)\n    if (x % 2 == 0 && x > 2) t += x;\nConsole.Write(t);",
                "İki koşulun da sağlanması gerekiyor.",
                "Yalnızca 4 ve 6 toplama girer.",
                null,
                "10");
            Add(QuestionKind.Complete, "Ters tarama",
                "Listenin uzunluğu değişse bile döngü son elemandan başlamalı. i için başlangıç indisini notlar.Count ile yaz.",
                "var notlar = new List<int> { 3, 5, 7 };\nfor (int i = ___; i >= 0; i--)\n    Console.Write(notlar[i]);",
                "İlk indis sıfırdır.",
                "Son geçerli indis, eleman sayısının bir eksiğidir.",
                null,
                "notlar.Count - 1");
            Add(QuestionKind.Debug, "Son eleman",
                "Son turda a[i] neden hata veriyor? Her elemanı baştan sona bir kez okuyacak şekilde yalnızca for (...) satırını yaz.",
                "var a = new List<int> { 7, 9 };\nfor (int i = 0; i <= a.Count; i++)\n    Console.Write(a[i]);",
                "İki eleman için geçerli indisleri düşün.",
                "Count son geçerli indisten bir büyüktür.",
                new[] { "Count geçerli bir indis değil.", "List sayıları saklayamaz.", "i++ iki adım ilerliyor." },
                "for (int i = 0; i < a.Count; i++)",
                "for (int i = 0; i <= a.Count-1; i++)");

            Week("ArrayList ve tür dönüşümü", "int n = (int)veri[2];");
            Add(QuestionKind.Write, "Kutudan puana",
                "İlk iki elemanı int türüne dönüştürüp topla. Sonucu int puan adlı yeni değişkene tek satırda ata.",
                "var kutu = new ArrayList { 17, 25 };",
                "Her iki elemanın da statik türü object.",
                "İki int ayrı ayrı kutudan çıkarılır, toplam 42 olur.",
                null,
                "int puan = (int)kutu[0] + (int)kutu[1];",
                "int puan = (int)kutu[1] + (int)kutu[0];",
                "int puan = Convert.ToInt32(kutu[0]) + Convert.ToInt32(kutu[1]);");
                Add(QuestionKind.Output, "Kayan indisler",
                "Ekleme ve silme işlemlerinden sonra 1. indisteki elemanı ve eleman sayısını eleman:sayı biçiminde yaz.",
                "var a = new ArrayList { \"A\", \"B\", \"C\" };\na.Insert(1, \"X\");\na.RemoveAt(2);\nConsole.Write(a[1] + \":\" + a.Count);",
                "Önce eklemeyi, sonra silmeyi uygula.",
                "Eklemeden sonra B ikinci indise kayar ve silinir. X kalır.",
                null,
                "X:3");
            Add(QuestionKind.Complete, "Araya ekle",
                "a listesindeki 2 ve 6 arasına 4 ekle. a. sonrasına gelecek metot çağrısını parametreleriyle yaz.",
                "var a = new ArrayList { 2, 6 };\na.___;",
                "Bir elemanı ezmeden araya yerleştir.",
                "Insert, 6 değerini sağa kaydırır.",
                null,
                "Insert(1, 4)");
            Add(QuestionKind.Debug, "Kutulu tamsayı",
                "a[0] neden doğrudan double türüne çevrilemiyor? Değeri önce int olarak alıp double d değişkenine atayan satırı yaz.",
                "var a = new ArrayList { 8 };\ndouble d = (double)a[0];",
                "Kutudan çıkarma ile sayısal dönüşüm farklı adımlardır.",
                "Kutuda int vardır. Önce int alınır, ardından double değerine genişletilir.",
                new[] { "Kutulu int doğrudan double açılamaz.", "ArrayList boş.", "double ondalıksız değer alamaz." },
                "double d = (int)a[0];",
                "double d = (double)(int)a[0];");

            Week("Kuyruk ve yığın", "if (s.Count > 0) s.Pop();");
            Add(QuestionKind.Write, "Güvenli kuyruk",
                "Sira için public int Al() metodunu yaz. q boşsa -1 döndür. Aksi hâlde ilk elemanı çıkarıp döndür. Count ile if veya ?: kullan.",
                "class Sira\n{\n    private Queue<int> q = new Queue<int>();\n    public void Ekle(int n) => q.Enqueue(n);\n    // Al burada\n}",
                "Yalnızca seçilen koşul dalı çalışır.",
                "Count kontrolü boş kuyruktan çıkarma hatasını önler. Dequeue sıradaki kaydı tüketir.",
                null,
                "public int Al() => q.Count == 0 ? -1 : q.Dequeue();",
                "public int Al() { return q.Count == 0 ? -1 : q.Dequeue(); }",
                "public int Al() => q.Count > 0 ? q.Dequeue() : -1;",
                "public int Al() { return q.Count > 0 ? q.Dequeue() : -1; }",
                "public int Al() { if (q.Count == 0) return -1; return q.Dequeue(); }",
                "public int Al() { if (q.Count == 0) return -1; else return q.Dequeue(); }",
                "public int Al() { if (q.Count == 0) return -1; else { return q.Dequeue(); } }",
                "public int Al() { if (q.Count == 0) { return -1; } return q.Dequeue(); }",
                "public int Al() { if (q.Count == 0) { return -1; } else return q.Dequeue(); }",
                "public int Al() { if (q.Count == 0) { return -1; } else { return q.Dequeue(); } }",
                "public int Al() { if (q.Count > 0) return q.Dequeue(); return -1; }",
                "public int Al() { if (q.Count > 0) return q.Dequeue(); else return -1; }",
                "public int Al() { if (q.Count > 0) return q.Dequeue(); else { return -1; } }",
                "public int Al() { if (q.Count > 0) { return q.Dequeue(); } return -1; }",
                "public int Al() { if (q.Count > 0) { return q.Dequeue(); } else return -1; }",
                "public int Al() { if (q.Count > 0) { return q.Dequeue(); } else { return -1; } }");
                Add(QuestionKind.Output, "İki yapı",
                "Yığından çıkan sayı ile kuyruğun başındaki sayıyı bul. Son satırdaki işlemin sonucunu tek sayı olarak yaz.",
                "var q = new Queue<int>();\nvar s = new Stack<int>();\nq.Enqueue(4); q.Enqueue(9);\ns.Push(q.Dequeue()); s.Push(2);\nConsole.Write(s.Pop() * 10 + q.Peek());",
                "Kuyruğun başını ve yığının tepesini ayrı izle.",
                "Pop 2, Peek 9 verir. Sonuç 20 + 9 olur.",
                null,
                "29");
            Add(QuestionKind.Complete, "Son giren",
                "Yığının tepesini çıkarıp kuyruğun sonuna ekle. Boşluğu tamamla.",
                "var s = new Stack<int>();\ns.Push(3); s.Push(8);\nvar q = new Queue<int>();\nq.Enqueue(___);",
                "Okunan değer yığında kalmamalı.",
                "Pop tepedeki 8 değerini çıkarır.",
                null,
                "s.Pop()");
            Add(QuestionKind.Debug, "Bitmeyen kuyruk",
                "Kuyruk neden boşalmıyor? Her turda sıradaki adı kuyruktan çıkarıp yazdıran tek bir Console.WriteLine satırı yaz.",
                "var q = new Queue<string>();\nq.Enqueue(\"Deniz\");\nwhile (q.Count > 0)\n    Console.WriteLine(q.Peek());",
                "Kuyruğun eleman sayısı değişiyor mu?",
                "Peek silmez. Dequeue elemanı çıkarınca Count sıfıra iner.",
                new[] { "Peek kuyruğu küçültmüyor.", "Count her okumada artıyor.", "WriteLine kuyruğu kilitliyor." },
                "Console.WriteLine(q.Dequeue());");

            Week("Hashtable ve SortedList", "tablo[\"ad\"] = \"Ece\";");
            Add(QuestionKind.Write, "Sayaç tablosu",
                "Hashtable içindeki \"armut\" sayısını bir artır. İndeksleyici ve açık int dönüşümüyle tek atama yaz.",
                "var h = new Hashtable();\nh[\"armut\"] = 4;",
                "Önce nesneyi tamsayıya dönüştür.",
                "İndeksleyici aynı anahtardaki eski değeri 5 ile değiştirir.",
                null,
                "h[\"armut\"] = (int)h[\"armut\"] + 1;",
                "h[\"armut\"] = 1 + (int)h[\"armut\"];");
                Add(QuestionKind.Output, "Anahtar sırası",
                "Silme işleminden sonra 0. indisteki anahtarı ve 1. indisteki değeri anahtar:değer biçiminde yaz.",
                "var t = new SortedList();\nt.Add(30, \"C\"); t.Add(10, \"A\");\nt.Add(20, \"B\");\nt.RemoveAt(0);\nConsole.Write(t.GetKey(0) + \":\" + t.GetByIndex(1));",
                "Eklenme sırasını değil anahtar sırasını kullan.",
                "10 silinince anahtarlar 20 ve 30 kalır. İkinci değer C olur.",
                null,
                "20:C");
            Add(QuestionKind.Complete, "İlk anahtar",
                "Anahtara göre sıralı tablonun en küçük anahtarını döndüren metot çağrısını tamamla.",
                "var t = new SortedList();\nt.Add(8, \"x\"); t.Add(3, \"y\");\nobject ilk = t.___;",
                "Sıradaki değeri değil anahtarı istiyoruz.",
                "Sıfırıncı anahtar en küçük anahtardır.",
                null,
                "GetKey(0)");
            Add(QuestionKind.Debug, "Çift kayıt",
                "Son satır niçin hata veriyor? Yeni kayıt eklemeden 55 değerini 80 yapacak satırı yaz.",
                "var h = new Hashtable();\nh.Add(\"Ali\", 55);\nh.Add(\"Ali\", 80);",
                "Anahtarın zaten bulunduğunu hesaba kat.",
                "Add yinelenen anahtarı reddeder. İndeksleyici günceller.",
                new[] { "Ali anahtarı zaten var.", "55 değeri değiştirilemez.", "Metin anahtar kullanılamaz." },
                "h[\"Ali\"] = 80;");

            Week("Jenerikler ve dynamic", "T Ilk<T>(List<T> a) => a[0];");
            Add(QuestionKind.Write, "Türden bağımsız son",
                "public static T Son<T>(List<T> liste) metodunu yaz. Boş olmayan listenin son elemanını döndür.",
                "// Son(new List<int> { 4, 9 }) → 9\n// Son(new List<string> { \"Ada\" }) → Ada",
                "Son indis için Count kullan.",
                "T hem eleman hem dönüş türüdür. Listenin son indisi Count − 1 olur.",
                null,
                "public static T Son<T>(List<T> liste) => liste[liste.Count-1];",
                "public static T Son<T>(List<T> liste){return liste[liste.Count-1];}",
                "public static T Son<T>(List<T> liste) => liste[^1];",
                "public static T Son<T>(List<T> liste){return liste[^1];}");
                Add(QuestionKind.Output, "Geç bağlama",
                "İki += işlemini sırayla uygula. Her adımda x’in türünü dikkate al ve son değeri ekranda göründüğü gibi yaz.",
                "dynamic x = 2;\nvar d = new Dictionary<string, int>();\nd[\"a\"] = 3;\nx += d[\"a\"];\nx += \"1\";\nConsole.Write(x);",
                "Her adımda x’in çalışma zamanı türünü izle.",
                "İlk toplama 5 üretir. Metinle toplama 1 karakterini sona ekler.",
                null,
                "51");
            Add(QuestionKind.Complete, "Eksik anahtar",
                "TryGetValue çağrısının ikinci parametresinde int n değişkenini bildir.",
                "var d = new Dictionary<string, int>();\nif (d.TryGetValue(\"A\", ___))\n    Console.Write(n);",
                "Çağrı bir çıkış parametresi ister.",
                "Anahtar bulunursa n eşleşen değeri taşır.",
                null,
                "out int n",
                "out var n");
            Add(QuestionKind.Debug, "Yanlış tür",
                "İkinci satır neden derlenmez? int listesini koru ve metni int.Parse ile dönüştür.",
                "var notlar = new List<int>();\nnotlar.Add(\"80\");",
                "Jenerik tür, eklenen değeri sınırlar.",
                "Add bir int ister. Parse metni sayıya çevirir.",
                new[] { "Metin doğrudan int olamaz.", "List değiştirilemez.", "Add yalnızca dizi alır." },
                "notlar.Add(int.Parse(\"80\"));");

            Week("Temsilciler", "Func<int,int> kare = x => x*x;");
            Add(QuestionKind.Write, "İşlem zinciri",
                "İki satır yaz. Önce Islem f değişkenine Iki metodunu ata. Ardından f ile 6’yı işleyip sonucu int sonuc değişkenine ata.",
                "delegate int Islem(int n);\n// Sınıftaki hazır metot\nstatic int Iki(int n) => n * 2;",
                "Metot atanırken çağrılmaz.",
                "Temsilci Iki metodunu taşır. f(6) çağrısı 12 döndürür.",
                null,
                "Islem f = Iki; int sonuc = f(6);",
                "Islem f = Iki; int sonuc = f.Invoke(6);",
                "Islem f = new Islem(Iki); int sonuc = f(6);");
                Add(QuestionKind.Output, "Çağrı listesi",
                "f(5) çağrısında iki fonksiyon çalışıyor. Console.Write hangi tek dönüş değerini yazdırır?",
                "Func<int,int> f = n => n + 4;\nf += n => n * 3;\nConsole.Write(f(5));",
                "İki metot da aynı argümanı alır.",
                "Son metot 5 × 3 döndürür. İlk sonuç ikinciye aktarılmaz.",
                null,
                "15");
            Add(QuestionKind.Complete, "İki parametre",
                "İki int alıp bool döndüren jenerik temsilci tipini yaz.",
                "___ buyuk = (a, b) => a > b;",
                "Son tür dönüş değeridir.",
                "Func tipinde parametrelerden sonra sonuç türü gelir.",
                null,
                "Func<int,int,bool>");
            Add(QuestionKind.Debug, "Çağrı mı atama mı",
                "Son satır neden derlenmiyor? Yaz metodunu çalıştırmadan temsilciye bağla.",
                "void Yaz() => Console.Write(\"A\");\nAction a = Yaz();",
                "Atama anında parantezin anlamını düşün.",
                "Yaz() void döndürür. Yaz ise uyumlu bir metot grubudur.",
                new[] { "void sonuç temsilciye atanamaz.", "Action mutlaka int döndürür.", "Yaz parametre almak zorunda." },
                "Action a = Yaz;",
                "Action a = new Action(Yaz);");

            Week("Olaylar", "public event Action Bitti;");
            Add(QuestionKind.Write, "Skor yayını",
                "Oyun sınıfına public void Bildir(int puan) metodunu ekle. Abone varsa Skor olayını ?.Invoke ile tetikle.",
                "class Oyun\n{\n    public event Action<int> Skor;\n    // Bildir burada\n}",
                "Parametreyi olaya aktar.",
                "Olay kendi sınıfında tetiklenir. Abone yoksa çağrı atlanır.",
                null,
                "public void Bildir(int puan) => Skor?.Invoke(puan);",
                "public void Bildir(int puan) { Skor?.Invoke(puan); }");
                Add(QuestionKind.Output, "Ayrılan abone",
                "Her Cal() çağrısında hangi aboneler çalışır? İki çağrının yazdırdığı harfleri aralıksız ve sırayla yaz.",
                "var s = new Sayac();\nvoid A() => Console.Write(\"A\");\nvoid B() => Console.Write(\"B\");\ns.An += A; s.An += B; s.Cal();\ns.An -= A; s.Cal();\nclass Sayac {\n public event Action An;\n public void Cal() => An?.Invoke();\n}",
                "İlk çağrıdaki iki aboneyi sırayla yaz.",
                "Önce AB yazılır. A ayrılınca ikinci çağrı yalnızca B yazar.",
                null,
                "ABB");
            Add(QuestionKind.Complete, "Aboneliği bitir",
                "Yaz metodunu olaydan çıkaran işleci yaz.",
                "s.Bitti += Yaz;\ns.Bitti ___ Yaz;",
                "Abone ekleme işleminin tersini düşün.",
                "-= ilgili metodu çağrı listesinden çıkarır.",
                null,
                "-=");
            Add(QuestionKind.Debug, "Dışarıdan tetikleme",
                "Tik olayı neden Saat sınıfının dışından tetiklenemiyor? İkinci satırın yerine s üzerinden olayı tetikleyen metot çağrısını yaz.",
                "var s = new Saat();\ns.Tik?.Invoke();\nclass Saat {\n public event Action Tik;\n public void Cal() => Tik?.Invoke();\n}",
                "Dış kod olaya abone olabilir.",
                "Cal olayın sahibi olan sınıfın içinden tetikler.",
                new[] { "Olay dışarıdan tetiklenemez.", "Action yalnızca değer döndürür.", "Saat nesnesi null." },
                "s.Cal();");

            Week("Özellik değişikliği bildirimi", "new PropertyChangedEventArgs(nameof(Ad))");
            Add(QuestionKind.Write, "Tek bildirim",
                "Yalnızca set bloğunu yaz. Değer değişirse önce puan alanını güncelle, sonra Bildir(nameof(Puan)) çağır. Aynıysa hiçbir işlem yapma.",
                "private int puan;\npublic int Puan {\n    get => puan;\n    // set burada\n}\n// Bildir(string ad) hazır",
                "Bir dinleyici bildirim anında yeni değeri okumalı.",
                "Erken dönüş gereksiz olayı önler. Atamadan sonra güncel değer okunur.",
                null,
                "set { if (puan == value) return; puan = value; Bildir(nameof(Puan)); }",
                "set { if (value == puan) return; puan = value; Bildir(nameof(Puan)); }",
                "set { if (puan == value) { return; } puan = value; Bildir(nameof(Puan)); }",
                "set { if (puan != value) { puan = value; Bildir(nameof(Puan)); } }",
                "set { if (value != puan) { puan = value; Bildir(nameof(Puan)); } }");
                Add(QuestionKind.Output, "Kaç değişim",
                "X özelliğine dört kez değer atanıyor. Son atamadan sonra say değişkeninin değerini yaz.",
                "var m = new Model(); int say = 0;\nm.Degisti += () => say++;\nm.X = 0; m.X = 2; m.X = 2; m.X = 0;\nConsole.Write(say);\nclass Model {\n int x; public event Action Degisti;\n public int X { set { if (x == value) return;\n x = value; Degisti?.Invoke(); } }\n}",
                "int alanı sıfırdan başlar.",
                "Yalnızca 0 → 2 ve 2 → 0 bildirim üretir.",
                null,
                "2");
            Add(QuestionKind.Complete, "Güvenli ad",
                "Ad özelliğinin adını sabit metin yazmadan ilet. Yalnızca boşluğu doldur.",
                "public string Ad { get; set; }\nvoid Duyur() => PropertyChanged?.Invoke(\n    this, new PropertyChangedEventArgs(___));",
                "Özelliğin değerini değil simge adını kullan.",
                "nameof derleme aşamasında özellik adını verir.",
                null,
                "nameof(Ad)");
            Add(QuestionKind.Debug, "Sonsuz setter",
                "Yas özelliğine değer verildiğinde set bloğu neden kendini tekrar çağırıyor? Yalnızca değeri saklayan atama satırını düzelt.",
                "private int yas;\npublic int Yas {\n get => yas;\n set {\n    Yas = value;\n    Bildir(nameof(Yas));\n }\n}",
                "Büyük ve küçük harfe dikkat et.",
                "Yas kendini tekrar çağırıyordu. Atama arka alana yapılır.",
                new[] { "Setter kendisini çağırıyor.", "value bir metottur.", "Getter olayı tetikliyor." },
                "yas = value;",
                "this.yas = value;");

            Week("Alan, özellik ve kalıtım", "Kedi(int n) : base(n) { }");
            Add(QuestionKind.Write, "Kurucu zinciri",
                "Yalnızca public Asistan(string ad, int no) kurucusunu yaz. Adı base ile aktar, No özelliğini ata.",
                "class Kisi {\n public string Ad { get; }\n public Kisi(string ad) { Ad = ad; }\n}\nclass Asistan : Kisi {\n public int No { get; }\n}",
                "Önce temel kurucu çalışır.",
                "Ad temel sınıfta, No alt sınıfta başlatılır.",
                null,
                "public Asistan(string ad,int no) : base(ad) { No = no; }",
                "public Asistan(string ad,int no) : base(ad) => No = no;",
                "public Asistan(string ad,int no) : base(ad) { this.No = no; }");
                Add(QuestionKind.Output, "Önce kim",
                "new B(4) çalışırken iki kurucu hangi sırayla ne yazdırır? Sayıları aralarında boşluk bırakmadan yaz.",
                "new B(4);\nclass A {\n public A(int x) { Console.Write(x + 1); }\n}\nclass B : A {\n public B(int x) : base(x * 2) {\n    Console.Write(x);\n }\n}",
                "Temel sınıfa giden değerle yerel x farklıdır.",
                "Temel kurucu 9, alt kurucu 4 yazar.",
                null,
                "94");
            Add(QuestionKind.Complete, "Korumalı alan",
                "Alan sadece sınıfın kendisi ve türeyen türleri tarafından okunabilsin. Erişim belirtecini doldur.",
                "class Kisi { ___ int puan; }\nclass Ogrenci : Kisi {\n public int Oku() => puan;\n}",
                "Aynı derlemedeki diğer sınıflara erişim verme.",
                "protected kalıtım zincirinde erişim sağlar.",
                null,
                "protected");
            Add(QuestionKind.Debug, "Eksik temel çağrı",
                "B neden derlenmiyor? B kurucusunu aynı n değerini A’ya geçirecek biçimde yaz.",
                "class A { public A(int n) { } }\nclass B : A {\n public B(int n) { }\n}",
                "A sınıfının kurucusuna bak.",
                "A için gerekli n değeri base üzerinden aktarılır.",
                new[] { "Örtük base() karşılığı yok.", "B sınıfı soyut olmalı.", "Kurucu int alamaz." },
                "public B(int n) : base(n) { }");

            Week("Çok değerli alanlar ve static", "static int[] kodlar = { 3, 7 };");
            Add(QuestionKind.Write, "Ortak toplam",
                "public static int Topla() metodunu yaz. int t = 0 ile başla. foreach içinde n ile her notu topla ve t döndür.",
                "static class Rapor {\n static int[] notlar = { 60, 80, 90 };\n // Topla burada\n}",
                "Statik alan için nesne oluşturma.",
                "Tüm notlar tek bir toplamda birikir. Sonuç 230’dur.",
                null,
                "public static int Topla(){int t=0; foreach(int n in notlar) t+=n; return t;}",
                "public static int Topla(){int t=0; foreach(var n in notlar) t+=n; return t;}",
                "public static int Topla(){int t=0; foreach(int n in notlar) {t+=n;} return t;}",
                "public static int Topla(){int t=0; foreach(var n in notlar) {t+=n;} return t;}");
                Add(QuestionKind.Output, "Paylaşılan sayaç",
                "İkinci bilet oluşturulduktan sonra a.No ve Bilet.Adet değerlerini kullanarak son satırın sayısal sonucunu yaz.",
                "var a = new Bilet();\nvar b = new Bilet();\nConsole.Write(a.No * 10 + Bilet.Adet);\nclass Bilet {\n public static int Adet;\n public int No = ++Adet;\n}",
                "Her nesnenin No değeri ayrıdır.",
                "a.No bir olarak kalır. İki nesne sonrası Adet ikidir.",
                null,
                "12");
            Add(QuestionKind.Complete, "Ortak depo",
                "Tüm Sinif nesneleri aynı notlar dizisini kullansın ve Oku metodu diziye erişebilsin. Eksik anahtar sözcüğü yaz.",
                "class Sinif {\n private ___ int[] notlar = new int[4];\n public static int Oku(int i) => notlar[i];\n}",
                "Oku bir örnek almıyor.",
                "static alan sınıfa aittir.",
                null,
                "static");
            Add(QuestionKind.Debug, "Nesnesiz erişim",
                "Oku neden deger alanına erişemiyor? Her Kutu nesnesi kendi değerini döndürsün. Yalnızca Oku metodunu imzası ve gövdesiyle yaz.",
                "class Kutu {\n int deger = 5;\n public static int Oku() => deger;\n}",
                "deger her kutuya özeldir.",
                "Örnek metodu kendi nesnesinin alanını okuyabilir.",
                new[] { "Statik metotta örnek yok.", "int dönüş değeri yasak.", "Alan mutlaka public olmalı." },
                "public int Oku() => deger;",
                "public int Oku(){return deger;}",
                "public int Oku()=>this.deger;");

            Week("Soyut, mühürlü ve anonim türler", "var kart = new { Ad = \"Ada\", No = 2 };");
            Add(QuestionKind.Write, "Değişmez rapor",
                "var rapor adıyla anonim bir nesne oluştur. Özellikler sırayla Ad ve Gecti olsun. ad değişkenini ve puan >= 50 koşulunu kullan.",
                "string ad = \"Ece\";\nint puan = 72;",
                "Adları açıkça yazarak iki değeri birleştir.",
                "Derleyici Ad için string ve Gecti için bool çıkarır.",
                null,
                "var rapor = new { Ad = ad, Gecti = puan >= 50 };");
                Add(QuestionKind.Output, "Anonim eşitlik",
                "Önce Equals, sonra ReferenceEquals sonucunu yaz. True veya False sözcüklerini boşluksuz birleştir.",
                "var a = new { No = 2, Ad = \"Ece\" };\nvar b = new { No = 2, Ad = \"Ece\" };\nConsole.Write(a.Equals(b));\nConsole.Write(object.ReferenceEquals(a, b));",
                "Değer eşitliği ile nesne kimliğini ayır.",
                "Aynı biçimdeki değerler eşit, örnekler farklıdır.",
                null,
                "TrueFalse");
            Add(QuestionKind.Complete, "Son halka",
                "Final türünden yeni bir sınıf türetilmesini engelle. Eksik belirteci yaz.",
                "abstract class Tur { }\n___ class Final : Tur { }",
                "Türün kendisinden nesne oluşturulabilsin.",
                "sealed kalıtımı burada sonlandırır.",
                null,
                "sealed");
            Add(QuestionKind.Debug, "Kilitli sınıf",
                "Bu kalıtım niçin geçersiz? Kart somut kalsın. İlk satırı kalıtıma izin verecek şekilde yeniden yaz.",
                "sealed class Kart { }\nclass OgrenciKarti : Kart { }",
                "Temel türün belirteçlerini incele.",
                "sealed kaldırılınca Kart genişletilebilir.",
                new[] { "Kart mühürlenmiş.", "Kart boş olduğu için türetilemez.", "Alt sınıf mutlaka static olmalı." },
                "class Kart { }");

            Week("Çok biçimlilik, override ve new", "public override int Deger() => base.Deger()+1;");
            Add(QuestionKind.Write, "Taban bonusu",
                "B içine public override int Puan(int n) yaz. Taban sonucunu base ile alıp ikiyle çarp.",
                "class A {\n public virtual int Puan(int n) => n + 5;\n}\nclass B : A { }",
                "Önce temel metodu çağır.",
                "B üzerinden Puan(3) çağrısı önce 8, sonra 16 üretir.",
                null,
                "public override int Puan(int n) => base.Puan(n)*2;",
                "public override int Puan(int n){return base.Puan(n)*2;}",
                "public override int Puan(int n)=>2*base.Puan(n);",
                "public override int Puan(int n){return 2*base.Puan(n);}");
                Add(QuestionKind.Output, "Gizli metot",
                "Önce A türündeki referansla, sonra B türüne dönüştürerek F() çağrılıyor. İki sonucu bitişik yaz.",
                "A x = new B();\nConsole.Write(x.F());\nConsole.Write(((B)x).F());\nclass A { public virtual int F() => 2; }\nclass B : A { public new int F() => 7; }",
                "new aynı sanal metodu ezmez.",
                "İlk çağrıda A, dönüşümden sonra B seçilir.",
                null,
                "27");
            Add(QuestionKind.Complete, "Sanal çağrı",
                "x.F() çağrısı 9 döndürsün. Eksik belirteci yaz.",
                "A x = new B();\nclass A { public virtual int F() => 4; }\nclass B : A { public ___ int F() => 9; }",
                "Gizleme ile sanal çağrı arasındaki farkı düşün.",
                "override nesnenin gerçek türündeki uygulamayı seçer.",
                null,
                "override");
            Add(QuestionKind.Debug, "Ezilemeyen metot",
                "B neden derlenmiyor? A içindeki metodu gövdesini koruyup ezilebilir hale getir. Yalnızca metodu yaz.",
                "class A { public int F() => 1; }\nclass B : A { public override int F() => 2; }",
                "Temel sınıfın imzasını kontrol et.",
                "virtual, alt sınıfta override kullanımına izin verir.",
                new[] { "A.F sanal değil.", "B.F int döndüremez.", "B sınıfı mühürlü." },
                "public virtual int F() => 1;",
                "public virtual int F(){return 1;}");

            Week("Arayüzler ve kalıtım", "class Bisiklet : Arac, ISur { /* ... */ }");
            Add(QuestionKind.Write, "İkili sözleşme",
                "Belge’den türeyen ve IYaz uygulayan Rapor sınıfını yaz. public string Yaz() metodu Ad özelliğini döndürsün.",
                "class Belge { public string Ad { get; set; } }\ninterface IYaz { string Yaz(); }",
                "Taban türü arayüzden önce yaz.",
                "Kalıtımla alınan Ad, arayüz metodunun sonucudur.",
                null,
                "class Rapor : Belge, IYaz { public string Yaz()=>Ad; }",
                "class Rapor : Belge, IYaz { public string Yaz(){return Ad;} }");
                Add(QuestionKind.Output, "İki yüz",
                "F() önce sınıf, sonra arayüz üzerinden çağrılıyor. Bu iki çağrının sonuçlarını sırayla ve boşluksuz yaz.",
                "var x = new C();\nConsole.Write(x.F());\nConsole.Write(((I)x).F());\ninterface I { int F(); }\nclass C : I {\n public int F() => 3;\n int I.F() => 8;\n}",
                "İkinci çağrının referans türünü kontrol et.",
                "Sınıf üzerinden 3, açık arayüz uygulaması üzerinden 8 döner.",
                null,
                "38");
            Add(QuestionKind.Complete, "İki sözleşme",
                "Ekran sınıfının iki arayüzü de uyguladığını belirt. IA önce gelecek biçimde doldur.",
                "interface IA { void Ac(); }\ninterface IB { void Kapat(); }\nclass Ekran ___ {\n public void Ac() { }\n public void Kapat() { }\n}",
                "İki tür arasına virgül gelir.",
                "Bir sınıf iki farklı sözleşmeyi üstlenebilir.",
                null,
                ": IA, IB");
            Add(QuestionKind.Debug, "Görünmeyen uygulama",
                "Yaz neden arayüzü karşılamıyor? Metodu örtük uygulama olarak yeniden yaz.",
                "interface IYaz { string Yaz(); }\nclass Etiket : IYaz {\n string Yaz() => \"OK\";\n}",
                "Sınıf üyeleri varsayılan olarak private olur.",
                "Örtük uygulamanın dışarıdan erişilebilir olması gerekir.",
                new[] { "Yaz metodu public değil.", "string arayüzde kullanılamaz.", "Arayüzden sınıf türetilemez." },
                "public string Yaz() => \"OK\";",
                "public string Yaz(){return \"OK\";}");

            Week("Soyut sınıflar ve soyut metotlar", "abstract class Sekil { public abstract int Alan(); }");
            Add(QuestionKind.Write, "Son savunma",
                "Ders’ten türeyen sealed Oop sınıfını yaz. Puan metodunu ezerek n * 2 döndür. Ardından Ad özelliğini ezerek yalnızca get ile \"OOP\" döndür.",
                "abstract class Ders {\n public abstract int Puan(int n);\n public abstract string Ad { get; }\n}",
                "İki üyede de override gerekir. Sınıfın genişletilmesini engelle.",
                "Somut sınıf her iki soyut üyeyi uygular. sealed yeni bir alt sınıfı engeller.",
                null,
                FinalClassAnswers());
                Add(QuestionKind.Output, "İç çağrı",
                "Lab nesnesinde Son(4) çağrılıyor. Puan metodunun dönüşünü de hesaba katarak ekrana yazılan tek sayıyı bul.",
                "Ders d = new Lab();\nConsole.Write(d.Son(4));\nabstract class Ders {\n public int Son(int n) => Puan(n) + 3;\n public abstract int Puan(int n);\n}\nclass Lab : Ders {\n public override int Puan(int n) => n * 2;\n}",
                "Son içindeki Puan çağrısının hangi türe gittiğini izle.",
                "Lab.Puan(4) sekiz verir. Son buna üç ekler.",
                null,
                "11");
            Add(QuestionKind.Complete, "Soyut imza",
                "Somut alt sınıfları Hesap metodunu yazmaya zorla. Eksik belirteci doldur.",
                "abstract class Sinav {\n public ___ int Hesap(int n);\n}",
                "Gövde verilmeden zorunlu davranış tanımlanıyor.",
                "abstract gövdeyi somut türe bırakır.",
                null,
                "abstract");
            Add(QuestionKind.Debug, "Eksik uygulama",
                "Bu somut sınıf neden derlenmez? Alt sınıfın tamamını yaz. Oku metodu 42 döndürsün.",
                "abstract class Kaynak {\n public abstract int Oku();\n}\nclass Dosya : Kaynak { }",
                "Somut türün devraldığı soyut üyeyi bul.",
                "Dosya, Oku sözleşmesini public override ile uygular.",
                new[] { "Dosya soyut Oku metodunu ezmiyor.", "Kaynak sınıfına new gerekir.", "Soyut metot private olmalı." },
                "class Dosya : Kaynak { public override int Oku()=>42; }",
                "class Dosya : Kaynak { public override int Oku(){return 42;} }");
        }
    }
}
