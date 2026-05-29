using System.Threading.Channels;
using static Kampüs_Harcama_Takip_Sistemi.Program;

namespace Kampüs_Harcama_Takip_Sistemi
{
    internal class Program
    {        
       static void Menü()
        {
            //Arda Arslan 253908034

            Console.WriteLine("1) Yeni Harcama Ekle");
            Console.WriteLine("2) Tüm Harcamaları Listele");
            Console.WriteLine("3) Kategoriye Göre Listele");
            Console.WriteLine("4) Toplam Harcamayı Hesapla");
            Console.WriteLine("5) Ortalama Harcamayı Hesapla");
            Console.WriteLine("6) En Yüksek Tutarlı Harcamayı Bul");
            Console.WriteLine("7) Kategori Bazlı Toplam Harcama Raporu");
            Console.WriteLine("8) Gün Bazlı Toplam Harcama Raporu");
            Console.WriteLine("9) Harcamaları Tutara Göre Sırala");
            Console.WriteLine("10) Harcama Adına Göre Arama Yap");
            Console.WriteLine("11) Toplam Kayıt Sayısını Hesapla");
            Console.WriteLine("0) Çıkış");
        }

        static void Dosya()
        {
            if(!File.Exists("harcamalar.csv"))
            {
                File.Create("harcamalar.csv").Close();
                
            }
        }

        static void Yeni_Harcama_Ekle()
        {
            try
            {
                Console.Write("Harcama adı: ");
                string harcama = Console.ReadLine();

                Console.Write("Kategori: ");
                string kategori = Console.ReadLine();

                int tutar;
                while (true)
                {
                    Console.Write("Tutar: ");
                    string tutar2 = Console.ReadLine();
                    if (int.TryParse(tutar2, out tutar) == false)
                    {
                        Console.WriteLine("Tutar alanına tam sayı giriniz.");
                    }
                    else
                    {
                        break;
                    }
                }

                int gün;
                while (true)
                {
                    Console.Write("Gün Numarası: ");
                    string gün2 = Console.ReadLine();
                    if (int.TryParse(gün2, out gün) == false)
                    {
                        Console.WriteLine("Gün alanına tam sayı giriniz.");
                    }
                    else
                    {
                        break;
                    }
                }

                string Kayıt = harcama + "," + kategori + "," + tutar + "," + gün + "\n";

                File.AppendAllText("harcamalar.csv", Kayıt);
            }
            catch(FormatException)
            {
                Console.WriteLine("Hatalı formatta giriş yaptınız: ");
            }
        }

        static void Tüm_Harcamaları_Listele()
        {
            try
            {
                string[] harcamalar = File.ReadAllLines("harcamalar.csv");

                for (int i = 0; i < harcamalar.Length; i++)
                {
                    Console.WriteLine(harcamalar[i]);
                }
            }
            catch(Exception)
            {
                Console.WriteLine("Harcama bulunamadı.");
            }
        }

        static void Kategoriye_Göre_Listele(string[] satırlar)
        {
            try
            {
                Console.Write("Aradığınız kategoriyi giriniz: ");
                string aranankategori = Console.ReadLine();
                string[] kategoriler = new string[satırlar.Length];

                for (int i = 0; i < satırlar.Length; i++)
                {
                    
                        string[] kategori = satırlar[i].Split(',');
                        kategoriler[i] = kategori[1];
                    
                }

                for (int i = 0; i < satırlar.Length; i++)
                {
                    
                        if (kategoriler[i] == aranankategori)
                        {
                            Console.WriteLine(satırlar[i]);
                        }
                    
                }
            }
            catch(FormatException)
            {
                Console.WriteLine("Hata: Hatalı formatta giriş yaptınız.");
            }
            catch (Exception)
            {
                Console.WriteLine("Aradığınız kategoride harcama bulunmamakta.");
            }
        }

        static int Toplam_Harcamayı_Hesapla(string[] satırlar)
        {
            try
            {
                int toplamharcama = 0;

                for (int i = 0; i < satırlar.Length; i++)
                {
                    string[] parcalar = satırlar[i].Split(',');
                    toplamharcama += Convert.ToInt32(parcalar[2]);
                }
                Console.WriteLine("Toplam harcama: " + toplamharcama);
                return toplamharcama;
            }
            catch(Exception)
            {
                Console.WriteLine("Harcama bulunamadı.");
                return 0;
            }
        }

        static double Ortalama_Harcamayı_Hesapla(string[] satırlar)
        {
            try 
            { 
            int toplam = Toplam_Harcamayı_Hesapla(satırlar);
            double ortalama = (double)toplam / satırlar.Length;
            return ortalama;
            }
            catch (Exception)
            {
                Console.WriteLine("Harcama bulunamadı.");
                return 0;
            }
        }

        static int[] Fiyat_Listesi_Hazırlama(string[] satırlar)
        {
            int[] fiyatlistesi = new int[satırlar.Length];
            for(int i =0;i<satırlar.Length;i++)
            {
                string[] fiyat = satırlar[i].Split(',');
                fiyatlistesi[i] = Convert.ToInt32(fiyat[2]);
            }
            return fiyatlistesi;
        }

