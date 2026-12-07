using System;
using System.Collections.Generic;
using System.Text;
using Szkola_obiektowo_3P_gr2;

namespace Szkola_Programista3P_Kupka
{
    public class Zespol
    {
        private int poziom;
        private char zawod; //"P programista, I informatyk, E elektronik"
        private string nazwa;
        private List<Uczen> uczniowie;
        private Nauczyciel nauczyciel;

        public Zespol(int poziom,char zawod, Nauczyciel nauczyciel)
        {
            this.poziom = poziom;
            this.zawod = zawod;
            this.nauczyciel = nauczyciel;
            nazwa = poziom.ToString() + zawod;
            uczniowie = new List<Uczen>();
        }
        /*
         * 
         */
        public void dodajUczniaDoKlasyJezeliNieIstnieje(Uczen uczen)
        {
            if (uczniowie.Contains(uczen)){
                Console.WriteLine("ten uczeń jest juz w klasie");
            }
            else
            {
                uczniowie.Add(uczen);
            }
        }
        public void wypiszInfoOKlasie()
        {
            Console.WriteLine("Klasa: " + nazwa);
            Console.WriteLine("wychowawca: " + nauczyciel);
            Console.WriteLine("uczniowie: ");
            foreach(Uczen uczen in uczniowie)
            {
                Console.WriteLine("-"+uczen.ToString());
            }

        }

        public void usunUczniaZKlasy(Uczen uczen)
        {

        }

    }
}
