using System;
using System.IO;
using Newtonsoft.Json;

namespace laba_3._1
{
    internal class Flight
    {
        [JsonProperty]
        private readonly string code;

        [JsonProperty]
        private string destination;

        [JsonProperty]
        private int availableSeats;

        private static int totalFlights = 0;

        [JsonConstructor]
        public Flight(string code, string destination, int seats)
        {
            this.code = code;
            this.destination = destination;
            this.availableSeats = seats;
            totalFlights++;
        }

        public Flight(string code, string destination) : this(code, destination, 0)
        {
        }

        public int AvailableSeats
        {
            get { return availableSeats; }
        }

        public bool BookSeat()
        {
            if (availableSeats > 0)
            {
                availableSeats--;
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsFull()
        {
            if (availableSeats == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static int GetTotalFlights()
        {
            return totalFlights;
        }

        public override string ToString()
        {
            return $"Рейс {code}: {destination}, вільних місць: {availableSeats}";
        }

        public void SaveToJson(string filePath)
        {
            string jsonString = JsonConvert.SerializeObject(this);
            File.WriteAllText(filePath, jsonString);
        }

        public static Flight LoadFromJson(string filePath)
        {
            string jsonString = File.ReadAllText(filePath);
            Flight flight = JsonConvert.DeserializeObject<Flight>(jsonString);
            return flight;
        }
    }
}