        static int En_Yüksek_Tutarlı_Harcamayı_Bul(int[] fiyatlistesi,int fiyatindeks,int enbüyük)
        {
            if (fiyatindeks == fiyatlistesi.Length)
            {
                return enbüyük;
            }


            if (fiyatlistesi[fiyatindeks] > enbüyük)
            {
                enbüyük = fiyatlistesi[fiyatindeks];
            }


            return En_Yüksek_Tutarlı_Harcamayı_Bul(fiyatlistesi, fiyatindeks + 1, enbüyük);
        }

        static void Kategori_Bazlı_Toplam_Harcama_Raporu(string[] satırlar)
        {
            try
            {
                string[] kategoriler = new string[satırlar.Length];
                int[] kategorifiyatları = new int[satırlar.Length];
                int kategoriindeks = 0;

                for (int i = 0; i < satırlar.Length; i++)
                {
                    string[] parcalar = satırlar[i].Split(",");
                    string kategori = parcalar[1];
                    int fiyat = Convert.ToInt32(parcalar[2]);
                    bool kategori_varmı = false;

                    for (int j = 0; j < kategoriindeks; j++)
                    {
                        if(kategori == kategoriler[j])
                        {
                            kategorifiyatları[j] += fiyat;
                            kategori_varmı = true;
                            break;
                        }
                    }
                    if(kategori_varmı==false)
                    {
                        kategoriler[kategoriindeks] = kategori;
                        kategorifiyatları[kategoriindeks] = fiyat;
                        kategoriindeks++;
                    }
                }
                for (int i = 0; i < kategoriindeks; i++)
                {
                    Console.Write(kategoriler[i]+"   ");
                    int yıldızsayısı = kategorifiyatları[i] / 10;
                    for(int j = 0;j < yıldızsayısı;j++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            }
            catch(Exception)
            {
                Console.WriteLine("Harcama bulunamadı.");
            }
        }

        static void Gün_Bazlı_Toplam_Harcama_Raporu(string[] satırlar)
        {
            try
            {
                int[] günler = new int[satırlar.Length];
                int[] günfiyatları = new int[satırlar.Length];
                int günindeks = 0;

                for (int i = 0; i < satırlar.Length; i++)
                {
                    string[] parcalar = satırlar[i].Split(",");
                    int gün = Convert.ToInt32(parcalar[3]);
                    int fiyat = Convert.ToInt32(parcalar[2]);
                    bool gün_varmı = false;

                    for (int j = 0; j < günindeks; j++)
                    {
                        if (gün == günler[j])
                        {
                            günfiyatları[j] += fiyat;
                            gün_varmı = true;
                            break;
                        }
                    }
                    if (gün_varmı == false)
                    {
                        günler[günindeks] = gün;
                        günfiyatları[günindeks] = fiyat;
                        günindeks++;
                    }
                }
                for (int i = 0; i < günindeks; i++)
                {
                    Console.Write("Gün"+günler[i] + "   ");
                    int yıldızsayısı = günfiyatları[i] / 10;
                    for (int j = 0; j < yıldızsayısı; j++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Harcama bulunamadı.");
            }
        }

        static void Harcamaları_Tutara_Göre_Sırala(string[] satırlar)
        {
            try
            {
                int[] fiyatlistesi = new int[satırlar.Length];
                for (int i = 0; i < satırlar.Length; i++)
                {
                    string[] parcalar = satırlar[i].Split(',');
                    fiyatlistesi[i] = Convert.ToInt32(parcalar[2]);
                }

                for (int i = 0; i < fiyatlistesi.Length - 1; i++)
                {
                    for (int j = 0; j < fiyatlistesi.Length - i - 1; j++)
                    {
                        if (fiyatlistesi[j] > fiyatlistesi[j + 1])
                        {
                            int temp = fiyatlistesi[j];
                            fiyatlistesi[j] = fiyatlistesi[j + 1];
                            fiyatlistesi[j + 1] = temp;
                        }
                    }
                }

                for (int i = 0; i < fiyatlistesi.Length; i++)
                {
                    Console.Write(fiyatlistesi[i] + " ");
                }
            }
            catch(Exception)
            {
                Console.WriteLine("Harcama bulunamadı");
            }
        }

        static void Harcama_Adına_Göre_Arama_Yap_Linear(string[] satırlar,string arama)
        {
            try
            {
                string[] harcamalar = new string[satırlar.Length];
                for (int i = 0; i < satırlar.Length; i++)
                {
                    string[] harcama = satırlar[i].Split(',');
                    harcamalar[i] = harcama[0]; 
                }

                int aramasayısı = 0;
                bool aramabulundu_mu = false;
                for (int i = 0; i < harcamalar.Length; i++)
                {
                    aramasayısı++;
                    if (harcamalar[i] == arama)
                    {
                        Console.WriteLine("Arama " + aramasayısı + ". elemanda");
                        aramabulundu_mu = true;
                        break;
                    }
                }
                if (aramabulundu_mu == false)
                {
                    Console.WriteLine("Aradığınız harcama bulunamadı.");

                }
            }
            catch (Exception)
            {
                Console.WriteLine("Harcama bulunamadı");
            }

        }
        static void Harcama_Adına_Göre_Arama_Yap_Binary(string[] satırlar,string arama)
        {
            try
            {
                string [] harcamalar = new string[satırlar.Length];
                for (int i = 0; i < satırlar.Length; i++)
                {
                    string[] harcama = satırlar[i].Split(',');
                    harcamalar[i] = harcama[0];
                }

                //Burda internetten harflerin sıralama yapılıp yapılmiyicağı hakkında bir yardım aldım ama onun dışındaki mantık ve kodlama bana ait
                for (int i = 0; i < harcamalar.Length - 1; i++)
                {
                    for (int j = 0; j < harcamalar.Length - i - 1; j++)
                    {
                        char harf1 = harcamalar[j][0];
                        char harf2 = harcamalar[j + 1][0];

                        if (harf1 > harf2)
                        {
                            string temp = harcamalar[j];
                            harcamalar[j] = harcamalar[j + 1];
                            harcamalar[j + 1] = temp;
                        }
                    }
                }

                int aramasayısı = 0;
                bool aramabulundu_mu = false;
                int sol = 0;
                int sağ = harcamalar.Length - 1;

                while (sol <= sağ)
                {
                    aramasayısı++;
                    int orta = (sol + sağ) / 2;

                    if (harcamalar[orta] == arama)
                    {
                        Console.WriteLine("Arama " + aramasayısı + ". adımda bulundu.");
                        aramabulundu_mu = true;
                        break;
                    }

                    else if (harcamalar[orta][0] < arama[0])
                    {
                        sol = orta + 1; 
                    }
                    else
                    {
                        sağ = orta - 1; 
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Harcama bulunamadı");
            }
        }

        static int Toplam_Kayıt_Sayısını_Hesapla(string[] satırlar,int kayıtsayısı)
        {
            if (kayıtsayısı == satırlar.Length)
                return 0;

            return 1 + Toplam_Kayıt_Sayısını_Hesapla(satırlar,kayıtsayısı+1);
        }

        static void Main(string[] args)
        {
            bool devamlılık = true;
            Dosya();
            while (devamlılık)
            {
                try
                {
                    string[] ilksatırlar = File.ReadAllLines("harcamalar.csv");
 
                    int gercekadet = 0;
                    for (int i = 0; i < ilksatırlar.Length; i++)
                    {
                        if (ilksatırlar[i] != "") 
                        {
                            gercekadet++;
                        }
                    }

                    string[] satırlar = new string[gercekadet];
                    int satırlarindeks = 0;

                    for (int i = 0; i < ilksatırlar.Length; i++)
                    {
                        if (ilksatırlar[i] != "")
                        {
                            satırlar[satırlarindeks] = ilksatırlar[i];
                            satırlarindeks++;
                        }
                    }

                    Menü();
                    Console.Write("Seçim: ");
                    int secim = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine();

                    switch (secim)
                    {
                        case 0:
                            devamlılık = false;
                            break;

                        case 1:
                            Yeni_Harcama_Ekle();
                            break;

                        case 2:
                            Tüm_Harcamaları_Listele();
                            break;

                        case 3:
                            Kategoriye_Göre_Listele(satırlar);  
                            break;

                        case 4:
                            Toplam_Harcamayı_Hesapla(satırlar);
                            break;

                        case 5:
                            Console.WriteLine("Ortalama harcama: " + Ortalama_Harcamayı_Hesapla(satırlar));
                            break;

                        case 6:
                            int[] fiyatlar = Fiyat_Listesi_Hazırlama(satırlar);
                            int enYüksek = En_Yüksek_Tutarlı_Harcamayı_Bul(fiyatlar, 0, fiyatlar[0]);
                            Console.WriteLine("En yüksek tutarlı harcama: " + enYüksek);
                            break;

                        case 7:
                            Kategori_Bazlı_Toplam_Harcama_Raporu(satırlar);
                            break;

                        case 8:
                            Gün_Bazlı_Toplam_Harcama_Raporu(satırlar);
                            break;

                        case 9:
                            Harcamaları_Tutara_Göre_Sırala(satırlar);
                            Console.WriteLine();
                            break;

                        case 10:
                            Console.Write("Aramak istediğiniz harcama adını giriniz: ");
                            string arama = Console.ReadLine();

                            Console.WriteLine("Linear Arama Sonuçları:");
                            Harcama_Adına_Göre_Arama_Yap_Linear(satırlar,arama);

                            Console.WriteLine("Binary Arama Sonuçları:");
                            Harcama_Adına_Göre_Arama_Yap_Binary(satırlar,arama);
                            break;

                        case 11:
                            int kayıtsayısı = Toplam_Kayıt_Sayısını_Hesapla(satırlar, 0); 
                            Console.WriteLine("Sistemde kayıtlı toplam harcama sayısı: "+kayıtsayısı);
                            break;

                    }
                    Console.WriteLine();

                }

                catch (FormatException)
                {
                    Console.WriteLine("Hata: Yanlış formatta değer girdiniz.");
                    Console.WriteLine();
                }
            }
        }
    }
}
