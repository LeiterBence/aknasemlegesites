namespace aknasemlegesites
{
    internal class Program
    {
        // 0 = ures 
        // 1 = akna
        // 2 = talalt akna
        // 3 = ures eltalalva
        static int[,] terkep;
        static int oszlopSzelesseg;
        static int sorSzelesseg;
        static int aknakSzama;
        static int lovesSzam = 0;
        static string aktualisSablon = "menu";
        static int utolsoLovesOszlop = 0;
        static int utolsoLovesSor = 0;
        static List<string> talaltIranyok = new List<string>();
        static int kilottAknak = 0;
        static string elozoLovesEredmenye = "";
        static void Main(string[] args)
        {

            //bekeresek
            while (true)
            {
                Console.Write("Írd be az oszlopok számát: ");
                oszlopSzelesseg = Convert.ToInt32(Console.ReadLine());
                if (oszlopSzelesseg < 5 || oszlopSzelesseg > 70) continue;

                Console.Write("Írd be a sorok számát: ");
                sorSzelesseg = Convert.ToInt32(Console.ReadLine());
                if (sorSzelesseg < 5 || sorSzelesseg > 20) continue;
                else break;
            }
            //aknak szamanak kiszamitasa
            fv_aknakSzamaBekeres();

            terkep = new int[oszlopSzelesseg, sorSzelesseg];
            fv_aknakVeletlenGeneralasa();

            

            while (true)
            {

                Console.Clear();
                fv_sablonKiiratas(aktualisSablon);

                if (aktualisSablon == "map" && sorSzelesseg > 9)
                {
                    Console.SetCursorPosition(0, 19 + sorSzelesseg - 9);
                }
                else
                {
                    Console.SetCursorPosition(0, 19);
                }
                Console.Write("Lövés oszlopa: ");
                string lovesOszlop = Console.ReadLine();
                string lovesEllenorzesOszlop = fv_lovesBekeresEllenorzese(lovesOszlop);
                if (lovesEllenorzesOszlop == "exit") break;
                else if (lovesEllenorzesOszlop == "atvaltas") continue;

                Console.Write("Lövés sora: ");
                string lovesSor = Console.ReadLine();
                string lovesEllenorzesSor = fv_lovesBekeresEllenorzese(lovesSor);
                if (lovesEllenorzesSor == "exit") break;
                else if (lovesEllenorzesSor == "atvaltas") continue;



                utolsoLovesOszlop = int.Parse(lovesOszlop)-1;
                utolsoLovesSor = int.Parse(lovesSor) - 1;
                if (terkep[utolsoLovesOszlop, utolsoLovesSor] == 1) //jo loves
                {
                    terkep[utolsoLovesOszlop, utolsoLovesSor] = 2;
                    
                    kilottAknak++;
                    lovesSzam++;
                    elozoLovesEredmenye = "Az eltalált mező egy akna volt!";
                }
                else if (terkep[utolsoLovesOszlop, utolsoLovesSor] == 0) // rossz loves
                {
                    terkep[utolsoLovesOszlop, utolsoLovesSor] = 3;

                    lovesSzam++;
                    elozoLovesEredmenye = "Az eltalált mező nem egy akna volt!";

                }
                else if(terkep[utolsoLovesOszlop, utolsoLovesSor] == 2) // mar eltalalt akna
                {
                    lovesSzam++;
                    elozoLovesEredmenye = "Ezt az aknát már eltaláltad!";
                }
                    fv_iranyellenorzes();

            }

        }
        static void fv_aknakSzamaBekeres()
        {
            int maxAknakSzama = oszlopSzelesseg * sorSzelesseg / 10;
            while (true)
            {
                Console.Write($"Írd be az aknák számát (1-{maxAknakSzama}): ");
                aknakSzama = Convert.ToInt32(Console.ReadLine());
                if (aknakSzama < 1 || aknakSzama > maxAknakSzama) continue;
                else break;
            }
        }

        static void fv_aknakVeletlenGeneralasa()
        {
            Random veletlen = new Random();

            int oszlopVeletlen;
            int sorVeletlen;
            for (int i = 0; i < aknakSzama; i++)
            {
                oszlopVeletlen = veletlen.Next(oszlopSzelesseg);
                sorVeletlen = veletlen.Next(sorSzelesseg);
                if (terkep[oszlopVeletlen, sorVeletlen] == 0) terkep[oszlopVeletlen, sorVeletlen] = 1;
            }
        }

        static void fv_sablonKiiratas(string kivalasztottSablon)
        {
            Console.Clear();
            Console.SetCursorPosition(13, 0);
            Console.WriteLine("┌───────────────────────────┐");
            Console.SetCursorPosition(13, 1);
            Console.WriteLine("│     AKNA SEMLEGESÍTÉS     │");
            Console.SetCursorPosition(13, 2);
            Console.WriteLine("└───────────────────────────┘");


            Console.SetCursorPosition(0, 3);
            Console.WriteLine(elozoLovesEredmenye);




            if (kivalasztottSablon == "menu")
            {
                //menu kiiras
                Console.SetCursorPosition(44, 0);
                Console.WriteLine("┌────────────────┐");
                Console.SetCursorPosition(44, 1);
                Console.WriteLine("│      MENÜ      │");
                Console.SetCursorPosition(44, 2);
                Console.WriteLine("└────────────────┘");

                //allapotbox
                Console.SetCursorPosition(0, 4);
                Console.WriteLine('┌' + new string('─', 23) + '┐');

                for (int i = 0; i < 10; i++)
                {
                    Console.SetCursorPosition(0, i + 5);
                    Console.WriteLine('│');
                    Console.SetCursorPosition(24, i + 5);
                    Console.WriteLine('│');
                }
                Console.SetCursorPosition(0, 15);
                Console.WriteLine('└' + new string('─', 23) + '┘');

                Console.SetCursorPosition(2, 6);
                Console.WriteLine("Lövések: " + lovesSzam);

                Console.SetCursorPosition(2, 9);
                Console.WriteLine("Megmaradt aknák: " + aknakSzama);

                double hatekonysag = 0;
                if (lovesSzam > 0) 
                { 
                    hatekonysag = (double)kilottAknak / lovesSzam * 100.0; 
                }

                Console.SetCursorPosition(2, 12);
                Console.WriteLine($"Hatékonyság: {hatekonysag}%");

                //iranyokbox

                Console.SetCursorPosition(30, 4);
                Console.WriteLine('┌' + new string('─', 33) + '┐');

                for (int i = 0; i < 10; i++)
                {
                    Console.SetCursorPosition(30, i + 5);
                    Console.WriteLine('│');
                    Console.SetCursorPosition(64, i + 5);
                    Console.WriteLine('│');
                }
                Console.SetCursorPosition(30, 15);
                Console.WriteLine('└' + new string('─', 33) + '┘');

                if (talaltIranyok.Count > 0)
                {
                    for (int i = 0; i < talaltIranyok.Count; i++)
                    {
                        Console.SetCursorPosition(33, i + 6);
                        Console.WriteLine(talaltIranyok[i]);
                    }
                }
                else
                {
                    Console.SetCursorPosition(32, 6);
                    Console.WriteLine("A vizsgált mezőkön nincs akna.");
                }




            }
            else if (kivalasztottSablon == "map")
            {
                Console.SetCursorPosition(44, 0);
                Console.WriteLine("┌────────────────┐");
                Console.SetCursorPosition(44, 1);
                Console.WriteLine("│     TÉRKÉP     │");
                Console.SetCursorPosition(44, 2);
                Console.WriteLine("└────────────────┘");


                int ketjegyuSzamCounter = 0;

                //fuggoleges szamok
                Console.SetCursorPosition(18, 6);
                for (int i = 1; i <= oszlopSzelesseg; i++)
                {
                    Console.Write($"{i} ");
                    if (i > 9) ketjegyuSzamCounter++;
                }

                //vizszintes szamok
                for (int i = 1; i <= sorSzelesseg; i++)
                {
                    if (i < 10)
                    {
                        Console.SetCursorPosition(16, i + 6);
                        Console.WriteLine(i);
                        continue;
                    }
                    Console.SetCursorPosition(15, i + 6);
                    Console.WriteLine(i);
                }


                //mapbox
                Console.SetCursorPosition(13, 4);
                Console.WriteLine('┌' + new string('─', oszlopSzelesseg * 2 + 5 + ketjegyuSzamCounter) + '┐');

                for (int i = 0; i < sorSzelesseg + 4; i++)
                {

                    Console.SetCursorPosition(13, i + 5);
                    Console.WriteLine('│');
                    Console.SetCursorPosition(oszlopSzelesseg * 2 + 19 + ketjegyuSzamCounter, i + 5);
                    Console.WriteLine('│');
                }
                Console.SetCursorPosition(13, sorSzelesseg + 8);
                Console.WriteLine('└' + new string('─', oszlopSzelesseg * 2 + 5 + ketjegyuSzamCounter) + '┘');

                char aktualisKarakter = '.';
                int kiirasYIndex = 7;


                //terkep tömb kiirása
                for (int i = 0; i < sorSzelesseg; i++)
                {
                    Console.SetCursorPosition(18, kiirasYIndex);
                    for (int j = 0; j < oszlopSzelesseg; j++)
                    {
                        if (terkep[j, i] == 0) aktualisKarakter = '.';
                        else if (terkep[j, i] == 2) aktualisKarakter = 'X';
                        else if (terkep[j, i] == 3) aktualisKarakter = 'o';
                        if (j >= 8)
                        {
                            Console.Write($"{aktualisKarakter}  ");
                            continue;
                        }
                        else Console.Write($"{aktualisKarakter} ");
                    }
                    kiirasYIndex++;
                }

            }

        }

        static void fv_iranyellenorzes()//a feladat
        {
            

            if (utolsoLovesSor > 0)// észak
            {
                if (terkep[utolsoLovesOszlop, utolsoLovesSor - 1] == 1) 
                    talaltIranyok.Add("Akna északra");
            }
            if (utolsoLovesOszlop >0 && utolsoLovesSor > 0)// észak-nyugat
            {
                if (terkep[utolsoLovesOszlop - 1, utolsoLovesSor - 1] == 1) 
                    talaltIranyok.Add("Akna észak-nyugatra");// észak-nyugat
            }
            if (utolsoLovesOszlop > 0)// nyugat
            {
                if (terkep[utolsoLovesOszlop - 1, utolsoLovesSor] == 1) 
                    talaltIranyok.Add("Akna nyugatra");
            }
            if(utolsoLovesOszlop > 0 && utolsoLovesSor < sorSzelesseg - 1)// dél-nyugat
            {
                if (terkep[utolsoLovesOszlop - 1, utolsoLovesSor + 1] == 1) 
                    talaltIranyok.Add("Akna dél-nyugatra");
            }
            if(utolsoLovesSor < sorSzelesseg - 1)// dél
            {
                if (terkep[utolsoLovesOszlop, utolsoLovesSor + 1] == 1) 
                    talaltIranyok.Add("Akna délre");
            }
            if(utolsoLovesOszlop < oszlopSzelesseg-1 && utolsoLovesSor < sorSzelesseg - 1)// dél-kelet
            {
                if (terkep[utolsoLovesOszlop + 1, utolsoLovesSor + 1] == 1) 
                    talaltIranyok.Add("Akna dél-keletre");
            }
            if(utolsoLovesOszlop < oszlopSzelesseg - 1)//kelet
            {
                if (terkep[utolsoLovesOszlop + 1, utolsoLovesSor] == 1) 
                    talaltIranyok.Add("Akna keletre");
            }
            if(utolsoLovesSor > 0 && utolsoLovesOszlop < oszlopSzelesseg-1) // észak-kelet
            {
                if (terkep[utolsoLovesOszlop + 1, utolsoLovesSor - 1] == 1) 
                    talaltIranyok.Add("Akna észak-keletre");
            }
        }

        static string fv_lovesBekeresEllenorzese(string bekeres)
        {
            switch (bekeres.ToLower())
            {
                case "exit":
                    {
                        return "exit";
                    }
                case "map":
                    {
                        aktualisSablon = "map";
                        return "atvaltas";
                    }
                case "menu":
                    {
                        aktualisSablon = "menu";
                        return "atvaltas";
                    }
                default:
                    return "";
            }
        }

    }
}