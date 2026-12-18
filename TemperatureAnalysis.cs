namespace GIK299_L2_Labbgrupp24
{
    // Klass som lagrar och analyserar temperaturer
    internal class TemperatureAnalysis
    {
        // Vi använder en array eftersom maj har 31 dagar
        // och antalet temperaturer är bestämt från början.
        // Heltal används för att enkelt hantera hela grader.
        private int[] temperatures;

        // Konstruktor
        public TemperatureAnalysis()
        {
            // Skapar en array med plats för 31 temperaturer
            temperatures = new int[31];

            // Vi använder Random för att skapa varierande
            // temperaturdata utan manuell inmatning.
            Random random = new Random();

            // Fyller arrayen med temperaturer mellan 5 och 25°C
            for (int i = 0; i < temperatures.Length; i++)
            {
                temperatures[i] = random.Next(5, 26);
            }
        }

        // User story 1 - Visar alla temperaturer
        public void ShowTemperatures()
        {
            for (int i = 0; i < temperatures.Length; i++)
            {
                Console.WriteLine((i + 1) + " maj: " + temperatures[i] + "°C");
            }
        }

        // User story 2 - Beräknar medeltemperaturen
        public double CalculateAverage()
        {
            // Variabel som lagrar summan
            int sum = 0;

            // Summerar alla temperaturer
            for (int i = 0; i < temperatures.Length; i++)
            {
                sum = sum + temperatures[i];
            }

            // Använder double för att få ett resultat med decimaler
            double average = (double)sum / temperatures.Length;

            // Returnerar resultatet
            return average;
        }

        // User story 3 - Hittar högsta temperaturen
        public int FindHighestTemperature()
        {
            // Börjar med den första temperaturen
            int highest = temperatures[0];

            // Går igenom resterande temperaturer
            for (int i = 1; i < temperatures.Length; i++)
            {
                // Kontrollerar om temperaturen är högre
                if (temperatures[i] > highest)
                {
                    highest = temperatures[i];
                }
            }

            // En extra loop används för att visa alla dagar
            // som delar den högsta temperaturen.
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] == highest)
                {
                    Console.WriteLine((i + 1) + " maj: " + temperatures[i] + "°C");
                }
            }

            // Returnerar högsta temperaturen
            return highest;
        }

        // User story 4 - Hittar lägsta temperaturen
        public int FindLowestTemperature()
        {
            // Börjar med den första temperaturen
            int lowest = temperatures[0];

            // Går igenom resterande temperaturer
            for (int i = 1; i < temperatures.Length; i++)
            {
                // Kontrollerar om temperaturen är lägre
                if (temperatures[i] < lowest)
                {
                    lowest = temperatures[i];
                }
            }

            // En extra loop används för att visa alla dagar
            // som delar den lägsta temperaturen.
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] == lowest)
                {
                    Console.WriteLine((i + 1) + " maj: " + temperatures[i] + "°C");
                }
            }

            // Returnerar lägsta temperaturen
            return lowest;
        }

        // User story 5 - Beräknar medianen
        public int CalculateMedian()
        {
            // Vi kopierar arrayen för att inte ändra
            // ordningen på temperaturerna i originalarrayen.
            int[] sortedTemperatures = new int[temperatures.Length];

            // Kopierar alla temperaturer till den nya arrayen
            for (int i = 0; i < temperatures.Length; i++)
            {
                sortedTemperatures[i] = temperatures[i];
            }

            // Sorterar den kopierade arrayen
            Array.Sort(sortedTemperatures);

            // Maj har 31 dagar, vilket är ett udda antal.
            // Därför är medianen värdet på mittenplatsen.
            int middle = sortedTemperatures.Length / 2;

            // Returnerar medianen
            return sortedTemperatures[middle];
        }

        // User story 6 - Sorterar temperaturerna
        public void SortTemperatures(bool ascending)
        {
            // Vi kopierar arrayen för att behålla kopplingen
            // mellan datum och temperatur i originalarrayen.
            int[] sortedTemperatures = new int[temperatures.Length];

            for (int i = 0; i < temperatures.Length; i++)
            {
                sortedTemperatures[i] = temperatures[i];
            }

            // Sorterar från lägst till högst
            Array.Sort(sortedTemperatures);

            // Vänder ordningen om användaren väljer fallande sortering
            if (ascending == false)
            {
                Array.Reverse(sortedTemperatures);
            }

            // Skriver ut sorterade temperaturer
            for (int i = 0; i < sortedTemperatures.Length; i++)
            {
                Console.WriteLine(sortedTemperatures[i] + "°C");
            }
        }

        // User story 7 - Filtrerar temperaturerna
        public void FilterTemperatures(int limit)
        {
            // Visar endast dagar med temperatur över gränsvärdet
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] > limit)
                {
                    Console.WriteLine((i + 1) + " maj: " + temperatures[i] + "°C");
                }
            }
        }

        // User story 8 - Visar temperaturen för vald dag
        public void ShowSelectedDay(int day)
        {
            // Kontrollerar att dagen är giltig
            if (day < 1 || day > temperatures.Length)
            {
                Console.WriteLine("Ogiltig dag!");
                return;
            }

            // Arrayens index börjar på 0 medan dagarna börjar på 1
            Console.WriteLine(day + " maj: " + temperatures[day - 1] + "°C");

            // Visar föregående dag om den finns
            if (day > 1)
            {
                Console.WriteLine("Föregående dag: " + temperatures[day - 2] + "°C");
            }
            else
            {
                Console.WriteLine("Ingen föregående dag i maj.");
            }

            // Visar nästa dag om den finns
            if (day < temperatures.Length)
            {
                Console.WriteLine("Nästa dag: " + temperatures[day] + "°C");
            }
            else
            {
                Console.WriteLine("Ingen nästa dag i maj.");
            }
        }

        // User story 9 - Visar vanligaste temperaturerna
        public void ShowMostCommonTemperatures()
        {
            int maxCount = 0;

            // Vi använder en extra array för att lagra
            // hur många gånger varje temperatur förekommer.
            int[] counts = new int[temperatures.Length];

            // Räknar hur ofta varje temperatur förekommer
            for (int i = 0; i < temperatures.Length; i++)
            {
                for (int j = 0; j < temperatures.Length; j++)
                {
                    if (temperatures[i] == temperatures[j])
                    {
                        counts[i]++;
                    }
                }

                // Sparar högsta antalet förekomster
                if (counts[i] > maxCount)
                {
                    maxCount = counts[i];
                }
            }

            // Kontrollerar om alla temperaturer är unika
            if (maxCount == 1)
            {
                Console.WriteLine("Alla temperaturer är unika.");
                return;
            }

            Console.WriteLine("Vanligaste temperaturer:");

            // Visar alla temperaturer som delar förstaplatsen
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (counts[i] == maxCount)
                {
                    Console.WriteLine(temperatures[i] + "°C");

                    // Nollställer förekomster av samma temperatur
                    // för att undvika dubbla utskrifter.
                    for (int j = i + 1; j < temperatures.Length; j++)
                    {
                        if (temperatures[i] == temperatures[j])
                        {
                            counts[j] = 0;
                        }
                    }
                }
            }
        }
    }
}