using System.Collections.Generic;

namespace OopLab
{
    // Local scripted dialogue. The queue advances only while the computer is available.
    internal sealed class ClassChat
    {
        internal enum Author { Mert, Ece, Deniz, Teacher, Player, System }
        internal sealed class Message
        {
            public readonly Author Sender;
            public string Text;
            public bool Deleted;
            public Message(Author sender, string text) { Sender = sender; Text = text; }
        }

        private readonly Queue<Message> pending = new Queue<Message>();
        private readonly List<Message> history = new List<Message>();
        private readonly Message secret = new Message(Author.Mert, "Cevapları özelden atsanıza.");
        private float delay = 1.2f, quiet;
        private bool firstMiss = true, firstStreak = true, firstHint = true, secondCourse;
        public IReadOnlyList<Message> History => history;
        public bool Muted { get; set; }
        public int Unread { get; private set; }
        public bool Joined { get; private set; }
        public bool CanAsk => Joined && pending.Count == 0;

        public ClassChat()
        {
            Queue(Author.Mert, "Beyler, hoca sınıfta mı?");
            Queue(Author.Deniz, "Sınav başladı.");
            Queue(Author.Mert, "NE SINAVI");
            pending.Enqueue(secret);
            Queue(Author.System, "Alper Hoca gruba katıldı.");
            Queue(Author.Teacher, "Mert, bildirim ekranımda hâlâ görünüyor.");
        }

        private void Queue(Author sender, string text) => pending.Enqueue(new Message(sender, text));

        public void Hint()
        {
            if (!firstHint) return;
            firstHint = false;
            Queue(Author.Ece, "Tahtadaki örneği not aldım. Ders Notları’nda da var.");
        }

        public void Answer(bool correct, float combo)
        {
            if (!correct && firstMiss)
            {
                firstMiss = false;
                Queue(Author.Deniz, "Armut buraya kadar geldi! İyi misin?");
            }
            if (correct && firstStreak && combo >= 1.75f)
            {
                firstStreak = false;
                Queue(Author.Ece, "Üç doğru üst üste! Nasıl yetişiyorsun?");
                Queue(Author.Mert, "Ben hâlâ noktalı virgülü arıyorum.");
            }
        }

        public void Course(CourseLevel course)
        {
            if (course != CourseLevel.OOP2 || secondCourse) return;
            secondCourse = true;
            Queue(Author.Deniz, "OOP 2’ye geldik. Dışarıda güneş batmış bile.");
            Queue(Author.Mert, "Hocanın etrafındaki mor ışıkları siz de görüyor musunuz?");
            Queue(Author.Ece, "Koleksiyonlardan başlıyoruz. Kuyrukta ilk gelen, yığında son gelen çıkar.");
        }

        public void Read() => Unread = 0;

        public void Ask(bool notes)
        {
            if (!CanAsk) return;
            history.Add(new Message(Author.Player, notes ? "Notlar kimde?" : "Mert, uyandın mı?"));
            if (notes) Queue(Author.Ece, "Masaüstünde Ders Notları’nı aç. Çöp Kutusu’na da bir bak.");
            else Queue(Author.Mert, "Uyumuyordum, kodu gözümde canlandırıyordum.");
            delay = 1.3f;
        }

        public bool Tick(float dt, bool reading, out bool sound)
        {
            sound = false;
            quiet -= dt;
            if (pending.Count == 0 || (delay -= dt) > 0) return false;
            var message = pending.Dequeue();
            if (message.Sender == Author.System)
            {
                Joined = true;
                secret.Text = "Bu mesaj silindi.";
                secret.Deleted = true;
            }
            history.Add(message);
            if (!reading && message.Sender != Author.System)
            {
                Unread++;
                sound = !Muted && quiet <= 0;
            }
            quiet = 3f;
            delay = message == secret ? 2.4f : 1.65f;
            return true;
        }
    }
}
