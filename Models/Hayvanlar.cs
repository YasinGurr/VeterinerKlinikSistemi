namespace VeterinerKlinikSistem.Models
{
    public class Hayvan
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Tur { get; set; } // Kedi, Köpek vb.
        public int Yas { get; set; }
        public string SahipAdi { get; set; }
    }
}