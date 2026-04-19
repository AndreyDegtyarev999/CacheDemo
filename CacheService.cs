using System;
using System.Collections.Generic;

namespace CacheDemo
{
    public sealed class CacheService
    {
        private static readonly CacheService _instance = new();

        private readonly Dictionary<string, object> _cache = new();

        private CacheService()
        {
            Console.WriteLine("(Ёкземпл€р CacheService создан)");
        }

        public static CacheService Instance => _instance;

        public void Add(string key, object value)
        {
            _cache[key] = value;
            Console.WriteLine($"ƒанные '{key}' добавлены.");
        }

        public object? Get(string key)
        {
            return _cache.TryGetValue(key, out var value) ? value : null;
        }
    }
}