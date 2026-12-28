using System;
using System.Collections.Generic;

[Serializable]
public class WarungData
{
    public int nomor;
    public int lantai = 1;
    public string namaNodeFBX;
    public string namaWarung;
    public string[] makanan;
    public string[] minuman;

    public string NamaTampil()
    {
        return $"[Lt. {lantai}] {namaWarung}";
    }

    public bool CocokDenganPencarian(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return true;
        string k = keyword.Trim().ToLowerInvariant();

        if (!string.IsNullOrEmpty(namaWarung) && namaWarung.ToLowerInvariant().Contains(k))
            return true;

        if (NamaTampil().ToLowerInvariant().Contains(k))
            return true;

        string tagLantai = $"lantai {lantai} lt {lantai} lt.{lantai} lt{lantai}";
        if (tagLantai.Contains(k))
            return true;

        if (makanan != null)
        {
            foreach (var item in makanan)
                if (!string.IsNullOrEmpty(item) && item.ToLowerInvariant().Contains(k))
                    return true;
        }

        if (minuman != null)
        {
            foreach (var item in minuman)
                if (!string.IsNullOrEmpty(item) && item.ToLowerInvariant().Contains(k))
                    return true;
        }

        return false;
    }

    public string FormatDaftarMenuRichText()
    {
        List<string> bagian = new List<string>();

        if (makanan != null && makanan.Length > 0)
        {
            string teksMakanan = "<b>Makanan:</b>\n";
            foreach (var m in makanan) teksMakanan += $"• {m}\n";
            bagian.Add(teksMakanan.TrimEnd());
        }

        if (minuman != null && minuman.Length > 0)
        {
            string teksMinuman = "<b>Minuman:</b>\n";
            foreach (var u in minuman) teksMinuman += $"• {u}\n";
            bagian.Add(teksMinuman.TrimEnd());
        }

        return string.Join("\n\n", bagian);
    }

    public string RingkasanMenu()
    {
        List<string> bagian = new List<string>();

        if (makanan != null && makanan.Length > 0)
            bagian.Add(string.Join(", ", makanan));

        if (minuman != null && minuman.Length > 0)
            bagian.Add(string.Join(", ", minuman));

        return string.Join(" • ", bagian);
    }
}

