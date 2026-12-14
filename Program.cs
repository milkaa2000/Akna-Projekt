using System;

namespace Akna_Projekt_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1. Palya elokeszitese: 
            int oszlopok = 0;
            while (oszlopok < 5 ||oszlopok > 70)
            {
                Console.WriteLine("Adja meg az oszlopok számát (5-70): ");
                oszlopok = int.Parse(Console.ReadLine());
            } 

            int sorok = 0; 
            while (sorok < 5 || sorok > 20)
            {
                Console.WriteLine("Adja meg a sorok számát (5-20): ");
                sorok = int.Parse(Console.ReadLine());
            }

            int maximalisAkna = (sorok * oszlopok) / 10;
            int aknakDarabSzama = 0;
            while (aknakDarabSzama < 1 || aknakDarabSzama > maximalisAkna)
            {
                Console.WriteLine($"Adja meg az aknák számát (1 - {maximalisAkna}): ");
                aknakDarabSzama = int.Parse(Console.ReadLine());
            }

            //---terkep: (segedlet) 

            int[,] terkep = new int[sorok, oszlopok];
            Random vel = new Random();
            int lerakottAknak = 0;

            while (lerakottAknak < aknakDarabSzama)
            {
                int randomSor = vel.Next(sorok);
                int randomOszlop = vel.Next(oszlopok);

                if (terkep[randomSor, randomOszlop] == 0)
                {
                    terkep[randomSor, randomOszlop] = 1;
                    lerakottAknak++;
                }
            }

            //---allapotok

            int lovesekSzama = 0;
            int semlegesitettAknak = 0;
            int megmaradtAknak = aknakDarabSzama;
            bool jatekVege = false;

            string[] iranySegedletek =
            {
                "Akna északra.",
                "Akna északkeletre.",
                "Akna keletre.",
                "Akna délkeletre.",
                "Akna délre.",
                "Akna délnyugatra.",
                "Akna nyugatra.",
                "Akna északnyugatra."
            };

            int[] sorLepes = {-1, -1, 0, 1, 1, 1, 0, -1};
            int[] oszlopLepes = {0, 1, 1, 1, 0, -1, -1, -1};

            Console.Clear();
            AllapotKiiras(lovesekSzama, megmaradtAknak, semlegesitettAknak);

            // 2. Fociklus:

            while (!jatekVege)
            {
                //---oszlop bekeres
                int lovesX = -1;
                while (lovesX < 1 || lovesX > oszlopok)
                {
                    Console.Write($"Lövés oszlopa (1-{oszlopok}): ");
                    string bemenetX = Console.ReadLine().ToLower();

                    if (bemenetX == "exit")
                    {
                        Console.WriteLine("Kilépett a játékból.");
                        return;
                    }
                    if (bemenetX == "map")
                    {
                        TerkepKiiras(terkep, sorok, oszlopok);
                        continue;
                    }

                    lovesX = int.Parse(bemenetX);
                }

                //-sor bekeres
                int lovesY = -1;
                while (lovesY < 1 || lovesY > sorok)
                {
                    Console.Write($"Lövés sora (1-{sorok}): ");
                    string bemenetY = Console.ReadLine().ToLower();

                    if (bemenetY == "exit")
                    {
                        Console.WriteLine("Kilépett a játékból.");
                        return;
                    }
                    if (bemenetY == "map")
                    {
                        TerkepKiiras(terkep, sorok, oszlopok);
                        continue;
                    }

                    lovesY = int.Parse(bemenetY);
                }

                lovesekSzama++;
                int x = lovesX - 1;
                int y = lovesY - 1;
                int mezoAllapot = terkep[y, x];

                if (mezoAllapot == 1)
                {
                    //---uj talalat
                    terkep[y, x] = 2;
                    semlegesitettAknak++;
                    megmaradtAknak--;

                    Console.Clear();
                    AllapotKiiras(lovesekSzama, megmaradtAknak, semlegesitettAknak);
                    Console.WriteLine("Találat! Az akna semlegesítve.");

                    if (megmaradtAknak == 0)
                    {
                        Console.WriteLine("Gratulálok! Minden aknát semlegesítettél, győztél!");
                        jatekVege = true;
                    }
                }
                else if (mezoAllapot == 2)
                {
                    //--- ismet talalt
                    Console.Clear();
                    AllapotKiiras(lovesekSzama, megmaradtAknak, semlegesitettAknak);
                    Console.WriteLine("Ezt az aknát már eltalálta!");
                }
                else
                {
                    
                    terkep[y, x] = 3;

                    Console.Clear();
                    AllapotKiiras(lovesekSzama, megmaradtAknak, semlegesitettAknak);
                    Console.WriteLine("Üres mező.");

                    // 3. keresomuszer (a)
                    bool talaltAknatAKozelben = false;

                    for (int irany = 0; irany < 8; irany++)
                    {
                        int vizsgaltSor = y + sorLepes[irany];
                        int vizsgaltOszlop = x + oszlopLepes[irany];

                        if (vizsgaltSor >= 0 && vizsgaltSor < sorok && vizsgaltOszlop >= 0 && vizsgaltOszlop < oszlopok)
                        {
                            if (terkep[vizsgaltSor, vizsgaltOszlop] == 1)
                            {
                                Console.WriteLine(iranySegedletek[irany]);
                                talaltAknatAKozelben = true;
                            }
                        }
                    }

                    if (!talaltAknatAKozelben)
                    {
                        Console.WriteLine("A vizsgált mezőkön nincs akna.");
                    }
                }
            }
            // 4. allapotkijelzes
            static void AllapotKiiras(int lovesek, int megmaradt, int semlegesitett)
            {
                double hatekonysag = 0;
                if (lovesek > 0)
                {
                    hatekonysag = 100.0 * semlegesitett / lovesek;
                }

                Console.WriteLine("AKNA SEMLEGESÍTÉS");
                Console.WriteLine($"Lövések: {lovesek}  |  Megmaradt aknák: {megmaradt}  |  Hatékonyság: {hatekonysag:0}%");
                Console.WriteLine();
            }

            static void TerkepKiiras(int[,] terkep, int sorok, int oszlopok)
            {
                Console.Write("   ");
                for (int o = 1; o <= oszlopok; o++)
                {
                    Console.Write($"{o} ");
                }
                Console.WriteLine();

                for (int s = 0; s < sorok; s++)
                {
                    Console.Write($"{s + 1,2} ");
                    for (int o = 0; o < oszlopok; o++)
                    {
                        int ertek = terkep[s, o];
                        if (ertek == 2)
                        {
                            Console.Write("X ");
                        }
                        else if (ertek == 3)
                        {
                            Console.Write("o ");
                        }
                        else
                        {
                            Console.Write(". ");
                        }
                    }
                    Console.WriteLine();
                }
                Console.WriteLine(". érintetlen   o mellélövés   X találat");
            }
        }
    }
}
