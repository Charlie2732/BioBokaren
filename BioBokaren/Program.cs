


namespace BioBokaren
{
    using System;

    class Program
    {
        const double STUDENT_DISCOUNT = 0.15; // 15% rabatt

        static void Main(string[] args)
        {
            int val;
            int valdFilm = -1;
            string valdTid = "";
            int antalBiljetter = 0;
            bool studentRabatt = false;
            string[] filmer = { "Goodfellas", "The Dark Knight", "The Matrix" };
            string[] visningstider = { "17:00", "19:00", "22:00" };
            double[] priser = { 120.0, 140.0, 125.0 };

            while (true)
            {
                visaMeny();
                val = getInt();
                if (val >= 5)
                {
                    Console.WriteLine("Programmet avslutas");
                    break;
                }

                switch (val)
                {
                    case 1:
                        listaFilmer(filmer, visningstider, priser);
                        break;

                    case 2: // Välj film, tid och biljetter
                        listaFilmer(filmer, visningstider, priser);

                        Console.WriteLine("Välj film (ange nummer): ");
                        valdFilm = getInt() - 1;

                        if (valdFilm < 0 || valdFilm >= filmer.Length)
                        {
                            Console.WriteLine("Ogiltigt filmval!");
                            break;
                        }

                        Console.WriteLine("Välj tid (ange nummer): ");
                        for (int i = 0; i < visningstider.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {visningstider[i]}");
                        }
                        int tidIndex = getInt() - 1;

                        if (tidIndex < 0 || tidIndex >= visningstider.Length)
                        {
                            Console.WriteLine("Ogiltig tid!");
                            break;
                        }

                        valdTid = visningstider[tidIndex];

                        Console.WriteLine("Ange antal biljetter: ");
                        antalBiljetter = getInt();

                        Console.WriteLine($"\nDu valde: {filmer[valdFilm]} kl {valdTid}, {antalBiljetter} biljetter.\n");
                        break;

                    case 3: // Studentrabatt
                        studentRabatt = !studentRabatt;
                        Console.WriteLine(studentRabatt
                            ? "Studentrabatt är AKTIVERAD."
                            : "Studentrabatt är AVSTÄNGD.");
                        break;

                    case 4: // Kvitto
                        if (valdFilm == -1 || antalBiljetter == 0)
                        {
                            Console.WriteLine("Du måste välja film, tid och biljetter först!");
                        }
                        else
                        {
                            double prisPerBiljett = priser[valdFilm];
                            double totalPris;

                            if (studentRabatt)
                                totalPris = räknapris(antalBiljetter, prisPerBiljett, STUDENT_DISCOUNT);
                            else
                                totalPris = räknapris(antalBiljetter, prisPerBiljett);

                            PrintReceipt(movie: filmer[valdFilm], time: valdTid, tickets: antalBiljetter, total: totalPris, isStudent: studentRabatt);
                        }
                        break;
                }
            }
        }

        private static double räknapris(int tickets, double basePrice)
        {
            return tickets * basePrice;
        }

        private static double räknapris(int tickets, double basePrice, double discountPercent)
        {
            return tickets * basePrice * (1 - discountPercent);
        }

        private static void listaFilmer(string[] filmer, string[] visningstider, double[] priser)
        {
            Console.WriteLine("\n--- FILMLISTA ---");
            for (int i = 0; i < filmer.Length; i++)
            {
                Console.WriteLine($"{i + 1} {filmer[i]} - Tid: {visningstider[i]} - Pris: {priser[i]} SEK");
            }
        }

        private static int getInt()
        {
            int helTal;
            while (!int.TryParse(Console.ReadLine(), out helTal))
            {
                Console.WriteLine("Du har inte angett ett heltal. Försök igen!");
            }
            return helTal;
        }

        private static void visaMeny()
        {
            Console.WriteLine("<--MENY-->");
            Console.WriteLine();
            Console.WriteLine("(1) Filmlista");
            Console.WriteLine("(2) Välj film, tid och biljetter");
            Console.WriteLine("(3) Lägg till / ta bort studentrabatt");
            Console.WriteLine("(4) Skriv ut kvitto");
            Console.WriteLine("(5) Avsluta");
        }

        private static void PrintReceipt(string movie, string time, int tickets, double total, bool isStudent)
        {
            Console.WriteLine("\n--- KVITTO ---");
            Console.WriteLine($"Film: {movie}");
            Console.WriteLine($"Tid: {time}");
            Console.WriteLine($"Antal biljetter: {tickets}");
            Console.WriteLine($"Studentrabatt: {(isStudent ? "Ja" : "Nej")}");
            Console.WriteLine($"Totalpris: {total} SEK\n");
        }
    }
}
