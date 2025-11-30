// реалізація першого пункту дз6

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

public class PublishingHouse
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Adress { get; set; }
}

public class Book
{
    public int PublishingHouseId { get; set; }
    public string? Title { get; set; }
    public PublishingHouse? PublishingHouse { get; set; }
}

class Program
{
    static void Main()
    {
        // Додаємо підтримку української мови в консолі
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string jsonContent = @"[
          {
            ""PublishingHouseId"": 2,
            ""Title"": ""Підручник. Алгебра 8"",
            ""PublishingHouse"": {
              ""Id"": 2,
              ""Name"": ""ГІМНАЗІЯ"",
              ""Adress"": ""Адреса 2""
            }
          },
          {
            ""PublishingHouseId"": 1,
            ""Title"": ""Щоденник нейрохірурга"",
            ""PublishingHouse"": {
              ""Id"": 1,
              ""Name"": ""Видавництво старого лева"",
              ""Adress"": ""Адреса 1""
            }
          },
          {
            ""PublishingHouseId"": 2,
            ""Title"": ""Посібник. Алгебра 9"",
            ""PublishingHouse"": {
              ""Id"": 2,
              ""Name"": ""ГІМНАЗІЯ"",
              ""Adress"": ""Адреса 2""
            }
          }
        ]";

        var books = JsonSerializer.Deserialize<List<Book>>(jsonContent);

        if (books != null)
        {
            foreach (var book in books)
            {
                Console.WriteLine($"Книга: {book.Title}, Видавництво: {book.PublishingHouse?.Name}");
            }
        }
    }
}