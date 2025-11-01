// ===========================================================
// Proje Adı  : Sayı Tahmin
// Üretici    : Emir Var
// Tarih      : 01.11.2025
// Açıklama   : Kullanıcıdan seçilen zorluk seviyesine göre
//              rastgele üretilen sayıyı tahmin etmesini isteyen
//              basit bir konsol oyunu.
// ===========================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SayıTahminOyunu
{
    internal class Program
    {
        static Random r = new Random();
        static int deneme = 0, min, max;
        static void Main(string[] args)
        {
            int tutulanSayi = 0, zorluk, kullanıcı;
            string zorlukK, kullanıcıK;
            Console.WriteLine("Sayı Tahmin Oyununa Hoşgeldiniz!");

            while (true)
            {
                do
                {
                    Console.WriteLine("Seçim Yapınız:\n1-> Kolay (0-50)\n2-> Orta (0-100)\n3-> Zor (0-500)");
                    zorlukK = Convert.ToString(Console.ReadLine());
                } while (!int.TryParse(zorlukK, out zorluk));

                if (zorluk < 1 || zorluk > 3)
                {
                    Console.WriteLine("Geçersiz Zorluk Seçimi. Lütfen 1, 2 veya 3 Giriniz.");
                    continue;
                }

                switch (zorluk)
                {
                    case 1:
                        min = 0;
                        max = 50;
                        tutulanSayi = SayiUret(min, max);
                        Console.WriteLine("Kolay Modu Seçtiniz. (0-50)\n");
                        break;
                    case 2:
                        min = 0;
                        max = 100;
                        tutulanSayi = SayiUret(min, max);
                        Console.WriteLine("Orta Modu Seçtiniz. (0-100)\n");
                        break;
                    case 3:
                        min = 0;
                        max = 500;
                        tutulanSayi = SayiUret(min, max);
                        Console.WriteLine("Zor Modu Seçtiniz. (0-500)\n");
                        break;
                }
                do
                {
                    do
                    {
                        Console.Write("Tahmininizi Giriniz: ");
                        kullanıcıK = Convert.ToString(Console.ReadLine());
                    } while (!int.TryParse(kullanıcıK, out kullanıcı));

                    if (kullanıcı < min || kullanıcı > max)
                    {
                        Console.WriteLine("Lütfen " + min + " ile " + max + " arasında bir sayı giriniz.");
                        continue;
                    }

                    deneme++;

                    int fark = Math.Abs(kullanıcı - tutulanSayi);
                    if(fark == 0) break;
                    else if (fark <= 5) Console.WriteLine("Çok yaklaştın!");
                    else if (fark <= 15) Console.WriteLine("Biraz Yakınsın!");
                    else Console.WriteLine("Soğuksun...");
                } while (kullanıcı != tutulanSayi);

                Console.WriteLine("Tebrikler! Doğru Tahmin Ettiniz: " + tutulanSayi + ". Deneme Sayısı: " + deneme+"\n");
                deneme = 0;

                Console.WriteLine("Oyuna Devam Etmek İstiyor Musunuz?\nE -> Devam\nH -> Çıkış");
                string devam = Convert.ToString(Console.ReadLine());
                devam = devam.ToLower();
                if (devam == "h")
                {
                    Console.WriteLine("Oyundan Çıkılıyor...");
                    Thread.Sleep(1000);
                    break;
                }
                else if (devam == "e")
                {
                    Console.WriteLine("Oyuna Devam Ediliyor...");
                    Thread.Sleep(1000);
                    Console.Clear();
                }
            }
        }
        public static int SayiUret(int min , int max)
        {
            return r.Next(min, max + 1);
        }
        
    }
}
