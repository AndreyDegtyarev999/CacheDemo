using System;

namespace CacheDemo
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- Демонстрация работы глобального кэша (Singleton) ---");

            var cache1 = CacheService.Instance;
            var cache2 = CacheService.Instance;

            Console.WriteLine("Добавляем данные в кэш через первую ссылку...");
            cache1.Add("ConnectionString", "Server=.;Database=CacheDB;");
            cache1.Add("ApiKey", "XYZ12345ABC");

            Console.WriteLine("Получаем данные из кэша через ВТОРУЮ ссылку...");
            Console.WriteLine($"Значение по ключу 'ConnectionString': {cache2.Get("ConnectionString")}");
            Console.WriteLine($"Значение по ключу 'ApiKey': {cache2.Get("ApiKey")}");

            Console.WriteLine("Проверяем, что обе переменные ссылаются на один объект...");
            Console.WriteLine($"Результат: {object.ReferenceEquals(cache1, cache2)}");
            Console.ReadKey();
        }
    }
}