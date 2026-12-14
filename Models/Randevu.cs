using System;

namespace VeterinerKlinikSistem.Models
{
    public class Randevu
    {
        public int Id { get; set; }
        public int HayvanId { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public string Aciklama { get; set; }
        public bool TamamlandiMi { get; set; }
    }
}