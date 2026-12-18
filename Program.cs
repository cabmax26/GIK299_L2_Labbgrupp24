namespace GIK299_L2_Labbgrupp24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar ett objekt av klassen TemperatureAnalysis
            TemperatureAnalysis analysis = new TemperatureAnalysis();

            // Bestämmer om programmet ska fortsätta
            bool running = true;

            // Vi använder en while-loop för att användaren
            // ska kunna göra flera analyser utan att starta om programmet.
            while (running)
            {
                Console.WriteLine("\n=== Disas temperaturanalys ===");
                Console.WriteLine("1. Visa alla temperaturer");
                Console.WriteLine("2. Visa medeltemperatur");
                Console.WriteLine("3. Visa högsta temperatur");
                Console.WriteLine("4. Visa lägsta temperatur");
                Console.WriteLine("5. Visa median");
                Console.WriteLine("6. Sortera temperaturer");
                Console.WriteLine("7. Filtrera temperaturer");
                Console.WriteLine("8. Visa vald dag");
                Console.WriteLine("9. Visa vanligaste temperaturer");
                Console.WriteLine("0. Avsluta");

                // Läser in användarens menyval
                Console.Write("\nVälj ett alternativ: ");
                string? choice = Console.ReadLine();

                // Vi använder switch för att tydligt skilja
                // de olika menyvalen och funktionerna åt.
                switch (choice)
                {
                    // User story 1 - Visa alla temperaturer
                    case "1":
                        analysis.ShowTemperatures();
                        break;

                    // User story 2 - Medeltemperatur
                    case "2":
                        double average = analysis.CalculateAverage();
                        Console.WriteLine("Medeltemperatur: " + average.ToString("F2") + "°C");
                        break;

                    // User story 3 - Högsta temperatur
                    case "3":
                        int highest = analysis.FindHighestTemperature();
                        Console.WriteLine("Högsta temperatur: " + highest + "°C");
                        break;

                    // User story 4 - Lägsta temperatur
                    case "4":
                        int lowest = analysis.FindLowestTemperature();
                        Console.WriteLine("Lägsta temperatur: " + lowest + "°C");
                        break;

                    // User story 5 - Median
                    case "5":
                        int median = analysis.CalculateMedian();
                        Console.WriteLine("Median: " + median + "°C");
                        break;

                    // User story 6 - Sortering
                    case "6":
                        Console.WriteLine("1. Stigande sortering");
                        Console.WriteLine("2. Fallande sortering");
                        Console.Write("Välj sortering: ");

                        string? sortChoice = Console.ReadLine();

                        // Användaren väljer sorteringsordning
                        if (sortChoice == "1")
                        {
                            analysis.SortTemperatures(true);
                        }
                        else if (sortChoice == "2")
                        {
                            analysis.SortTemperatures(false);
                        }
                        else
                        {
                            Console.WriteLine("Ogiltigt val!");
                        }
                        break;

                    // User story 7 - Filtrering
                    case "7":
                        Console.Write("Ange temperaturgräns i °C: ");

                        // TryParse används för att undvika fel
                        // om användaren skriver något annat än ett heltal.
                        if (int.TryParse(Console.ReadLine(), out int limit))
                        {
                            analysis.FilterTemperatures(limit);
                        }
                        else
                        {
                            Console.WriteLine("Ange ett giltigt heltal!");
                        }
                        break;

                    // User story 8 - Vald dag
                    case "8":
                        int day;

                        Console.Write("Ange dag (1-31): ");

                        // Upprepar frågan tills användaren
                        // anger en giltig dag mellan 1 och 31.
                        while (!int.TryParse(Console.ReadLine(), out day)
                               || day < 1 || day > 31)
                        {
                            Console.WriteLine("Ogiltig dag!");
                            Console.Write("Ange en ny dag (1-31): ");
                        }

                        analysis.ShowSelectedDay(day);
                        break;

                    // User story 9 - Vanligaste temperaturer
                    case "9":
                        analysis.ShowMostCommonTemperatures();
                        break;

                    // Avslutar programmet genom att stoppa while-loopen
                    case "0":
                        running = false;
                        Console.WriteLine("Programmet avslutas.");
                        break;

                    // Hanterar felaktiga menyval
                    default:
                        Console.WriteLine("Ogiltigt menyval!");
                        break;
                }
            }
        }
    }
}