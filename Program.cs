using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ConsoleApp25.Models;

namespace ConsoleApp25
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            using (AirlineDbContext context = new AirlineDbContext())
            {
                bool proqramDavamEdir = true;

                while (proqramDavamEdir)
                {
                    Console.Clear();
                    Console.WriteLine("=================================");
                    Console.WriteLine("      HAVA YOLLARI SİSTEMİ       ");
                    Console.WriteLine("=================================");
                    Console.WriteLine("1 - Yeni Bilet Al");
                    Console.WriteLine("2 - Alınmış Biletləri Göstər");
                    Console.WriteLine("3 - Proqramdan Çıxış");
                    Console.Write("Seçiminiz (1/2/3): ");

                    string esasSecim = Console.ReadLine();

                    switch (esasSecim)
                    {
                        case "1":
                            YeniBiletAl(context);
                            break;
                        case "2":
                            BiletleriGoster(context);
                            break;
                        case "3":
                            Console.WriteLine("\nBizi seçdiyiniz üçün təşəkkürlər. Uğurlar!");
                            proqramDavamEdir = false;
                            break;
                        default:
                            Console.WriteLine("\nSəhv seçim! Yenidən yoxlamaq üçün ENTER basın.");
                            Console.ReadLine();
                            break;
                    }
                }
            }
        }

        static void BiletleriGoster(AirlineDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- DATABAZADAKI BÜTÜN BİLETLƏR ---\n");

            var butunBiletler = context.Tickets.ToList();

            if (!butunBiletler.Any())
            {
                Console.WriteLine("Sistemdə hələ ki heç bir bilet rəsmiləşdirilməyib.");
            }
            else
            {
                foreach (var b in butunBiletler)
                {
                    Console.WriteLine($"Bilet No: {b.Id} | Sərnişin: {b.PassengerName} | Sinif: {b.Type} | Ödənilən: {b.FinalPrice} AZN");
                }
            }

            Console.WriteLine("\nAna menyuya qayıtmaq üçün ENTER basın...");
            Console.ReadLine();
        }

        static void YeniBiletAl(AirlineDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- İSTİQAMƏTLƏR (ŞƏHƏRLƏR) ---");
            var cities = context.Cities.ToList();

            foreach (var city in cities)
            {
                Console.WriteLine($"{city.Id} - {city.Name}");
            }

            Console.Write("\nGetmək istədiyiniz şəhərin nömrəsini (Id) yazın: ");

            if (int.TryParse(Console.ReadLine(), out int secilenSeherId))
            {
                var ucuslar = context.Schedules
                                     .Include(s => s.Plane)
                                     .Include(s => s.Pilot)
                                     .Where(s => s.ToCityId == secilenSeherId)
                                     .ToList();

                if (ucuslar.Count == 0)
                {
                    Console.WriteLine("\n❌ Bu şəhərə hal-hazırda uçuş yoxdur.");
                }
                else
                {
                    Console.WriteLine("\n--- MÖVCUD UÇUŞLAR ---");
                    foreach (var ucus in ucuslar)
                    {
                        Console.WriteLine($"Uçuş No: {ucus.Id} | Təyyarə: {ucus.Plane.ModelName} | Vaxt: {ucus.FlightTime}");
                    }

                    Console.Write("\nBilet almaq istədiyiniz Uçuşun nömrəsini (Uçuş No) yazın: ");

                    if (int.TryParse(Console.ReadLine(), out int secilenUcusId))
                    {
                        var secilenUcus = ucuslar.FirstOrDefault(u => u.Id == secilenUcusId);

                        if (secilenUcus != null)
                        {
                            Console.WriteLine($"\nSeçilən uçuşun əsas qiyməti: {secilenUcus.Price} AZN");
                            Console.Write("Sərnişinin Adı və Soyadı: ");
                            string musteriAdi = Console.ReadLine();

                            Console.WriteLine("\nHansı sinif (Class) bilet istəyirsiniz?");
                            Console.WriteLine("1 - Ekonom");
                            Console.WriteLine("2 - Biznes (Qiymət 2 qat hesablanacaq)");
                            Console.Write("Seçiminiz (1/2): ");

                            string sinifSecimi = Console.ReadLine();

                            string tip;
                            decimal yekunQiymet;

                            if (sinifSecimi == "2")
                            {
                                tip = "Biznes";
                                yekunQiymet = (decimal)secilenUcus.Price * 2m;
                            }
                            else
                            {
                                tip = "Ekonom";
                                yekunQiymet = (decimal)secilenUcus.Price;
                            }

                            Ticket yeniBilet = new Ticket
                            {
                                ScheduleId = secilenUcus.Id,
                                PassengerName = musteriAdi,
                                Type = tip,
                                FinalPrice = yekunQiymet
                            };

                            context.Tickets.Add(yeniBilet);
                            context.SaveChanges();

                            Console.WriteLine($"\n✅ TƏBRİKLƏR! {musteriAdi}, {tip} sinif biletiniz uğurla rəsmiləşdirildi!");
                        }
                        else
                        {
                            Console.WriteLine("\n❌ Səhv uçuş nömrəsi! Siyahıdakı nömrələrdən birini yazın.");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("\n❌ Xəta: Şəhər nömrəsini rəqəmlə daxil edin!");
            }

            Console.WriteLine("\nAna menyuya qayıtmaq üçün ENTER basın...");
            Console.ReadLine();
        }
    }
}