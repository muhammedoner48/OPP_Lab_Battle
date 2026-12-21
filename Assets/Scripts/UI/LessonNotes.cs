namespace OopLab
{
    internal static class LessonNotes
    {
        private static readonly string[] Topics = { "Kalıtım", "Soyut sınıflar", "Metot ezme" };
        private static readonly string[] Oop1 = {
            "Write aynı satırda devam eder. WriteLine yazdıktan sonra alt satıra geçer. Tırnak içindeki ifadeler olduğu gibi yazılır. Tırnaksız değişkenlerin değeri kullanılır.",
            "İki tam sayı bölündüğünde kesirli kısım atılır. Ondalıklı sonuç için bölmeden önce sayılardan birini double yap. % operatörü kalanı verir.",
            "Koşul doğruysa if gövdesi çalışır. Sınır değerin dahil olup olmadığını anlamak için sınırın bir altını, kendisini ve bir üstünü dene.",
            "Bir if ve else if zincirinde yalnızca ilk doğru dal çalışır. && her iki koşulun, || en az bir koşulun doğru olmasını ister.",
            "Başlangıç değerini, devam koşulunu ve her turdaki değişimi ayrı incele. continue kalan satırları atlar. break döngüyü bitirir.",
            "İlk elemanın indeksi sıfırdır. Dizinin uzunluğunu Length, listenin eleman sayısını Count verir. foreach elemanları tek tek dolaşır.",
            "Sınıf bir tür tanımlar. new ile bir örnek oluşturursun. Bir sınıf değişkenini diğerine atadığında ikisi aynı nesneyi gösterebilir.",
            "Kurucu, nesne oluşturulurken başlangıç değerlerini ayarlar. Bir metot değer döndürüyorsa dönüş türü ve döndürülen değer uyumlu olmalıdır.",
            "private alanlara sınıf dışından doğrudan erişilmez. Bir metot değeri değiştirmeden önce kontrol yapabilir. Alt sınıf, temel sınıfın erişilebilir üyelerini kullanabilir.",
            "Arayüz hangi davranışların gerektiğini belirtir. Soyut metot gövdesini alt sınıf sağlar. Sanal bir çağrıda çalışan sürümü nesnenin gerçek türü belirler.",
            "Riskli işlemi try içine koy. catch yalnızca eşleşen hataları yakalar. finally bloğunu kaynakları serbest bırakmak gibi temizlik işleri için kullan.",
            "enum adlandırılmış seçenekler sunar. struct atandığında alan değerleri kopyalanır. Bir record üzerinde with kullanarak değiştirilmiş bir kopya üretebilirsin."
        };
        private static readonly string[] Oop2 = {
            "Alt sınıf, temel sınıfın erişebildiği davranışlarını devralır. Bildirimde önce yeni türü, ardından iki noktadan sonra temel türü yaz.",
            "Soyut sınıftan doğrudan nesne oluşturamazsın. Soyut metot yalnızca imza içerir. Gövdeyi somut alt sınıf sağlar.",
            "Alt sınıf, temel sınıftaki abstract veya virtual metodu override ile yeniden tanımlar. Ad ve parametreler temel bildirimle eşleşmelidir."
        };

        public static string Title(CodingQuestionSO q) =>
            q.CourseLevel == CourseLevel.OOP2 && q.DifficultyLevel >= 1 && q.DifficultyLevel <= Topics.Length
                ? Topics[q.DifficultyLevel - 1] : string.IsNullOrWhiteSpace(q.Topic) ? q.Title : q.Topic;

        public static string Summary(CodingQuestionSO q)
        {
            var notes = q.CourseLevel == CourseLevel.OOP1 ? Oop1 : Oop2;
            int index = q.DifficultyLevel - 1;
            return index >= 0 && index < notes.Length ? notes[index] : q.CompilerHint;
        }
    }
}
