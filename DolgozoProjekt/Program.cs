using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DolgozoProjekt
{
    internal class Program
    {
        static List<Dolgozo> dolgozok = new List<Dolgozo>();
        static void Main(string[] args)
        {
            Beolvas();
            //3.
            Console.WriteLine($"3. Dolgozók száma: {dolgozok.Count}");
            //4.
            var huszonotal = dolgozok.Where(d => d.Kor < 25).Sum(d => d.Fizetes);
            Console.WriteLine($"4. feladat: 25 év alattiak összfizetése: {huszonotal}");
            //5. 
            var legnagyobb = dolgozok.OrderByDescending(d => d.Fizetes).First();
            Console.WriteLine("5. feladat: Legnagyobb fizetésű dolgozó adatai:");
            Console.WriteLine($"\n Név: {legnagyobb.Nev} \n Neme: {legnagyobb.Nem} \n Életkora: {legnagyobb.Kor} \n Fizetése: {legnagyobb.Fizetes} Ft");
            //6.
            Console.WriteLine("6. feladat: Kérem adjon meg egy összeget!");
            string osszeg = Console.ReadLine();
            if(int.TryParse(osszeg, out int osszegSzam))
            {
                var vanE = dolgozok.Any(d => d.Fizetes > osszegSzam);
                if (vanE)
                {
                    Console.WriteLine("Van olyan dolgozó, akinek a fizetése a bekért összeg felett van.");
                }
                else
                {
                    Console.WriteLine("Nincs olyan dolgozó, akinek a fizetése a bekért összeg felett van.");
                }
            }
            else
            {
                Console.WriteLine("Nem számot adott meg.");
            }
            //7.
            using (StreamWriter sw = new StreamWriter("diakok.txt"))
            {
                sw.WriteLine("Vezetéknév Keresztnév Nem Kor Fizetés");
                foreach (var dolgozo in dolgozok.Where(d => d.Kor < 18))
                {
                    string[] nev = dolgozo.Nev.Split(' ');
                    sw.WriteLine($"{nev[0]} {nev[1]} {dolgozo.Nem} {dolgozo.Kor} {dolgozo.Fizetes}");
                }
            }

        }
        private static void Beolvas()
            //2.
        {
            string file = "adatok.txt";
            if(!File.Exists(file))
            {
                Console.WriteLine("Nincs ilyen fájl!");
                return;
            }
            using (StreamReader sr = new StreamReader(file))
            {
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    string[] adatok = sr.ReadLine().Split(' ');
                    dolgozok.Add(new Dolgozo
                    {
                        Nev = adatok[0] + " " + adatok[1],
                        Nem = adatok[2],
                        Kor = int.Parse(adatok[3]),
                        Fizetes = int.Parse(adatok[4])
                    });
                }
            }
        }
    }
}
