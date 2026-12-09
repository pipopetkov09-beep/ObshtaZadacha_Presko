// See https://aka.ms/new-console-template for more information
using ObshtaZadacha_Presko;
using System;
using System.Collections.Generic;

class Program
{
    
    static Caravan? FindById(List<Caravan> caravans, int id)
    {
        foreach (Caravan caravan in caravans)
        {
            if (caravan.Id == id)
            {
                return caravan;
            }
        }

        return null;
    }

    
    static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
    {
        List<Caravan> availableCaravans = new List<Caravan>();

        foreach (Caravan caravan in caravans)
        {
            if (caravan.IsAvailable)
            {
                availableCaravans.Add(caravan);
            }
        }

        return availableCaravans;
    }

   
    static List<Caravan> SearchByModel(
        List<Caravan> caravans, string searchedText)
    {
        List<Caravan> result = new List<Caravan>();

        if (string.IsNullOrWhiteSpace(searchedText))
        {
            return result;
        }

        foreach (Caravan caravan in caravans)
        {
            if (caravan.Model.Contains(
                searchedText, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(caravan);
            }
        }

        return result;
    }

    
    static void PrintCaravans(List<Caravan> caravans)
    {
        if (caravans.Count == 0)
        {
            Console.WriteLine("Няма намерени каравани.");
            return;
        }

        foreach (Caravan caravan in caravans)
        {
            caravan.PrintInfo();
        }
    }

    
    static void RunProgram(List<Caravan> caravans)
    {
        Console.WriteLine("\n===== ТЪРСЕНЕ НА КАРАВАНА =====");

        Console.Write("Въведи Id на каравана: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Невалиден формат!");
            return;
        }

        if (id <= 0)
        {
            Console.WriteLine("Id трябва да е положително число!");
            return;
        }

        
        Caravan? found = FindById(caravans, id);

        if (found == null)
        {
            Console.WriteLine("Няма каравана с такова Id.");
            return;
        }

        Console.WriteLine("\nНамерена каравана:");
        found.PrintInfo();

      
        Console.Write("\nВъведи брой гости: ");
        string? guestsInput = Console.ReadLine();

        if (!int.TryParse(guestsInput, out int guests))
        {
            Console.WriteLine("Невалиден формат!");
            return;
        }

        if (guests <= 0)
        {
            Console.WriteLine("Броят гости трябва да е положителен!");
            return;
        }

     
        if (!found.CanAccommodate(guests))
        {
            Console.WriteLine("Караваната не е подходяща за този брой гости.");
            return;
        }

        Console.WriteLine("Караваната е подходяща!");

        
        bool reserved = found.Reserve();

        if (reserved)
        {
            Console.WriteLine("Караваната е успешно резервирана!");
            Console.WriteLine("Резултат от Reserve(): " + reserved);
        }
        else
        {
            Console.WriteLine("Караваната вече е резервирана!");
            Console.WriteLine("Резултат от Reserve(): " + reserved);
        }

        Console.WriteLine("\n===== НОВО СЪСТОЯНИЕ =====");

        found.PrintInfo();

        Console.WriteLine("\n===== СВОБОДНИ КАРАВАНИ =====");

        List<Caravan> availableCaravans =
            GetAvailableCaravans(caravans);

        Console.WriteLine("Брой свободни каравани: " +
                          availableCaravans.Count);

        PrintCaravans(availableCaravans);
    }

