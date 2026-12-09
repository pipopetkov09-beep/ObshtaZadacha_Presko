using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObshtaZadacha_Presko
{
    internal class Caravan
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int MinGuests { get; set; }
        public int MaxGuests { get; set; }
        public bool IsAvailable { get; set; }

        
        public Caravan(int id, string model, int minGuests,
                       int maxGuests, bool isAvailable)
        {
            Id = id;
            Model = model;
            MinGuests = minGuests;
            MaxGuests = maxGuests;
            IsAvailable = isAvailable;
        }

        
        public void PrintInfo()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Min guests: {MinGuests}");
            Console.WriteLine($"Max guests: {MaxGuests}");
            Console.WriteLine($"Available: {IsAvailable}");
            Console.WriteLine("----------------------------");
        }

     
        public bool CanAccommodate(int guests)
        {
            return guests >= MinGuests && guests <= MaxGuests;
        }

        
        public bool Reserve()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                return true;
            }

            return false;
        }

        
        public void Release()
        {
            IsAvailable = true;
        }


        public static bool IsValidGuestsRange(int min, int max)
        {
            return min > 0 && max >= min;
        }


        public bool ChangeGuestsRange(int newMin, int newMax)
        {
            if (IsValidGuestsRange(newMin, newMax))
            {
                MinGuests = newMin;
                MaxGuests = newMax;
                return true;
            }

            return false;
        }
    }
}
