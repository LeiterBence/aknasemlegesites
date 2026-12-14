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

            // kiiratas teszt
            for (int i = 0; i < sorSzelesseg; i++)
            {
                for (int j = 0; j < oszlopSzelesseg; j++)
                {
                    Console.Write(terkep[j, i]);
                }
                Console.WriteLine();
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
        
    }
}
