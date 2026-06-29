using System.Collections.Generic;
using System.Linq;
using System;

namespace ProjectAIAcademy
{
    class Akademiya
    {
        public string Ad { get; set; }
        public List<Muellim> Muellimler { get; } = new();
        public List<Qrup> Qruplar { get; } = new();
        public List<Telebe> Telebeler { get; } = new();

        public Akademiya(string ad) => Ad = ad;
    }

    class Qrup
    {
        public List<Telebe> Telebeler { get; set; } = new();
        public string Id { get; } = Guid.NewGuid().ToString();
        public string MuellimId { get; set; }
        public string Ad { get; set; }

        public Qrup(string ad, string mid) { MuellimId = mid; Ad = ad; }
    }

    class Muellim : Sexs
    {
        public string Ixtisas { get; set; }
        public decimal Maas { get; set; }

        public Muellim(string ad, string soyad, decimal maas, string ixtisas)
        { Ixtisas = ixtisas; Maas = maas; Soyad = soyad; Ad = ad; }

        public override void Goster() { base.Goster(); Console.WriteLine($"Maaş: {Maas} | İxtisas: {Ixtisas}"); }
    }

    class Telebe : Sexs
    {
        public string QrupId { get; set; }
        public string Ixtisas { get; set; }
        public int Bal { get; set; }

        public Telebe(string ad, string soyad, int bal, string ixtisas, string qrupId)
        { QrupId = qrupId; Bal = bal; Ixtisas = ixtisas; Soyad = soyad; Ad = ad; }

        public override void Goster() { base.Goster(); Console.WriteLine($"Bal: {Bal} | İxtisas: {Ixtisas}"); }
    }

    abstract class Sexs
    {
        public string Soyad { get; set; }
        public string Ad { get; set; }
        public string Id { get; } = Guid.NewGuid().ToString();
        public virtual void Goster() => Console.WriteLine($"ID: {Id}, Adı: {Ad} {Soyad}");
    }

    class Program
    {
        static void Main()
        {
            var akademiya = new Akademiya("Project AI Academy");
            while (true)
            {
                Console.WriteLine("\n1.Müellim elave et 2.Qrup yarat 3.Telebe elave et 4.Göster 5.Cixis");
                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    Console.Write("Ad: "); string ad = Console.ReadLine();
                    Console.Write("Soyad: "); string soyad = Console.ReadLine();
                    Console.Write("Maas: "); decimal maas = decimal.Parse(Console.ReadLine());
                    Console.Write("İxtisas: "); string ixtisas = Console.ReadLine();
                    akademiya.Muellimler.Add(new Muellim(ad, soyad, maas, ixtisas));
                }
                else if (secim == "3")
                {
                    Console.Write("Ad: "); string ad = Console.ReadLine();
                    Console.Write("Soyad: "); string soyad = Console.ReadLine();
                    Console.Write("Bal: "); int bal = int.Parse(Console.ReadLine());
                    Console.Write("İxtisas: "); string ixtisas = Console.ReadLine();
                    for (int i = 0; i < akademiya.Qruplar.Count; i++) Console.WriteLine($"{i}. {akademiya.Qruplar[i].Ad}");
                    Console.Write("Qrup nomresin sec: ");
                    int qrupNo = int.Parse(Console.ReadLine());

                    var t = new Telebe(ad, soyad, bal, ixtisas, akademiya.Qruplar[qrupNo].Id);
                    akademiya.Qruplar[qrupNo].Telebeler.Add(t);
                    akademiya.Telebeler.Add(t);
                }
                else if (secim == "4")
                    akademiya.Qruplar.ForEach(q => { Console.WriteLine("\nQrup: " + q.Ad); q.Telebeler.ForEach(t => t.Goster()); });
                else if (secim == "2")
                {
                    Console.Write("Qrup adi: "); string ad = Console.ReadLine();
                    for (int i = 0; i < akademiya.Muellimler.Count; i++) Console.WriteLine($"{i}. {akademiya.Muellimler[i].Ad}");
                    Console.Write("Muellimin nomresini sec: ");
                    int nomre = int.Parse(Console.ReadLine());
                    akademiya.Qruplar.Add(new Qrup(ad, akademiya.Muellimler[nomre].Id));
                }
                else break;
            }
        }
    }
}