using System;
using System.Collections.Generic;
using System.Linq;

namespace PharmacySystem
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public Company() { }
        public Company(int id, string name, string phone, string address)
        {
            Id = id; Name = name; Phone = phone; Address = address;
        }

        public override string ToString() => Name;
    }

    public class Medicine
    {
        public int Id { get; set; }
        public string TradeName { get; set; }
        public string ScientificName { get; set; }
        public int SerialNumber { get; set; }
        public string CompanyName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }

        public bool IsExpired => ExpiryDate < DateTime.Today;

        public Medicine() { }
        public Medicine(int id, string tradeName, string scientificName,
                        int serial, string company, double price,
                        int qty, DateTime expiry)
        {
            Id = id; TradeName = tradeName; ScientificName = scientificName;
            SerialNumber = serial; CompanyName = company;
            Price = price; Quantity = qty; ExpiryDate = expiry;
        }

        public override string ToString() => TradeName;
    }

    public class InvoiceItem
    {
        public Medicine Medicine { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double Total => Quantity * UnitPrice;
    }

    public class Invoice
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
        public double GrandTotal => Items.Sum(i => i.Total);
        public double CostTotal { get; set; }
        public double Profit => GrandTotal - CostTotal;
    }

    public static class AppData
    {
        public static List<Medicine> Medicines { get; set; } = new List<Medicine>();
        public static List<Company> Companies { get; set; } = new List<Company>();
        public static List<Invoice> Invoices { get; set; } = new List<Invoice>();

        private static int _nextMedId = 1;
        private static int _nextCompId = 1;
        private static int _nextInvId = 1;

        public static int NextMedId() => _nextMedId++;
        public static int NextCompId() => _nextCompId++;
        public static int NextInvId() => _nextInvId++;

        public static void Seed()
        {
            Companies.Add(new Company(NextCompId(), "شركة الدواء الذهبي", "011-1234567", "دمشق - المزة"));
            Companies.Add(new Company(NextCompId(), "شركة الشفاء", "011-7654321", "حلب - العزيزية"));
            Companies.Add(new Company(NextCompId(), "Pfizer Syria", "011-9876543", "دمشق - المالكي"));
            Companies.Add(new Company(NextCompId(), "Novartis ME", "011-1112233", "بيروت"));

            var meds = new[]
            {
                new Medicine(NextMedId(),"بنادول","باراسيتامول",1001,"شركة الشفاء",250,100,DateTime.Today.AddMonths(18)),
                new Medicine(NextMedId(),"أموكسيل","أموكسيسيلين",1002,"شركة الدواء الذهبي",1500,50,DateTime.Today.AddMonths(12)),
                new Medicine(NextMedId(),"فولتارين","ديكلوفيناك",1003,"Novartis ME",800,80,DateTime.Today.AddMonths(24)),
                new Medicine(NextMedId(),"زيثروماكس","أزيثروميسين",1004,"Pfizer Syria",3200,30,DateTime.Today.AddMonths(6)),
                new Medicine(NextMedId(),"لوزارتان","لوزارتان بوتاسيوم",1005,"شركة الشفاء",600,60,DateTime.Today.AddMonths(-2)),
                new Medicine(NextMedId(),"ميتفورمين","ميتفورمين HCl",1006,"شركة الدواء الذهبي",400,90,DateTime.Today.AddMonths(9)),
                new Medicine(NextMedId(),"أتورفاستاتين","أتورفاستاتين كالسيوم",1007,"Pfizer Syria",1200,40,DateTime.Today.AddMonths(-5)),
                new Medicine(NextMedId(),"أزيثرال","أزيثروميسين",1008,"شركة الشفاء",2800,25,DateTime.Today.AddMonths(15)),
                new Medicine(NextMedId(),"كلاريتين","لوراتادين",1009,"Novartis ME",350,70,DateTime.Today.AddMonths(20)),
                new Medicine(NextMedId(),"أوميبرازول","أوميبرازول",1010,"شركة الدواء الذهبي",550,55,DateTime.Today.AddMonths(3)),
            };
            Medicines.AddRange(meds);

            var inv1 = new Invoice { Id = NextInvId(), Date = DateTime.Today.AddDays(-5) };
            inv1.Items.Add(new InvoiceItem { Medicine = meds[0], Quantity = 3, UnitPrice = meds[0].Price });
            inv1.Items.Add(new InvoiceItem { Medicine = meds[2], Quantity = 2, UnitPrice = meds[2].Price });
            inv1.CostTotal = inv1.GrandTotal * 0.6;
            Invoices.Add(inv1);

            var inv2 = new Invoice { Id = NextInvId(), Date = DateTime.Today.AddDays(-1) };
            inv2.Items.Add(new InvoiceItem { Medicine = meds[3], Quantity = 1, UnitPrice = meds[3].Price });
            inv2.Items.Add(new InvoiceItem { Medicine = meds[5], Quantity = 5, UnitPrice = meds[5].Price });
            inv2.CostTotal = inv2.GrandTotal * 0.6;
            Invoices.Add(inv2);
        }

        public const string AdminUser = "admin";
        public const string AdminPass = "1234";
    }
}