    static void Main(string[] args)
    {
      

        Caravan caravan1 = new Caravan(
            1, "Family", 2, 5, true);

        Caravan caravan2 = new Caravan(
            2, "Mini", 1, 2, true);

        Caravan caravan3 = new Caravan(
            3, "Adventure", 2, 4, true);

        
        List<Caravan> caravans = new List<Caravan>();

        caravans.Add(caravan1);
        caravans.Add(caravan2);
        caravans.Add(caravan3);

        
        Console.WriteLine("===== ВСИЧКИ КАРАВАНИ =====");

        caravan1.PrintInfo();
        caravan2.PrintInfo();

      
        caravan3.PrintInfo();

     
        Console.WriteLine("\n===== ПРОВЕРКА НА ГОСТИ =====");

        Console.WriteLine("Family, 2 гости: " +
            caravan1.CanAccommodate(2));

        Console.WriteLine("Family, 5 гости: " +
            caravan1.CanAccommodate(5));

        Console.WriteLine("Family, 1 гост: " +
            caravan1.CanAccommodate(1));

        Console.WriteLine("Mini, 3 гости: " +
            caravan2.CanAccommodate(3));

        
        Console.WriteLine("\n===== РЕЗЕРВИРАНЕ =====");

        bool firstReservation = caravan1.Reserve();

        Console.WriteLine("Първа резервация: " +
                          firstReservation);

        bool secondReservation = caravan1.Reserve();

        Console.WriteLine("Втора резервация: " +
                          secondReservation);

        Console.WriteLine("\nСъстояние на caravan1:");
        caravan1.PrintInfo();

        Console.WriteLine("\nСъстояние на caravan2:");
        caravan2.PrintInfo();

        
        caravan1.Release();

        Console.WriteLine("\nСлед Release():");
        caravan1.PrintInfo();

        
        Console.WriteLine("\n===== FIND BY ID =====");

        Caravan? found = FindById(caravans, 1);

        if (found == null)
        {
            Console.WriteLine("Няма каравана с такова Id.");
        }
        else
        {
            Console.WriteLine("Намерена каравана:");
            found.PrintInfo();

            bool reservation = found.Reserve();

            Console.WriteLine("Reserve(): " + reservation);

            found.PrintInfo();

          
            found.Release();
        }

        
        Caravan? missing = FindById(caravans, 99);

        if (missing == null)
        {
            Console.WriteLine("Няма каравана с такова Id.");
        }

        
        Console.WriteLine("\n===== TRY PARSE =====");

        Console.Write("Въведи Id: ");
        string? testInput = Console.ReadLine();

        if (!int.TryParse(testInput, out int testId))
        {
            Console.WriteLine("Невалиден формат!");
        }
        else if (testId <= 0)
        {
            Console.WriteLine("Id трябва да е положително число!");
        }
        else
        {
            Caravan? testCaravan = FindById(caravans, testId);

            if (testCaravan == null)
            {
                Console.WriteLine("Няма каравана с такова Id.");
            }
            else
            {
                Console.WriteLine("Намерена каравана:");
                testCaravan.PrintInfo();
            }
        }

        
        Console.WriteLine("\n===== СВОБОДНИ КАРАВАНИ =====");

        List<Caravan> available =
            GetAvailableCaravans(caravans);

        Console.WriteLine("Брой свободни каравани: " +
                          available.Count);

        PrintCaravans(available);

     
        Console.WriteLine("\n===== ПРОВЕРКА НА ДИАПАЗОН =====");

        Console.WriteLine(
            Caravan.IsValidGuestsRange(2, 5));

        Console.WriteLine(
            Caravan.IsValidGuestsRange(5, 2));

        Console.WriteLine(
            Caravan.IsValidGuestsRange(0, 5));

        
        Console.WriteLine("\n===== CHANGE GUESTS RANGE =====");

        bool changed = caravan1.ChangeGuestsRange(3, 6);

        Console.WriteLine("Промяната успешна: " + changed);

        caravan1.PrintInfo();

        
        bool invalidChange = caravan1.ChangeGuestsRange(6, 3);

        Console.WriteLine("Невалидна промяна: " + invalidChange);

        caravan1.PrintInfo();

       
        Console.WriteLine("\n===== SEARCH BY MODEL =====");

        List<Caravan> searchResult =
            SearchByModel(caravans, "Family");

        PrintCaravans(searchResult);

        Console.WriteLine("\nТърсене на Mini:");

        searchResult = SearchByModel(caravans, "Mini");

        PrintCaravans(searchResult);

        Console.WriteLine("\nТърсене на Sport:");

        searchResult = SearchByModel(caravans, "Sport");

        PrintCaravans(searchResult);

       
        Console.WriteLine("\n\n===== ФИНАЛЕН СЦЕНАРИЙ =====");

        PrintCaravans(caravans);

        RunProgram(caravans);

        Console.WriteLine("\nПрограмата приключи.");
    }
}
