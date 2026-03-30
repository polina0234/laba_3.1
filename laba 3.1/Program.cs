using System;
using System.IO;
using Newtonsoft.Json;

namespace laba_3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Flight flight1 = new Flight("AA123", "New York", 3);
            Console.WriteLine("Рейс створено!");
            Console.WriteLine(flight1);
            Console.WriteLine();

            Flight flight2 = new Flight("BA456", "Hong kong");
            Console.WriteLine("Рейс 2 створено!");
            Console.WriteLine(flight2);
            Console.WriteLine();

            Flight flight3 = new Flight("CA789", "Tokyo", 1);
            Console.WriteLine("Рейс 3 створено!");
            Console.WriteLine(flight3);
            Console.WriteLine();

            Console.WriteLine("Загальна кількість створених рейсів:");
            Console.WriteLine(Flight.GetTotalFlights());
            Console.WriteLine();

            Console.WriteLine("========= Тестуємо бронювання =========");
            Console.WriteLine();

            Console.WriteLine("Тест бронювання на рейсі до Нью-Йорку:");
            bool bookingResult1 = flight1.BookSeat();
            Console.WriteLine($"Спроба 1: {(bookingResult1 ? "Заброньовано" : "Немає місць")}");
            Console.WriteLine($"Залишилось місць на рейсі до Нью-Йорку: {flight1.AvailableSeats}");
            Console.WriteLine($"Рейс заповнений? {flight1.IsFull()}");
            Console.WriteLine();

            Console.WriteLine("Тест бронювання на рейсі до Нью-Йорку:");
            bool bookingResult2 = flight1.BookSeat();
            Console.WriteLine($"Спроба 2: {(bookingResult2 ? "Заброньовано" : "Немає місць")}");
            Console.WriteLine($"Залишилось місць на рейсі до Нью-Йорку: {flight1.AvailableSeats}");
            Console.WriteLine($"Рейс заповнений? {flight1.IsFull()}");
            Console.WriteLine();

            Console.WriteLine("Тест бронювання на рейсі до Нью-Йорку:");
            bool bookingResult3 = flight1.BookSeat();
            Console.WriteLine($"Спроба 3: {(bookingResult3 ? "Заброньовано" : "Немає місць")}");
            Console.WriteLine($"Залишилось місць на рейсі до Нью-Йорку: {flight1.AvailableSeats}");
            Console.WriteLine($"Рейс заповнений? {flight1.IsFull()}");
            Console.WriteLine();

            Console.WriteLine("Тест бронювання на рейсі до Нью-Йорку:");
            bool bookingResult4 = flight1.BookSeat();
            Console.WriteLine($"Спроба 4: {(bookingResult4 ? "Заброньовано" : "Немає місць")}");
            Console.WriteLine($"Залишилось місць на рейсі до Нью-Йорку: {flight1.AvailableSeats}");
            Console.WriteLine($"Рейс заповнений? {flight1.IsFull()}");
            Console.WriteLine();

            Console.WriteLine("Тест бронювання на рейсі до Токіо:");
            bool bookingResult5 = flight3.BookSeat();
            Console.WriteLine($"Спроба 1: {(bookingResult5 ? "Заброньовано" : "Немає місць")}");
            Console.WriteLine($"Залишилось місць на рейсі до Токіо: {flight3.AvailableSeats}");
            Console.WriteLine($"Рейс заповнений? {flight3.IsFull()}");
            Console.WriteLine();

            Console.WriteLine("Тест бронювання на рейсі до Токіо:");
            bool bookingResult6 = flight3.BookSeat();
            Console.WriteLine($"Спроба 1: {(bookingResult6 ? "Заброньовано" : "Немає місць")}");
            Console.WriteLine($"Залишилось місць на рейсі до Токіо: {flight3.AvailableSeats}");
            Console.WriteLine($"Рейс заповнений? {flight3.IsFull()}");
            Console.WriteLine();

            Console.WriteLine("Тест бронювання на рейсі до Гонконгу:");
            bool bookingResult7 = flight2.BookSeat();
            Console.WriteLine($"Спроба 1: {(bookingResult7 ? "Заброньовано" : "Немає місць")}");
            Console.WriteLine($"Залишилось місць на рейсі до Гонконгу: {flight2.AvailableSeats}");
            Console.WriteLine($"Рейс заповнений? {flight2.IsFull()}");
            Console.WriteLine();

            Console.WriteLine("Інформація про всі рейси:");
            Console.WriteLine(flight1);
            Console.WriteLine(flight2);
            Console.WriteLine(flight3);
            Console.WriteLine();
            Console.WriteLine("========= Тестування завершено =========");
            Console.WriteLine();

            Console.WriteLine("Зберігаємо рейс до Нью-Йорку у файл JSON...");
            flight1.SaveToJson("flight1.json");
            Console.WriteLine("Рейс збережено у файл flight1.json");
            Console.WriteLine();

            Console.WriteLine("Завантажуємо рейс з файлу JSON...");
            Flight loadedFlight = Flight.LoadFromJson("flight1.json");
            Console.WriteLine("Рейс завантажено з файлу:");
            Console.WriteLine(loadedFlight);
        }
    }
}    