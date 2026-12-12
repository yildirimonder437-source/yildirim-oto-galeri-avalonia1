using System;
using System.Collections.Generic;
using System.Linq;

namespace IlkAvaloniaProjem.Models;

// Galeride kabul edilen markalar ve her markanın serileri.
// Kullanıcı "asdasd" gibi gerçek olmayan bir marka veya o markaya ait olmayan bir seri yazarsa kayıt reddedilir.
public static class MarkaListesi
{
    public static readonly Dictionary<string, string[]> Seriler = new()
    {
        ["Alfa Romeo"] = new[] { "Giulia", "Giulietta", "Stelvio", "Tonale", "Junior", "MiTo", "147", "156", "159", "4C" },
        ["Aston Martin"] = new[] { "DB11", "DB12", "DBS", "DBX", "Vantage" },
        ["Audi"] = new[] { "A1", "A3", "A4", "A5", "A6", "A7", "A8", "Q2", "Q3", "Q4 e-tron", "Q5", "Q7", "Q8", "e-tron", "e-tron GT", "TT", "R8", "S3", "RS3", "RS6" },
        ["Bentley"] = new[] { "Bentayga", "Continental GT", "Flying Spur" },
        ["BMW"] = new[] { "1 Serisi", "2 Serisi", "3 Serisi", "4 Serisi", "5 Serisi", "6 Serisi", "7 Serisi", "8 Serisi", "X1", "X2", "X3", "X4", "X5", "X6", "X7", "Z4", "i3", "i4", "i5", "i7", "iX", "iX1", "iX3", "M2", "M3", "M4", "M5" },
        ["BYD"] = new[] { "Atto 3", "Dolphin", "Seal", "Seal U", "Sealion 7", "Han", "Tang" },
        ["Cadillac"] = new[] { "Escalade", "CT5", "XT4", "XT5", "Lyriq" },
        ["Chery"] = new[] { "Tiggo 4 Pro", "Tiggo 7 Pro", "Tiggo 8 Pro" },
        ["Chevrolet"] = new[] { "Aveo", "Cruze", "Captiva", "Lacetti", "Spark", "Trax", "Camaro", "Corvette" },
        ["Chrysler"] = new[] { "300C", "Pacifica" },
        ["Citroen"] = new[] { "C1", "C3", "C3 Aircross", "C4", "C4 X", "C5", "C5 Aircross", "C5 X", "C-Elysee", "Berlingo", "Jumpy", "Ami" },
        ["Cupra"] = new[] { "Formentor", "Leon", "Born", "Ateca", "Tavascan", "Terramar" },
        ["Dacia"] = new[] { "Sandero", "Sandero Stepway", "Logan", "Duster", "Jogger", "Spring", "Lodgy", "Dokker" },
        ["Daewoo"] = new[] { "Lanos", "Nubira", "Matiz", "Leganza", "Tico" },
        ["Daihatsu"] = new[] { "Terios", "Sirion", "Cuore", "Materia" },
        ["Dodge"] = new[] { "Challenger", "Charger", "Durango", "RAM" },
        ["DS"] = new[] { "DS 3", "DS 4", "DS 7", "DS 9" },
        ["Ferrari"] = new[] { "Roma", "Portofino", "296 GTB", "SF90", "F8 Tributo", "812", "Purosangue" },
        ["Fiat"] = new[] { "Egea", "Egea Cross", "500", "500X", "500L", "600", "Panda", "Punto", "Linea", "Doblo", "Fiorino", "Tipo", "Bravo", "Palio", "Albea", "Siena", "Marea", "Topolino", "Ducato" },
        ["Ford"] = new[] { "Fiesta", "Focus", "Mondeo", "Kuga", "Puma", "Mustang", "Mustang Mach-E", "Ranger", "EcoSport", "Explorer", "C-Max", "S-Max", "Galaxy", "Transit", "Transit Courier", "Transit Connect", "Tourneo Courier", "Tourneo Connect", "Tourneo Custom" },
        ["Geely"] = new[] { "Emgrand", "Coolray", "Tugella", "Monjaro", "Starray" },
        ["Honda"] = new[] { "Civic", "Accord", "City", "Jazz", "CR-V", "HR-V", "ZR-V" },
        ["Hyundai"] = new[] { "i10", "i20", "i30", "Accent", "Accent Blue", "Accent Era", "Elantra", "Bayon", "Kona", "Tucson", "Santa Fe", "Ioniq", "Ioniq 5", "Ioniq 6", "Getz", "Staria" },
        ["Infiniti"] = new[] { "Q30", "Q50", "QX30", "QX50", "QX70" },
        ["Isuzu"] = new[] { "D-Max" },
        ["Jaecoo"] = new[] { "7", "8" },
        ["Jaguar"] = new[] { "XE", "XF", "XJ", "E-Pace", "F-Pace", "I-Pace", "F-Type" },
        ["Jeep"] = new[] { "Renegade", "Compass", "Cherokee", "Grand Cherokee", "Wrangler", "Avenger", "Gladiator" },
        ["Kia"] = new[] { "Picanto", "Rio", "Ceed", "XCeed", "Cerato", "Stonic", "Sportage", "Sorento", "Niro", "Soul", "Stinger", "EV3", "EV6", "EV9" },
        ["Lada"] = new[] { "Niva", "Vesta", "Samara", "Granta" },
        ["Lamborghini"] = new[] { "Huracan", "Urus", "Aventador", "Revuelto" },
        ["Lancia"] = new[] { "Ypsilon", "Delta", "Musa" },
        ["Land Rover"] = new[] { "Range Rover", "Range Rover Sport", "Range Rover Evoque", "Range Rover Velar", "Discovery", "Discovery Sport", "Defender", "Freelander" },
        ["Leapmotor"] = new[] { "T03", "C10", "B10" },
        ["Lexus"] = new[] { "LBX", "UX", "NX", "RX", "ES", "LS", "RZ" },
        ["Lotus"] = new[] { "Emira", "Eletre", "Elise", "Evora" },
        ["Maserati"] = new[] { "Ghibli", "Levante", "Quattroporte", "Grecale", "MC20", "GranTurismo" },
        ["Mazda"] = new[] { "2", "3", "6", "CX-3", "CX-30", "CX-5", "CX-60", "MX-5", "MX-30" },
        ["McLaren"] = new[] { "Artura", "GT", "GTS", "720S", "750S" },
        ["Mercedes-Benz"] = new[] { "A Serisi", "B Serisi", "C Serisi", "E Serisi", "S Serisi", "G Serisi", "V Serisi", "CLA", "CLS", "GLA", "GLB", "GLC", "GLE", "GLS", "EQA", "EQB", "EQC", "EQE", "EQS", "AMG GT", "SL", "Vito", "Sprinter" },
        ["MG"] = new[] { "MG3", "MG4", "MG5", "ZS", "HS", "Marvel R", "Cyberster" },
        ["Mini"] = new[] { "Cooper", "Countryman", "Clubman", "Aceman", "Cabrio", "Paceman" },
        ["Mitsubishi"] = new[] { "L200", "Lancer", "ASX", "Eclipse Cross", "Outlander", "Space Star", "Colt", "Pajero" },
        ["Nissan"] = new[] { "Micra", "Note", "Juke", "Qashqai", "X-Trail", "Navara", "Leaf", "Ariya", "Primera", "Almera" },
        ["Omoda"] = new[] { "5", "7", "9" },
        ["Opel"] = new[] { "Corsa", "Astra", "Insignia", "Mokka", "Crossland", "Grandland", "Frontera", "Combo", "Zafira", "Meriva", "Vectra", "Adam", "Karl" },
        ["Peugeot"] = new[] { "108", "208", "2008", "301", "308", "3008", "408", "508", "5008", "Rifter", "Partner", "Expert" },
        ["Porsche"] = new[] { "911", "718 Cayman", "718 Boxster", "Cayenne", "Macan", "Panamera", "Taycan" },
        ["Proton"] = new[] { "Saga", "Persona", "Gen-2", "Waja", "Wira" },
        ["Renault"] = new[] { "Clio", "Megane", "Megane E-Tech", "Taliant", "Symbol", "Fluence", "Captur", "Kadjar", "Koleos", "Austral", "Arkana", "Rafale", "Scenic", "Kangoo", "Twingo", "Zoe", "Laguna", "Latitude", "Talisman" },
        ["Rolls-Royce"] = new[] { "Ghost", "Phantom", "Cullinan", "Wraith", "Dawn", "Spectre" },
        ["Rover"] = new[] { "25", "45", "75", "200", "400" },
        ["Saab"] = new[] { "9-3", "9-5" },
        ["Seat"] = new[] { "Ibiza", "Leon", "Arona", "Ateca", "Tarraco", "Toledo", "Alhambra", "Cordoba" },
        ["Skoda"] = new[] { "Fabia", "Scala", "Rapid", "Octavia", "Superb", "Kamiq", "Karoq", "Kodiaq", "Enyaq", "Elroq" },
        ["Smart"] = new[] { "ForTwo", "ForFour" },
        ["SsangYong"] = new[] { "Tivoli", "Korando", "Rexton", "Torres", "Musso" },
        ["Subaru"] = new[] { "Impreza", "XV", "Crosstrek", "Forester", "Outback", "Legacy", "BRZ", "Solterra" },
        ["Suzuki"] = new[] { "Swift", "Vitara", "S-Cross", "Jimny", "SX4", "Ignis", "Baleno", "Alto" },
        ["Tata"] = new[] { "Indica", "Indigo", "Nexon" },
        ["Tesla"] = new[] { "Model 3", "Model Y", "Model S", "Model X", "Cybertruck" },
        ["Tofaş"] = new[] { "Şahin", "Doğan", "Kartal", "Serçe", "Murat 131" },
        ["Togg"] = new[] { "T10X", "T10F" },
        ["Toyota"] = new[] { "Corolla", "Corolla Cross", "C-HR", "Yaris", "Yaris Cross", "Aygo", "Aygo X", "Auris", "Avensis", "Camry", "RAV4", "Prius", "Hilux", "Land Cruiser", "Proace City", "bZ4X", "GR86", "Supra" },
        ["Volkswagen"] = new[] { "Polo", "Golf", "Jetta", "Passat", "Arteon", "T-Cross", "T-Roc", "Taigo", "Tiguan", "Touareg", "Touran", "ID.3", "ID.4", "ID.7", "Caddy", "Transporter", "Amarok", "Scirocco", "Beetle" },
        ["Volvo"] = new[] { "S60", "S90", "V40", "V60", "V90", "XC40", "XC60", "XC90", "EX30", "EX90", "C40" },
    };

    // Büyük/küçük harf fark etmeden markayı arar ve doğru yazılışını döner (örn: "bmw" -> "BMW").
    // Listede yoksa null döner.
    public static string? MarkaBul(string marka)
    {
        return Seriler.Keys.FirstOrDefault(m => string.Equals(m, marka, StringComparison.OrdinalIgnoreCase));
    }

    // Seri o markaya aitse doğru yazılışını döner (örn: Fiat + "egea" -> "Egea"), değilse null döner.
    public static string? SeriBul(string marka, string seri)
    {
        if (!Seriler.TryGetValue(marka, out var seriler))
            return null;

        return seriler.FirstOrDefault(s => string.Equals(s, seri, StringComparison.OrdinalIgnoreCase));
    }

    // Hata mesajında örnek göstermek için markanın ilk birkaç serisi
    public static string OrnekSeriler(string marka, int adet = 6)
    {
        var seriler = Seriler[marka];
        string ornekler = string.Join(", ", seriler.Take(adet));
        return seriler.Length > adet ? ornekler + "..." : ornekler;
    }
}
