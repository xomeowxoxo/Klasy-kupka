// See https://aka.ms/new-console-template for more information
using Szkola_obiektowo_3P_gr2;
using Szkola_Programista3P_Kupka;

Console.WriteLine("Hello, World!");

//Osoba osoba = new Osoba(); // tworzymy nowy obiekt - wywołujemy konstruktor
//osoba.imie = "Genowefa"; // publiczne więc można zmieniac

//Console.WriteLine("imię osoba");
//Console.WriteLine(osoba.imie);
Console.WriteLine("liczba uczniów " + Uczen.liczbaUczniow);
//odwołanie do pola statycznego liczba uczniów
//nazwa_klasy.nazwa pola
Uczen uczen1 = new Uczen();
Console.WriteLine(uczen1);//wywołuje się ToString z klasy Uczen
Console.WriteLine("liczba uczniów " + Uczen.liczbaUczniow);
Uczen uczen2 = new Uczen(7);
Console.WriteLine(uczen2);
Console.WriteLine("liczba uczniów " + Uczen.liczbaUczniow);
Uczen uczen3 = new Uczen("Jaś", 13);
Console.WriteLine(uczen3);
Console.WriteLine("liczba uczniów " + Uczen.liczbaUczniow);
Nauczyciel nauczyciel = new Nauczyciel("Anna", 60, "wf");
Console.WriteLine(nauczyciel);
Zespol klasa3P = new Zespol(3,'P', nauczyciel);
Console.WriteLine(klasa3P);
klasa3P.dodajUczniaDoKlasyJezeliNieIstnieje(uczen1);   
klasa3P.dodajUczniaDoKlasyJezeliNieIstnieje(uczen2);   
klasa3P.dodajUczniaDoKlasyJezeliNieIstnieje(uczen3);   
Console.WriteLine("info o klasie po dodaniu uczniów");
klasa3P.wypiszInfoOKlasie();
