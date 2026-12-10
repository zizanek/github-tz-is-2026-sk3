using System.Diagnostics; 

string again = "a";
Console.Clear();
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání malého "a" tak i velkého "A"
while(again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("****************************************");
    Console.WriteLine("**** Generátor pseudonáhodných čísel ***");
    Console.WriteLine("****************************************");
    Console.WriteLine("************ Tomáš Žižka ***************");
    Console.WriteLine("****************************************");
    Console.WriteLine("****************************************");
    Console.WriteLine();

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných čísel (kladné celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n<=0 )
    {
        Console.Write("Nezadali jste celé kladné celé číslo! Zadejte počet čísel znovu: ");
    }

    // Vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu: ");
    }

    // Vstup pro horní mez
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě pro dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu: ");
    }

  
    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==================================");
    // Výpis zadaných hodnot do jednoho řádku
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("==================================");
    Console.WriteLine();    



    // Začátek konkrétního algoritmu

    // Deklarace pole a jeho alokace v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50); // Pevný seed pro testovací účely (vždy stejná čísla)

    Console.WriteLine("Generovaná čísla: ");
    for(int i = 0; i < myRandNumbs.Length; i++ )
    {
        // Generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }
    
    
    // Řazení pomocí algoritmu bubble sort

    // Proměnné pro analýzu algoritmu
    long numberCompare = 0;
    long numberChange = 0;

    // Stopky
    Stopwatch myStopwatch = new Stopwatch();
    myStopwatch.Start();

    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Začátek řazení...");
    Console.WriteLine();
    // Vnější cyklus: určuje počet průchodů polem (pro n prvků stačí n-1 průchodů)
    for(int i = 0; i < n - 1; i++)
    {
        // Vnitřní cyklus: porovnává sousední prvky a nejmenší/největší prvek probublává na konec
        // Neprocházíme již seřazené prvky "-i"
        for(int j = 0; j < n - 1 - i; j++)
        {
            numberCompare++; // Započítámě každé porovnání dvou prvků

            if(myRandNumbs[j] > myRandNumbs[j+1])
            {
                // Prohození hodnot pomocí pomocné proměnné (tzv. trojúhelníková výměna)
                int tmp = myRandNumbs[j+1];
                myRandNumbs[j+1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;

                numberChange++; // Započítáme provedenou výměnu
            }
        }
    }  

    myStopwatch.Stop();

    Console.WriteLine();
    Console.WriteLine("Konec řazení...");
    Console.WriteLine();

    // Výpíšeme seřazené pole
    Console.WriteLine();
    Console.WriteLine("======================");
    Console.WriteLine("Seřazená čísla:");
    for(int i = 0; i < myRandNumbs.Length; i++ )
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("======================");
    Console.WriteLine();

    // Výpis výsledků analýzy algoritmu Bubble sort
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("======================");
    Console.WriteLine("Analýza algoritmu Bubble sort:");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");
    Console.WriteLine($"Čas potřebný na seřazení: {myStopwatch.Elapsed}");

    Console.WriteLine("======================");
    Console.WriteLine();

    // Konec konkrétního algoritmu
    




    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}





