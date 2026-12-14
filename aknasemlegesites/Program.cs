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

            bool fut = true;
            while (fut)
            {
                fv_sablonKiiratas("map");
                Console.ReadLine();
                break;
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
                Console.WriteLine("Lövések: ", lovesSzam);

                Console.SetCursorPosition(2, 9);
                Console.WriteLine("Megmaradt aknák: ", aknakSzama);

                Console.SetCursorPosition(2, 12);
                Console.WriteLine("Hatékonyság: ", lovesSzam / aknakSzama * 100 + '%');

                //iranyokbox

                Console.SetCursorPosition(30, 4);
                Console.WriteLine('┌' + new string('─', 23) + '┐');

                for (int i = 0; i < 10; i++)
                {
                    Console.SetCursorPosition(30, i + 5);
                    Console.WriteLine('│');
                    Console.SetCursorPosition(54, i + 5);
                    Console.WriteLine('│');
                }
                Console.SetCursorPosition(30, 15);
                Console.WriteLine('└' + new string('─', 23) + '┘');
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
                        Console.Write($"{aktualisKarakter} ");
                    }
                    kiirasYIndex++;
                }

            }

        }

    }
}