public static class KantinDatabase
{
    public static readonly List<WarungData> DaftarWarung = new List<WarungData>
    {
        // ===================== LANTAI 1 =====================
        new WarungData {
            nomor = 1,
            lantai = 1,
            namaNodeFBX = "Toko_01_BundaRayyan",
            namaWarung = "1. Bunda Rayyan",
            makanan = new[] { "Katsu", "Nasi Goreng" },
            minuman = new[] { "Aqua", "Nutrisari" }
        },
        new WarungData {
            nomor = 2,
            lantai = 1,
            namaNodeFBX = "Toko_02_AlArfa",
            namaWarung = "2. Al Arfa",
            makanan = new[] { "Indomie", "Ayam Goreng" },
            minuman = new[] { "Aqua", "Teh Pucuk" }
        },
        new WarungData {
            nomor = 3,
            lantai = 1,
            namaNodeFBX = "Toko_03_IbuYum",
            namaWarung = "3. Ibu Yum",
            makanan = new[] { "Ayam Bakar", "Nasi Goreng" },
            minuman = new[] { "Aqua", "Untirtaku" }
        },
        new WarungData {
            nomor = 4,
            lantai = 1,
            namaNodeFBX = "Toko_04_KantinBunda",
            namaWarung = "4. Kantin Bunda",
            makanan = new[] { "Ayam Jeruk", "Nasi Telor" },
            minuman = new[] { "Es Krim", "Es Teh" }
        },
        new WarungData {
            nomor = 5,
            lantai = 1,
            namaNodeFBX = "Toko_05_KantinFajri",
            namaWarung = "5. Kantin Fajri",
            makanan = new[] { "Teriyaki", "Ayam Popcorn" },
            minuman = new[] { "Milku", "Floridina" }
        },
        new WarungData {
            nomor = 6,
            lantai = 1,
            namaNodeFBX = "Toko_06_DapurUmmiAtik",
            namaWarung = "6. Dapur Ummi Atik",
            makanan = new[] { "Katsu", "Cibai" },
            minuman = new[] { "Aqua", "Nutrisari" }
        },
        new WarungData {
            nomor = 7,
            lantai = 1,
            namaNodeFBX = "Toko_07_Hijrah_TehNur",
            namaWarung = "7. Hijrah Teh Nur",
            makanan = new[] { "Ayam Geprek", "Ayam Hot Lava" },
            minuman = new[] { "Nutrisari", "Teh Sisri" }
        },
        new WarungData {
            nomor = 8,
            lantai = 1,
            namaNodeFBX = "Toko_08_KabelPakUdin",
            namaWarung = "8. Kabel Pak Udin",
            makanan = new[] { "Ayam Goreng", "Ayam Rempah" },
            minuman = new[] { "Aqua", "Milku" }
        },
        new WarungData {
            nomor = 9,
            lantai = 1,
            namaNodeFBX = "Toko_09_GerobakHayam",
            namaWarung = "9. Gerobak Hayam",
            makanan = new[] { "Indomie", "Popmie" },
            minuman = new[] { "Aqua", "Milku" }
        },
        new WarungData {
            nomor = 10,
            lantai = 1,
            namaNodeFBX = "Toko_09b_PakUdin_ChickenSteak",
            namaWarung = "10. Pak Udin Chicken Steak",
            makanan = new[] { "Chicken Steak", "Beef Steak" },
            minuman = new[] { "Aqua", "Nutrisari" }
        },
        new WarungData {
            nomor = 11,
            lantai = 1,
            namaNodeFBX = "Toko_10_SpecialAsap_SpecialKopi",
            namaWarung = "11. Special Asap & Special Kopi",
            makanan = new[] { "Ketoprak", "Indomie" },
            minuman = new[] { "Aqua", "Milku" }
        },

        // ===================== LANTAI 2 =====================
        new WarungData {
            nomor = 1,
            lantai = 2,
            namaNodeFBX = "L2_Toko_01_ChickenSteak",
            namaWarung = "1. Chicken Steak",
            makanan = new[] { "Chicken Steak" },
            minuman = new[] { "Thai Tea", "Green Tea" }
        },
        new WarungData {
            nomor = 2,
            lantai = 2,
            namaNodeFBX = "L2_Toko_02_MbaFitri",
            namaWarung = "2. Mba Fitri",
            makanan = new[] { "Nasi Goreng", "Ayam Madu" },
            minuman = new[] { "Milku", "Untirtaku" }
        },
        new WarungData {
            nomor = 3,
            lantai = 2,
            namaNodeFBX = "L2_Toko_03_BuAndin",
            namaWarung = "3. Bu Andin",
            makanan = new[] { "Ketoprak", "Ayam Geprek" },
            minuman = new[] { "Untirtaku", "Teajus" }
        },
        new WarungData {
            nomor = 4,
            lantai = 2,
            namaNodeFBX = "L2_Toko_04_BaksoKerikil",
            namaWarung = "4. Bakso Kerikil",
            makanan = new[] { "Mie Ayam", "Bakso" },
            minuman = new[] { "Untirtaku", "Es Teh" }
        },
        new WarungData {
            nomor = 5,
            lantai = 2,
            namaNodeFBX = "L2_Toko_05_SotoMieRaos",
            namaWarung = "5. Soto Mie Raos",
            makanan = new[] { "Soto Mie", "Sop Iga" },
            minuman = new[] { "Untirtaku", "Milku" }
        },
        new WarungData {
            nomor = 6,
            lantai = 2,
            namaNodeFBX = "L2_Toko_06_KopiKabel",
            namaWarung = "6. Kopi Kabel",
            makanan = Array.Empty<string>(),
            minuman = new[] { "Kopi Kabel", "Kopi Vanilla", "Vanila Milk", "Lychee Tea" }
        }
    };
}