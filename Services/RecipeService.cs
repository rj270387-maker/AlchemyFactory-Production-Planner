using System;
using System.IO;
using System.Text.Json;
using AlchemyFactoryPlanner.Models;

namespace AlchemyFactoryPlanner.Services
{
    public class RecipeService
    {
        private readonly string _recipesFilePath;

        public RecipeService()
        {
            _recipesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "recipes.json");
        }

        public GameDatabase LoadDatabase()
        {
            if (!File.Exists(_recipesFilePath))
                throw new FileNotFoundException($"Missing recipes database: {_recipesFilePath}");

            string json = File.ReadAllText(_recipesFilePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<GameDatabase>(json, options) ?? new GameDatabase();
        }

        public void SavePreset(string filePath, FactoryPreset preset)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filePath, JsonSerializer.Serialize(preset, options));
        }

        public FactoryPreset? LoadPreset(string filePath)
        {
            if (!File.Exists(filePath)) return null;
            return JsonSerializer.Deserialize<FactoryPreset>(File.ReadAllText(filePath));
        }
    }
}
