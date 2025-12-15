using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program1
{

    static void Main(string[] args)
    {
        List<string> soubory = Directory.GetFiles("vstupni_soubory", "*.txt").ToList();
        soubory.Sort();

        for (int i = 0; i < soubory.Count; i++)
        {
            string soubor = soubory[i];
            Console.WriteLine("= " + Path.GetFileName(soubor) + " =");
            ZpracujSoubor(soubor);

            Console.WriteLine("");
        }

        static void ZpracujSoubor(string cesta)
        {
            List<string> radky = File.ReadAllLines(cesta).ToList();

            int pocetPrekazek = Convert.ToInt32(radky[0]);

            Dictionary<string, bool> prekazky = new Dictionary<string, bool>();

            int radek = 1;
            for (int i = 0; i < pocetPrekazek; i++)
            {
                string[] casti = radky[radek].Split(' ');
                int px = Convert.ToInt32(casti[0]);
                int py = Convert.ToInt32(casti[1]);
                string klic = px.ToString() + "," + py.ToString();
                prekazky[klic] = true;
                radek = radek + 1;
            }
            string[] startCasti = radky[radek].Split(' ');
            int startX = Convert.ToInt32(startCasti[0]);
            int startY = Convert.ToInt32(startCasti[1]);
            radek = radek + 1;

            string[] cilCasti = radky[radek].Split(' ');
            int cilX = Convert.ToInt32(cilCasti[0]);
            int cilY = Convert.ToInt32(cilCasti[1]);

            int vysledek = NajdiCestuDFS(prekazky, startX, startY, cilX, cilY);
            if (vysledek == -1)
            {
                Console.WriteLine("Do cile se kralem nejde dostat.");
            }
            else
            {
                Console.WriteLine(vysledek);
            }
        }
        static bool JePrekazka(Dictionary<string, bool> prekazky, int x, int y)
        {
            string klic = x.ToString() + "," + y.ToString();
            if (prekazky.ContainsKey(klic))
            {
                if (prekazky[klic] == true)
                {
                    return true;
                }
            }
            return false;
        }

        static bool JeNaSachovnici(int x, int y)
        {
            if (x < 0) return false;
            if (x > 7) return false;

            if (y < 0) return false;
            if (y > 7) return false;
            return true;
        }


        static bool ByloNavstiveno(List<string> navstivene, int x, int y)
        {
            string klic = x.ToString() + "," + y.ToString();
            for (int i = 0; i < navstivene.Count; i++)
            {
                if (navstivene[i] == klic)
                {
                    return true;
                }
            }
            return false;
        }

        static int NajdiCestuDFS(Dictionary<string, bool> prekazky, int startX, int startY, int cilX, int cilY)
        {
            if (startX == cilX && startY == cilY)
            {
                return 0;
            }

            if (JePrekazka(prekazky, startX, startY) || JePrekazka(prekazky, cilX, cilY))
            {
                return -1;
            }

            int nejlepsi = int.MaxValue;
            List<string> navstivene = new List<string>();

            nejlepsi = DFSRekurze(prekazky, startX, startY, cilX, cilY, navstivene, 0, nejlepsi);

            if (nejlepsi == int.MaxValue)
            {
                return -1;
            }
            return nejlepsi;
        }
        static int DFSRekurze(Dictionary<string, bool> prekazky, int x, int y, int cilX, int cilY,
                               List<string> navstivene, int aktualniKroky, int nejlepsi)
        {
            if (x == cilX && y == cilY)
            {
                return aktualniKroky;
            }

            if (aktualniKroky >= nejlepsi)
            {
                return nejlepsi;
            }
            string klic = x.ToString() + "," + y.ToString();
            navstivene.Add(klic);
            int[] smerX = new int[8];
            int[] smerY = new int[8];
            smerX[0] = -1; smerY[0] = -1;
            smerX[1] = -1; smerY[1] = 0;
            smerX[2] = -1; smerY[2] = 1;
            smerX[3] = 0; smerY[3] = -1;
            smerX[4] = 0; smerY[4] = 1;
            smerX[5] = 1; smerY[5] = -1;
            smerX[6] = 1; smerY[6] = 0;
            smerX[7] = 1; smerY[7] = 1;

            for (int i = 0; i < 8; i++)
            {
                int novyX = x + smerX[i];
                int novyY = y + smerY[i];

                if (JeNaSachovnici(novyX, novyY) == true)
                {
                    if (JePrekazka(prekazky, novyX, novyY) == false)
                    {
                        if (ByloNavstiveno(navstivene, novyX, novyY) == false)
                        {int vysledek = DFSRekurze(prekazky, novyX, novyY, cilX, cilY, navstivene, aktualniKroky + 1, nejlepsi);
                            if (vysledek < nejlepsi)
                            {
                               nejlepsi = vysledek;
                            }
                        }
                    }
                }
            }
            navstivene.Remove(klic);
            return nejlepsi;
        }
    }
}




