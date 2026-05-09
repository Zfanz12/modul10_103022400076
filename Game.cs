namespace Modul10_103022400076
{
    public class Game
    {
        public int id { get; set; }
        public String Nama { get; set; }
        public String Developer { get; set; }
        public int TahunRilis { get; set; }
        public String Genre { get; set; }
        public double Rating { get; set; }
        public List<String> Plattform { get; set; }
        public List<String> Mode { get; set; }
        public Boolean isOnline { get; set; }
        public int Harga { get; set; }
    }
}
