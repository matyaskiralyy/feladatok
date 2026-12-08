namespace Collections_gyakorlas
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Gyumolcs alma = new Gyumolcs("alma", 0.4, "piros", 120);
            Gyumolcs korte = new Gyumolcs("korte", 0.3, "zöld", 120);
            Gyumolcs narancs = new Gyumolcs("narancs", 1.4, "narancssárga", 89);
            Gyumolcs banan = new Gyumolcs("banan", 0.8, "zöld", 45);
            Gyumolcs szilva = new Gyumolcs("szilva", 0.2, "piros", 100);

            List<Gyumolcs> gyumolcsok = new List<Gyumolcs>() { alma, korte, narancs, banan, szilva};

            #region Elso feladat - legnagyobb/legkisebb
            /*
                Írd ki minden gyümölcs nevét a gyumolcsok listából
                Keresd meg a legnehezebb gyümölcsöt és írd ki a nevét és súlyát
             */
            Console.WriteLine("\nElső feladat");

            foreach(Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Nev);
            }

            Gyumolcs legnehezebbGyumolcs = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if(gy.Suly > legnehezebbGyumolcs.Suly)
                {
                    legnehezebbGyumolcs = gy;
                }
            }

            Console.WriteLine($"Legnehezebb gyümölcs: {legnehezebbGyumolcs.Nev}, {legnehezebbGyumolcs.Suly}");



            /*
                Írd ki minden gyümölcs súlyát a gyumolcsok listából
                Keresd meg a legkonnyebb gyumolcsot és írd ki a nevét és súlyát
             */

            Console.WriteLine("\nMásodik feladat");
            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Suly);
            }

            Gyumolcs legkonnyebbGyumolcs = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly < legkonnyebbGyumolcs.Suly)
                {
                    legkonnyebbGyumolcs = gy;
                }
            }

            Console.WriteLine($"Legkonnyebb gyumolcs: {legkonnyebbGyumolcs.Nev}, {legkonnyebbGyumolcs.Suly}");
            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából 
                Keresd meg a legolcsóbb gyumolcsot és írd ki a nevét és az árát
             */
            Console.WriteLine("\nHarmadik feladat");
            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"{gyumolcs.Nev} : {gyumolcs.Ar}");
            }

            Gyumolcs legolcsobbGyumolcs = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar < legolcsobbGyumolcs.Ar)
                {
                    legolcsobbGyumolcs = gy;
                }
            }

            Console.WriteLine($"Legolcsobb gyumolcs: {legolcsobbGyumolcs.Nev}, {legolcsobbGyumolcs.Ar}");

            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából
                Keresd meg a legdrágább gyumolcsot és írd ki a nevét és az árát
                Ha több gyümölcs is van, ami legdrágább, akkor írd ki mindegyik nevét + árát
             */
            Console.WriteLine("\nNegyedik feladat");

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"{gyumolcs.Nev} : {gyumolcs.Ar}");
            }

            int legmagasabbAr = gyumolcsok[0].Ar;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar > legmagasabbAr)
                {
                    legmagasabbAr = gy.Ar;
                }
            }
            Console.WriteLine("\nLegdragabb gyumolcs(ok):");

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar == legmagasabbAr)
                {
                    Console.WriteLine($"{gy.Nev} : {gy.Ar}");
                }
            }

            /*
                Írd ki minden gyümölcs nevét és súlyát a gyumolcsok listából
                Keresd meg a KÉT legkönyebb gyümölcsöt és írd ki a nveüket és súlyukat
             */
            Console.WriteLine("\nÖtödik feladat");

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"{gyumolcs.Nev} : {gyumolcs.Suly}");
            }

            Gyumolcs legkonnyebb = gyumolcsok[0];
            Gyumolcs masodikLegkonnyebb = gyumolcsok[1];

            if (masodikLegkonnyebb.Suly < legkonnyebb.Suly)
            {
                Gyumolcs temp = legkonnyebb;
                legkonnyebb = masodikLegkonnyebb;
                masodikLegkonnyebb = temp;
            }

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly < legkonnyebb.Suly)
                {
                    masodikLegkonnyebb = legkonnyebb;
                    legkonnyebb = gy;
                }
                else if (gy.Suly < masodikLegkonnyebb.Suly && gy.Suly > legkonnyebb.Suly)
                {
                    masodikLegkonnyebb = gy;
                }
            }

            Console.WriteLine("\nA két legkönnyebb gyümölcs:");
            Console.WriteLine($"{legkonnyebb.Nev} : {legkonnyebb.Suly}");
            Console.WriteLine($"{masodikLegkonnyebb.Nev} : {masodikLegkonnyebb.Suly}");
            #endregion

            #region Masodik feladat - átlag számítás

            /*
             * Írd ki a gyümölcsök átlag súlyát
             */
            Console.WriteLine("\nGyümölcsök átlag súlya:");

            double atlagSuly = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                atlagSuly += gy.Suly;
            }

            atlagSuly /= gyumolcsok.Count;

            Console.WriteLine($"Átlag súly: {atlagSuly}");

            /*
             * Írd ki a gyümölcsök átlag árát
             */
            Console.WriteLine("\nGyümölcsök átlag ára:");

            double atlagAr = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                atlagAr += gy.Ar;
            }

            atlagAr /= gyumolcsok.Count;

            Console.WriteLine($"Átlag ár: {atlagAr}");
            /*
             * Írd ki a piros gyümölcsök átlag árát
             */
            Console.WriteLine("\nPiros gyümölcsök átlag ára:");

            double pirosAtlagAr = 0;
            int pirosDb = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Szin == "piros")
                {
                    pirosAtlagAr += gy.Ar;
                    pirosDb++;
                }
            }

            if (pirosDb > 0)
            {
                pirosAtlagAr /= pirosDb;
                Console.WriteLine($"Piros gyümölcsök átlagára: {pirosAtlagAr}");
            }
            /*
             * Írd ki azon gyümölcsök átlag súlyát, amik 1.0 súly alatt vannak
             */
            Console.WriteLine("\n1.0 súly alatti gyümölcsök átlag súlya:");

            double atlagKisSuly = 0;
            int kisSulyDb = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly < 1.0)
                {
                    atlagKisSuly += gy.Suly;
                    kisSulyDb++;
                }
            }

            if (kisSulyDb > 0)
            {
                atlagKisSuly /= kisSulyDb;
                Console.WriteLine($"Átlag súly: {atlagKisSuly}");
            }
            #endregion

            #region Harmadik feladat - beépített metódusok

            /*
             * Hozz létre egy új gyümölcsöt
             * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
             * Helyezd be a listában az utolsó előtti helyre
             * Írd ki, mi van a 4-es indexű helyen a listában
             */
            Console.WriteLine("\nHarmadik feladat - 1.");

            Gyumolcs ujGyumolcs = new Gyumolcs("Mangó", 1.5, "sárga", 800);

            Console.WriteLine(gyumolcsok.Contains(ujGyumolcs));

            gyumolcsok.Insert(gyumolcsok.Count - 1, ujGyumolcs);

            Console.WriteLine(gyumolcsok[4]);
            /*
             * Hozz létre egy új gyümölcsöt
             * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
             * Helyezd be a listában az utolsó helyre
             * Írd ki, mi van a 0 indexű helyen a listában
             */
            Console.WriteLine("\nHarmadik feladat - 2.");

            Gyumolcs ujGyumolcs2 = new Gyumolcs("Kiwi", 0.8, "barna", 600);

            Console.WriteLine(gyumolcsok.Contains(ujGyumolcs2));

            gyumolcsok.Add(ujGyumolcs2);

            Console.WriteLine(gyumolcsok[0]);
            /*
             * Hozz létre 2 új gyümölcsöt, hozz létre egy új listát és helyezd bele a 2  gyümölcsöt.
             * Nézd meg mindkét listában, hogy benne van-e az 'alma' - az újban benne kell lennie, a régiben nem
             * Helyezd az új listát a régi végére
             * Írd ki, mi van a az utolsó és utolsó előtti indexű helyen a régi listában
             * 
             * Helyezd az új listát a régi listába megint, de most úgy, hogy a 2-es indexről kezdődve illeszd be
             */
            Console.WriteLine("\nHarmadik feladat - 3.");

            Gyumolcs ujGyumolcs3 = new Gyumolcs("Alma", 0.5, "piros", 500);
            Gyumolcs ujGyumolcs4 = new Gyumolcs("Banán", 0.7, "sárga", 700);

            List<Gyumolcs> ujLista = new List<Gyumolcs>();

            ujLista.Add(ujGyumolcs3);
            ujLista.Add(ujGyumolcs4);

            // Alma ellenőrzése mindkét listában
            Console.WriteLine(ujLista.Contains(ujGyumolcs3));
            Console.WriteLine(gyumolcsok.Contains(ujGyumolcs3));

            // Új lista hozzáadása a régi lista végéhez
            gyumolcsok.AddRange(ujLista);

            // Utolsó és utolsó előtti elem kiírása
            Console.WriteLine(gyumolcsok[gyumolcsok.Count - 1]);
            Console.WriteLine(gyumolcsok[gyumolcsok.Count - 2]);

            // Új lista beszúrása a 2-es indexű helytől
            gyumolcsok.InsertRange(2, ujLista);

            #endregion

            #region Negyedik feladat - dictionary kiírás

            Dictionary<string, Gyumolcs> kedvencGyumolcs = new Dictionary<string, Gyumolcs>()   
            {
                ["béla"] = alma,
                ["jános"] = korte,
                ["géza"] = narancs,
                ["ildi"] = alma
            };

            /*
                Írd ki a kedvenc gyümölcs szótárban lévő összes ember nevét és a kedvenc gyümölcsük nevét
                Írd ki, hogy 'jános'-nak mi a kedvenc gyümölcse (a nevét)
                Változtasd meg 'jános' kedvenc gyümölcsét szilva-ra
             */
            Console.WriteLine("\nElső feladat");

            foreach (KeyValuePair<string, Gyumolcs> kvp in kedvencGyumolcs)
            {
                string nev = kvp.Key;
                Gyumolcs kedvencGYumolcs = kvp.Value;

                Console.WriteLine($"{nev} kedvenc gyumolcse {kedvencGYumolcs.Nev}");
            }

            Gyumolcs janosGyumolcse = kedvencGyumolcs["jános"];
            Console.WriteLine($"János kedvenc gyümölcse: {janosGyumolcse.Nev}");

            kedvencGyumolcs["jános"] = szilva;
            Gyumolcs janosGyumolcse2 = kedvencGyumolcs["jános"];
            Console.WriteLine($"János kedvenc gyümölcse: {janosGyumolcse2.Nev}");
            /*
                Írd ki azoknak az embereknek a nevét, kedvenc gyümölcsének nevét és súlyát, akiknek a kedvenc gyümölcse 0.5 súly fölött van
                Írd ki, hogy mi 'géza a kedvenc gyümölcse (neve és súlya)
                Vedd fel 'ödön'-t a dictionary-be és legyen a kedvencs gyümölcse az alma
             */
            Console.WriteLine($"\nJános kedvenc gyümölcse: {kedvencGyumolcs["jános"].Nev}");

            /*
* Írd ki azon emberek nevét , kedvenc gyümölcsének nevét, színét és árát
* akik kedvenc gyümölcse 'piros' ÉS az ára 90 fölött van
*/
            
            


            /* !!!!! Az egészet egy for/foreach ciklussal oldd meg:
            * 
            * Azok az emberek, akiknek a kedvenc gyümölcse 'piros':
            *  - írd ki az ember nevét és a gyümölcs nevét és színét és súlyát
            * Azok az emberek, akinek a kedvenc gyümölcse 'zöld'
            *  - ha a gyümölcs súlya 0.5 alatt van: 
            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és súlyát
            *  - ha a gyümölcs súlya 0.5 felett van: 
            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és árát
            */
            #endregion

            #region Otodik feladat - dictionary számolás

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos súlya
             */

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos ára
             */

            /*
                Írd ki a 'zöld' gyümölcsök átlagos árát és súlyát
             */

            /*
                Írd ki, hogy a dictionary-ben lévő gyümölcsök közül melyik a 2 legnehezebb
             */


            #endregion

            #region Hatodik feladat - dictionary beépitett metódus
            #endregion

            #region Hetedik feladat - dictionary listával
            #endregion
        }
    }
}
