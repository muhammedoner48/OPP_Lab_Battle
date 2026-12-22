namespace OopLab
{
    internal static class LessonNotes
    {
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
            "Bir koleksiyonun elemanlarını foreach ile sırayla okuyabilirsin. Count eleman sayısını verir. Dizilerde Length kullanılır. Koşullu toplamda biriktiriciyi döngüden önce tanımla.",
            "ArrayList elemanlarını object olarak saklar. Kutulanmış bir int değerini aritmetik işlemden önce int olarak geri al. Insert elemanları sağa kaydırır. RemoveAt indisle çalışır.",
            "Queue ilk gireni, Stack son gireni önce çıkarır. Peek elemanı gösterir ve yapıda bırakır. Kendi kuyruk sınıfında boşluk kontrolünü çıkarma işleminden önce yap.",
            "Hashtable anahtarları sıralamadan tutar. SortedList girdileri anahtara göre sıralar. Add aynı anahtarı ikinci kez kabul etmez. İndeksleyiciyle mevcut anahtarın değeri değiştirilebilir.",
            "List<T> aynı türden değerleri, Dictionary<TKey,TValue> anahtar ve değerleri tutar. Jenerik metotlar tür parametresiyle çalışır. dynamic işlemleri çalışma zamanında bağlar.",
            "Bir temsilci, uygun imzalı metotları tutar. += ile çağrı listesine eklenir. Birden fazla dönüş değeri varsa doğrudan çağrı son metodun sonucunu verir.",
            "Aboneler += ile bağlanır, -= ile ayrılır. Bir olayı yalnızca tanımlandığı tür tetikleyebilir. ?.Invoke abone yokken çağrıyı atlar.",
            "INotifyPropertyChanged, değişen özelliğin adını dinleyicilere iletir. Setter önce eski ve yeni değeri karşılaştırır, alanı günceller, sonra bildirir. nameof yeniden adlandırma hatalarını azaltır.",
            "Alt sınıf base ile temel kurucuya veri aktarır. protected üyeler alt sınıftan erişilebilir. Alanları salt okunur bir özellik üzerinden dışarı açabilirsin.",
            "Bir dizi alanı birden çok değer tutar. static alan tüm nesnelerce paylaşılır. Statik bir metot örnek alanına ulaşmak için bir nesneye ihtiyaç duyar.",
            "abstract ortak davranışı tanımlar. sealed türemeyi durdurur. new { ... } ile oluşturulan anonim türün özellikleri salt okunurdur.",
            "virtual bir metot override ile yeniden yazıldığında çağrı çalışma anındaki nesneye göre seçilir. new önceki üyeyi gizler. Gizlenen metot için referansın bildirilen türü önemlidir.",
            "Bir sınıf bir taban sınıftan türeyip birden çok arayüzü uygulayabilir. Taban sınıf önce yazılır. Örtük uygulamalar public olmalıdır. Açık uygulamaya arayüz referansı üzerinden ulaşılır.",
            "Soyut sınıf hem gövdeli hem soyut üyeler içerebilir. Somut alt sınıf bütün soyut üyeleri ezmek zorundadır. Bir taban metodu içindeki sanal çağrı da gerçek nesnenin uygulamasına gider."
        };

        public static string Title(CodingQuestionSO q) => string.IsNullOrWhiteSpace(q.Topic) ? q.Title : q.Topic;

        public static string Summary(CodingQuestionSO q)
        {
            var notes = q.CourseLevel == CourseLevel.OOP1 ? Oop1 : Oop2;
            int index = q.DifficultyLevel - 1;
            return index >= 0 && index < notes.Length ? notes[index] : q.CompilerHint;
        }
    }
}
