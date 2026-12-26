using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced
{
    /*
     *  Serializacja - zamiana obiektu na tekst (JSON), deserializacja - odwrotnie.
     *  System.Text.Json jest wbudowany w .NET. Drugą popularną biblioteką jest Newtonsoft.Json.
     *  Domyślnie zapisywane są tylko publiczne właściwości, a przy odczycie liczy się wielkość liter.
     */
    public class LearningJson : IDemo
    {
        // Opcje warto utworzyć raz - przechowują pamięć podręczną informacji o typach.
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new JsonStringEnumConverter() } // enum jako tekst zamiast liczby
        };

        public void Demo()
        {
            DoSerializeExample();
            DoDeserializeExample();
            DoInvalidJsonExample();
            DoDocumentExample();
            DoCustomConverterExample();
        }

        private void DoSerializeExample()
        {
            Product product = new()
            {
                Name = "Book",
                Price = 19.99m,
                Category = Category.Education,
                InternalCode = "secret",
                Tags = new List<string> { "new" }
            };

            Console.WriteLine(JsonSerializer.Serialize(product));
            Console.WriteLine(JsonSerializer.Serialize(product, _options));
            Console.WriteLine(JsonSerializer.Serialize(new { Id = 1 }, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void DoDeserializeExample()
        {
            const string json = @"{ ""name"": ""Pen"", ""unit_price"": 2.5, ""category"": ""Office"", ""unknown"": true }";
            Product product = JsonSerializer.Deserialize<Product>(json, _options);

            // Nieznane pola są pomijane, a brakujące zostają z wartością domyślną.
            Console.WriteLine($"{product.Name}, {product.Category}, price set: {product.Price == 2.5m}, tags null: {product.Tags is null}");
        }

        private void DoInvalidJsonExample()
        {
            try
            {
                JsonSerializer.Deserialize<Product>("{ invalid }");
            }
            catch (JsonException e)
            {
                Console.WriteLine($"{e.GetType().Name}, line: {e.LineNumber}");
            }
        }

        private void DoDocumentExample()
        {
            // Odczyt kilku pól bez tworzenia klas.
            using JsonDocument document = JsonDocument.Parse(@"{ ""user"": { ""name"": ""John"" }, ""numbers"": [1, 2, 3] }");
            JsonElement root = document.RootElement;
            string name = root.GetProperty("user").GetProperty("name").GetString();
            int sum = root.GetProperty("numbers").EnumerateArray().Sum(number => number.GetInt32());
            Console.WriteLine($"{name}, {sum}, has email: {root.TryGetProperty("email", out _)}");
        }

        private void DoCustomConverterExample()
        {
            JsonSerializerOptions options = new() { Converters = { new YesNoConverter() } };
            string json = JsonSerializer.Serialize(true, options);
            Console.WriteLine($"{json}, {JsonSerializer.Deserialize<bool>(json, options)}");
        }

        private class YesNoConverter : JsonConverter<bool>
        {
            public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                return reader.GetString() == "yes";
            }

            public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value ? "yes" : "no");
            }
        }

        private enum Category
        {
            Unknown,
            Education,
            Office
        }

        private class Product
        {
            public string Name { get; set; }

            [JsonPropertyName("unit_price")] // ma pierwszeństwo przed PropertyNamingPolicy
            public decimal Price { get; set; }

            public Category Category { get; set; }

            [JsonIgnore]
            public string InternalCode { get; set; }

            public List<string> Tags { get; set; }
        }
    }
}
