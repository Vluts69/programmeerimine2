using KooliProjekt.Application.Authentication;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace KooliProjekt.Application.Data
{
    public static class SeedData
    {
        public static void Generate(ApplicationDbContext context)
        {
            if (!context.Tootajad.Any())
            {
                SeedTootajad(context);
            }

            // users that can log in (one admin, two normal users)
            SeedLoginUsers(context);

            // contracts first, because every car belongs to a contract
            if (!context.Lepingud.Any())
            {
                SeedLepingud(context);
            }

            if (!context.Autod.Any())
            {
                SeedAutod(context);
            }

            if (!context.Autopargid.Any())
            {
                SeedAutopargid(context);
            }
        }

        private static void SeedLoginUsers(ApplicationDbContext context)
        {
            if (context.Tootajad.Any(t => t.UserName == "admin"))
            {
                return;
            }

            var users = new List<Tootaja>
            {
                new Tootaja { Nimi = "Administraator", Kasutaja = "admin", UserName = "admin", PasswordHash = PasswordHelper.Hash("Admin123!"), Roll = "Administraator", IsAdmin = true },
                new Tootaja { Nimi = "Kasutaja Üks", Kasutaja = "kasutaja1", UserName = "kasutaja1", PasswordHash = PasswordHelper.Hash("Kasutaja123!"), Roll = "Klient", IsAdmin = false },
                new Tootaja { Nimi = "Kasutaja Kaks", Kasutaja = "kasutaja2", UserName = "kasutaja2", PasswordHash = PasswordHelper.Hash("Kasutaja123!"), Roll = "Klient", IsAdmin = false }
            };

            context.Tootajad.AddRange(users);
            context.SaveChanges();
        }

        // Töötajate lisamine
        private static void SeedTootajad(ApplicationDbContext context)
        {
            var tootajad = new List<Tootaja>
            {
                new Tootaja { Nimi = "Anna Pärn", Kasutaja = "kasutaja07", Roll = "Töötaja" },
                new Tootaja { Nimi = "Kristjan Ilves", Kasutaja = "kasutaja08", Roll = "Töötaja" },
                new Tootaja { Nimi = "Liis Rebane", Kasutaja = "kasutaja09", Roll = "Töötaja" },
                new Tootaja { Nimi = "Markus Koppel", Kasutaja = "kasutaja10", Roll = "Töötaja" },
                new Tootaja { Nimi = "Kadri Oja", Kasutaja = "kasutaja11", Roll = "Töötaja" },
                new Tootaja { Nimi = "Rasmus Lepp", Kasutaja = "kasutaja12", Roll = "Töötaja" },
                new Tootaja { Nimi = "Eva Lill", Kasutaja = "kasutaja13", Roll = "Töötaja" },
                new Tootaja { Nimi = "Karl Põder", Kasutaja = "kasutaja14", Roll = "Töötaja" },
                new Tootaja { Nimi = "Helen Aas", Kasutaja = "kasutaja15", Roll = "Töötaja" },
                new Tootaja { Nimi = "Marten Vaher", Kasutaja = "kasutaja16", Roll = "Töötaja" },
                new Tootaja { Nimi = "Karin Roos", Kasutaja = "kasutaja17", Roll = "Töötaja" },
                new Tootaja { Nimi = "Peeter Kivi", Kasutaja = "kasutaja18", Roll = "Töötaja" },
                new Tootaja { Nimi = "Merilin Kuusk", Kasutaja = "kasutaja19", Roll = "Töötaja" },
                new Tootaja { Nimi = "Tarmo Teder", Kasutaja = "kasutaja20", Roll = "Töötaja" },
                new Tootaja { Nimi = "Sander Hallik", Kasutaja = "kasutaja21", Roll = "Töötaja" },
                new Tootaja { Nimi = "Eleri Aun", Kasutaja = "kasutaja22", Roll = "Töötaja" },
                new Tootaja { Nimi = "Siim Paju", Kasutaja = "kasutaja23", Roll = "Töötaja" },
                new Tootaja { Nimi = "Piret Kallas", Kasutaja = "kasutaja24", Roll = "Töötaja" },
                new Tootaja { Nimi = "Oliver Kaur", Kasutaja = "kasutaja25", Roll = "Töötaja" },
                new Tootaja { Nimi = "Sandra Mänd", Kasutaja = "kasutaja26", Roll = "Töötaja" },
                new Tootaja { Nimi = "Mihkel Org", Kasutaja = "kasutaja27", Roll = "Töötaja" },
                new Tootaja { Nimi = "Anneli Sild", Kasutaja = "kasutaja28", Roll = "Töötaja" },
                new Tootaja { Nimi = "Taavi Kask", Kasutaja = "kasutaja29", Roll = "Töötaja" },
                new Tootaja { Nimi = "Grete Vool", Kasutaja = "kasutaja30", Roll = "Töötaja" },
                new Tootaja { Nimi = "Erik Tamm", Kasutaja = "kasutaja31", Roll = "Töötaja" },
                new Tootaja { Nimi = "Birgit Saar", Kasutaja = "kasutaja32", Roll = "Töötaja" },
                new Tootaja { Nimi = "Henri Kukk", Kasutaja = "kasutaja33", Roll = "Töötaja" },
                new Tootaja { Nimi = "Keiu Lepp", Kasutaja = "kasutaja34", Roll = "Töötaja" },
                new Tootaja { Nimi = "Robert Mägi", Kasutaja = "kasutaja35", Roll = "Töötaja" }
            };

            context.Tootajad.AddRange(tootajad);
            context.SaveChanges();
        }

        // Autode lisamine
        private static void SeedAutod(ApplicationDbContext context)
        {
            var autod = new List<Auto>
    {
        new Auto { Mark = "Toyota", Mudel = "Corolla", Registreerimisnumber = "123ABC", VIN = "JTDBR32E100000001" },
        new Auto { Mark = "Volkswagen", Mudel = "Golf", Registreerimisnumber = "234BCD", VIN = "WVWZZZ1KZ10000002" },
        new Auto { Mark = "Skoda", Mudel = "Octavia", Registreerimisnumber = "345CDE", VIN = "TMBJG7NE0A0000003" },
        new Auto { Mark = "Ford", Mudel = "Focus", Registreerimisnumber = "456DEF", VIN = "WF0AXXWPM10000004" },
        new Auto { Mark = "BMW", Mudel = "320d", Registreerimisnumber = "567EFG", VIN = "WBA3B5C50DF000005" },
        new Auto { Mark = "Audi", Mudel = "A4", Registreerimisnumber = "678FGH", VIN = "WAUZZZ8K9AA000006" },
        new Auto { Mark = "Volvo", Mudel = "V60", Registreerimisnumber = "789GHI", VIN = "YV1FW8250A1000007" },
        new Auto { Mark = "Mercedes-Benz", Mudel = "C200", Registreerimisnumber = "890HIJ", VIN = "WDD2040411A000008" },
        new Auto { Mark = "Kia", Mudel = "Ceed", Registreerimisnumber = "901IJK", VIN = "U5YHN512ABL000009" },
        new Auto { Mark = "Hyundai", Mudel = "i30", Registreerimisnumber = "112JKL", VIN = "TMAH3512AAJ000010" },
        new Auto { Mark = "Mazda", Mudel = "6", Registreerimisnumber = "223KLM", VIN = "JMZGH12F601000011" },
        new Auto { Mark = "Honda", Mudel = "Civic", Registreerimisnumber = "334LMN", VIN = "SHHFK2760AU000012" },
        new Auto { Mark = "Nissan", Mudel = "Qashqai", Registreerimisnumber = "445MNO", VIN = "SJNFAAJ10U1000013" },
        new Auto { Mark = "Peugeot", Mudel = "308", Registreerimisnumber = "556NOP", VIN = "VF34C5FWC9S000014" },
        new Auto { Mark = "Renault", Mudel = "Clio", Registreerimisnumber = "667OPQ", VIN = "VF1BR1S0640000015" },
        new Auto { Mark = "Opel", Mudel = "Astra", Registreerimisnumber = "778PQR", VIN = "W0L0AHL0880000016" },
        new Auto { Mark = "Dacia", Mudel = "Duster", Registreerimisnumber = "889QRS", VIN = "UU1HSDACG50000017" },
        new Auto { Mark = "Subaru", Mudel = "Outback", Registreerimisnumber = "990RST", VIN = "JF1BR9LC0AG000018" },
        new Auto { Mark = "Tesla", Mudel = "Model 3", Registreerimisnumber = "101STU", VIN = "5YJ3E1EA0KF000019" },
        new Auto { Mark = "Toyota", Mudel = "RAV4", Registreerimisnumber = "212TUV", VIN = "JTMBFREV0DD000020" },
        new Auto { Mark = "Volkswagen", Mudel = "Passat", Registreerimisnumber = "323UVW", VIN = "WVWZZZ3CZBE000021" },
        new Auto { Mark = "Skoda", Mudel = "Superb", Registreerimisnumber = "434VWX", VIN = "TMBAB73T5C0000022" },
        new Auto { Mark = "Ford", Mudel = "Mondeo", Registreerimisnumber = "545WXY", VIN = "WF0GXXGBBG0000023" },
        new Auto { Mark = "BMW", Mudel = "X3", Registreerimisnumber = "656XYZ", VIN = "WBAWX310X0L000024" },
        new Auto { Mark = "Audi", Mudel = "Q5", Registreerimisnumber = "767ABC", VIN = "WAUZZZ8R0AA000025" },
        new Auto { Mark = "Volvo", Mudel = "XC60", Registreerimisnumber = "878BCD", VIN = "YV1DZ8256A2000026" },
        new Auto { Mark = "Mercedes-Benz", Mudel = "E220", Registreerimisnumber = "989CDE", VIN = "WDD2120021A000027" },
        new Auto { Mark = "Kia", Mudel = "Sportage", Registreerimisnumber = "191DEF", VIN = "U5YPC813AAL000028" },
        new Auto { Mark = "Hyundai", Mudel = "Tucson", Registreerimisnumber = "292EFG", VIN = "TMAJ3812AAJ000029" },
        new Auto { Mark = "Mazda", Mudel = "CX-5", Registreerimisnumber = "393FGH", VIN = "JMZKE897801000030" },
        new Auto { Mark = "Honda", Mudel = "CR-V", Registreerimisnumber = "494GHI", VIN = "SHSRE4870AU000031" },
        new Auto { Mark = "Nissan", Mudel = "Juke", Registreerimisnumber = "595HIJ", VIN = "SJNFAAF15U1000032" },
        new Auto { Mark = "Peugeot", Mudel = "3008", Registreerimisnumber = "696IJK", VIN = "VF30U5FVACS000033" },
        new Auto { Mark = "Renault", Mudel = "Megane", Registreerimisnumber = "797JKL", VIN = "VF1BZ1G0640000034" },
        new Auto { Mark = "Opel", Mudel = "Insignia", Registreerimisnumber = "898KLM", VIN = "W0LGT8EM1A1000035" }
    };

            var lepingud = context.Lepingud.ToList();
            for (var i = 0; i < autod.Count; i++)
            {
                var leping = lepingud[i % lepingud.Count];
                int.TryParse(leping.UserId, out var ownerId);

                autod[i].LepingId = leping.Id;
                autod[i].UserId = ownerId;
            }

            context.Autod.AddRange(autod);
            context.SaveChanges();
        }

        // Lepingute lisamine
        private static void SeedLepingud(ApplicationDbContext context)
        {
            var lepingud = new List<Leping>
            {
                new Leping { Too = "Korraline hooldus", Makse = 57m, Kirjeldus = "Autoteeninduse leping nr 1", Grandtotal = 57m },
                new Leping { Too = "Mootoriõli vahetus", Makse = 64m, Kirjeldus = "Autoteeninduse leping nr 2", Grandtotal = 64m },
                new Leping { Too = "Pidurite remont", Makse = 71m, Kirjeldus = "Autoteeninduse leping nr 3", Grandtotal = 71m },
                new Leping { Too = "Rehvide vahetus", Makse = 78m, Kirjeldus = "Autoteeninduse leping nr 4", Grandtotal = 78m },
                new Leping { Too = "Mootori diagnostika", Makse = 85m, Kirjeldus = "Autoteeninduse leping nr 5", Grandtotal = 85m },
                new Leping { Too = "Kliimaseadme hooldus", Makse = 92m, Kirjeldus = "Autoteeninduse leping nr 6", Grandtotal = 92m },
                new Leping { Too = "Veermiku remont", Makse = 99m, Kirjeldus = "Autoteeninduse leping nr 7", Grandtotal = 99m },
                new Leping { Too = "Korraline hooldus", Makse = 106m, Kirjeldus = "Autoteeninduse leping nr 8", Grandtotal = 106m },
                new Leping { Too = "Mootoriõli vahetus", Makse = 113m, Kirjeldus = "Autoteeninduse leping nr 9", Grandtotal = 113m },
                new Leping { Too = "Pidurite remont", Makse = 120m, Kirjeldus = "Autoteeninduse leping nr 10", Grandtotal = 120m },
                new Leping { Too = "Rehvide vahetus", Makse = 127m, Kirjeldus = "Autoteeninduse leping nr 11", Grandtotal = 127m },
                new Leping { Too = "Mootori diagnostika", Makse = 134m, Kirjeldus = "Autoteeninduse leping nr 12", Grandtotal = 134m },
                new Leping { Too = "Kliimaseadme hooldus", Makse = 141m, Kirjeldus = "Autoteeninduse leping nr 13", Grandtotal = 141m },
                new Leping { Too = "Veermiku remont", Makse = 148m, Kirjeldus = "Autoteeninduse leping nr 14", Grandtotal = 148m },
                new Leping { Too = "Korraline hooldus", Makse = 155m, Kirjeldus = "Autoteeninduse leping nr 15", Grandtotal = 155m },
                new Leping { Too = "Mootoriõli vahetus", Makse = 162m, Kirjeldus = "Autoteeninduse leping nr 16", Grandtotal = 162m },
                new Leping { Too = "Pidurite remont", Makse = 169m, Kirjeldus = "Autoteeninduse leping nr 17", Grandtotal = 169m },
                new Leping { Too = "Rehvide vahetus", Makse = 176m, Kirjeldus = "Autoteeninduse leping nr 18", Grandtotal = 176m },
                new Leping { Too = "Mootori diagnostika", Makse = 183m, Kirjeldus = "Autoteeninduse leping nr 19", Grandtotal = 183m },
                new Leping { Too = "Kliimaseadme hooldus", Makse = 190m, Kirjeldus = "Autoteeninduse leping nr 20", Grandtotal = 190m },
                new Leping { Too = "Veermiku remont", Makse = 197m, Kirjeldus = "Autoteeninduse leping nr 21", Grandtotal = 197m },
                new Leping { Too = "Korraline hooldus", Makse = 204m, Kirjeldus = "Autoteeninduse leping nr 22", Grandtotal = 204m },
                new Leping { Too = "Mootoriõli vahetus", Makse = 211m, Kirjeldus = "Autoteeninduse leping nr 23", Grandtotal = 211m },
                new Leping { Too = "Pidurite remont", Makse = 218m, Kirjeldus = "Autoteeninduse leping nr 24", Grandtotal = 218m },
                new Leping { Too = "Rehvide vahetus", Makse = 225m, Kirjeldus = "Autoteeninduse leping nr 25", Grandtotal = 225m },
                new Leping { Too = "Mootori diagnostika", Makse = 232m, Kirjeldus = "Autoteeninduse leping nr 26", Grandtotal = 232m },
                new Leping { Too = "Kliimaseadme hooldus", Makse = 239m, Kirjeldus = "Autoteeninduse leping nr 27", Grandtotal = 239m },
                new Leping { Too = "Veermiku remont", Makse = 246m, Kirjeldus = "Autoteeninduse leping nr 28", Grandtotal = 246m },
                new Leping { Too = "Korraline hooldus", Makse = 253m, Kirjeldus = "Autoteeninduse leping nr 29", Grandtotal = 253m },
                new Leping { Too = "Mootoriõli vahetus", Makse = 260m, Kirjeldus = "Autoteeninduse leping nr 30", Grandtotal = 260m },
                new Leping { Too = "Pidurite remont", Makse = 267m, Kirjeldus = "Autoteeninduse leping nr 31", Grandtotal = 267m },
                new Leping { Too = "Rehvide vahetus", Makse = 274m, Kirjeldus = "Autoteeninduse leping nr 32", Grandtotal = 274m },
                new Leping { Too = "Mootori diagnostika", Makse = 281m, Kirjeldus = "Autoteeninduse leping nr 33", Grandtotal = 281m },
                new Leping { Too = "Kliimaseadme hooldus", Makse = 288m, Kirjeldus = "Autoteeninduse leping nr 34", Grandtotal = 288m },
                new Leping { Too = "Veermiku remont", Makse = 295m, Kirjeldus = "Autoteeninduse leping nr 35", Grandtotal = 295m }
            };

            var user1 = context.Tootajad.First(t => t.UserName == "kasutaja1");
            var user2 = context.Tootajad.First(t => t.UserName == "kasutaja2");
            for (var i = 0; i < lepingud.Count; i++)
            {
                lepingud[i].UserId = (i % 2 == 0 ? user1.Id : user2.Id).ToString();

                if (i % 3 == 0)
                {
                    lepingud[i].Makse = 0;
                }
            }

            context.Lepingud.AddRange(lepingud);
            context.SaveChanges();
        }

        // Autopargi tööde lisamine
        private static void SeedAutopargid(ApplicationDbContext context)
        {
            var autopargid = new List<Autopark>
            {
                new Autopark { Staatus = "Töös", Kirjeldus = "Toyota Corolla õlivahetus", Toohind = 45m, Broneering = "BR-1001" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Volkswagen Golf pidurite remont", Toohind = 50m, Broneering = "BR-1002" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Skoda Octavia korraline hooldus", Toohind = 55m, Broneering = "BR-1003" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Ford Focus rehvide vahetus", Toohind = 60m, Broneering = "BR-1004" },
                new Autopark { Staatus = "Töös", Kirjeldus = "BMW 320d diagnostika", Toohind = 65m, Broneering = "BR-1005" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Audi A4 filtrite vahetus", Toohind = 70m, Broneering = "BR-1006" },
                new Autopark { Staatus = "Töös", Kirjeldus = "Volvo V60 veermiku kontroll", Toohind = 75m, Broneering = "BR-1007" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Toyota Corolla õlivahetus", Toohind = 80m, Broneering = "BR-1008" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Volkswagen Golf pidurite remont", Toohind = 85m, Broneering = "BR-1009" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Skoda Octavia korraline hooldus", Toohind = 90m, Broneering = "BR-1010" },
                new Autopark { Staatus = "Töös", Kirjeldus = "Ford Focus rehvide vahetus", Toohind = 95m, Broneering = "BR-1011" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "BMW 320d diagnostika", Toohind = 100m, Broneering = "BR-1012" },
                new Autopark { Staatus = "Töös", Kirjeldus = "Audi A4 filtrite vahetus", Toohind = 105m, Broneering = "BR-1013" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Volvo V60 veermiku kontroll", Toohind = 110m, Broneering = "BR-1014" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Toyota Corolla õlivahetus", Toohind = 115m, Broneering = "BR-1015" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Volkswagen Golf pidurite remont", Toohind = 120m, Broneering = "BR-1016" },
                new Autopark { Staatus = "Töös", Kirjeldus = "Skoda Octavia korraline hooldus", Toohind = 125m, Broneering = "BR-1017" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Ford Focus rehvide vahetus", Toohind = 130m, Broneering = "BR-1018" },
                new Autopark { Staatus = "Töös", Kirjeldus = "BMW 320d diagnostika", Toohind = 135m, Broneering = "BR-1019" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Audi A4 filtrite vahetus", Toohind = 140m, Broneering = "BR-1020" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Volvo V60 veermiku kontroll", Toohind = 145m, Broneering = "BR-1021" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Toyota Corolla õlivahetus", Toohind = 150m, Broneering = "BR-1022" },
                new Autopark { Staatus = "Töös", Kirjeldus = "Volkswagen Golf pidurite remont", Toohind = 155m, Broneering = "BR-1023" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Skoda Octavia korraline hooldus", Toohind = 160m, Broneering = "BR-1024" },
                new Autopark { Staatus = "Töös", Kirjeldus = "Ford Focus rehvide vahetus", Toohind = 165m, Broneering = "BR-1025" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "BMW 320d diagnostika", Toohind = 170m, Broneering = "BR-1026" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Audi A4 filtrite vahetus", Toohind = 175m, Broneering = "BR-1027" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Volvo V60 veermiku kontroll", Toohind = 180m, Broneering = "BR-1028" },
                new Autopark { Staatus = "Töös", Kirjeldus = "Toyota Corolla õlivahetus", Toohind = 185m, Broneering = "BR-1029" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Volkswagen Golf pidurite remont", Toohind = 190m, Broneering = "BR-1030" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Skoda Octavia korraline hooldus", Toohind = 195m, Broneering = "BR-1031" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Ford Focus rehvide vahetus", Toohind = 200m, Broneering = "BR-1032" },
                new Autopark { Staatus = "Töös", Kirjeldus = "BMW 320d diagnostika", Toohind = 205m, Broneering = "BR-1033" },
                new Autopark { Staatus = "Valmis", Kirjeldus = "Audi A4 filtrite vahetus", Toohind = 210m, Broneering = "BR-1034" },
                new Autopark { Staatus = "Broneeritud", Kirjeldus = "Volvo V60 veermiku kontroll", Toohind = 215m, Broneering = "BR-1035" }
            };

            context.Autopargid.AddRange(autopargid);
            context.SaveChanges();
        }




        private static void Lepingud(ApplicationDbContext context)
        {
            for (var i = 1; i <= 32; i++)
            {
                var leping = new Leping
                {
                    Too = "Leping " + i,
                    Title = "Leping " + i,
                    UserId = "1",
                    Makse = 100,
                    Kirjeldus = "Lepingu kirjeldus " + i,
                    Grandtotal = 1000
                };

                context.Lepingud.Add(leping);
            }

            context.SaveChanges();
        }

        private static void Autod(ApplicationDbContext context)
        {
            var lepingud = context.Lepingud.Take(3).ToList();

            var autod = new List<Auto>
    {
        new Auto
        {
            Mark = "BMW",
            Mudel = "320",
            Title = "BMW 320",
            Registreerimisnumber = "123ABC",
            VIN = "VIN000001",
            UserId = 1,
            LepingId = lepingud[0].Id
        },
        new Auto
        {
            Mark = "Audi",
            Mudel = "A4",
            Title = "Audi A4",
            Registreerimisnumber = "456DEF",
            VIN = "VIN000002",
            UserId = 1,
            LepingId = lepingud[1].Id
        },
        new Auto
        {
            Mark = "Toyota",
            Mudel = "Corolla",
            Title = "Toyota Corolla",
            Registreerimisnumber = "789GHI",
            VIN = "VIN000003",
            UserId = 1,
            LepingId = lepingud[2].Id
        }
    };

            context.Autod.AddRange(autod);
            context.SaveChanges();
        }





    }
    }
