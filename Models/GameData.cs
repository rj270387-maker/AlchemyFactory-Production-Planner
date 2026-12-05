using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AlchemyFactoryPlanner.Models
{
    public class GameDatabase
    {
        [JsonPropertyName("gameVersion")]
        public string GameVersion { get; set; } = "0.4.2-EA";

        [JsonPropertyName("transport")]
        public Dictionary<string, TransportTier> Transport { get; set; } = new();

        [JsonPropertyName("machines")]
        public Dictionary<string, MachineInfo> Machines { get; set; } = new();

        [JsonPropertyName("items")]
        public List<RecipeItem> Items { get; set; } = new();
    }

    public class TransportTier
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("capacityPerMin")]
        public double CapacityPerMin { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = "Solid";
    }

    public class MachineInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("powerMana")]
        public double PowerMana { get; set; }
    }

    public class RecipeItem
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("isRaw")]
        public bool IsRaw { get; set; }

        [JsonPropertyName("isFluid")]
        public bool IsFluid { get; set; }

        [JsonPropertyName("machineId")]
        public string MachineId { get; set; } = string.Empty;

        [JsonPropertyName("baseRatePerMin")]
        public double BaseRatePerMin { get; set; }

        [JsonPropertyName("craftTimeSec")]
        public double CraftTimeSec { get; set; }

        [JsonPropertyName("outputCount")]
        public double OutputCount { get; set; }

        [JsonPropertyName("sellPrice")]
        public double SellPrice { get; set; }

        [JsonPropertyName("inputs")]
        public List<RecipeIngredient> Inputs { get; set; } = new();

        public double ItemsPerMinPerMachine => IsRaw
            ? BaseRatePerMin
            : (CraftTimeSec > 0 ? (60.0 / CraftTimeSec) * OutputCount : 0);
    }

    public class RecipeIngredient
    {
        [JsonPropertyName("itemId")]
        public string ItemId { get; set; } = string.Empty;

        [JsonPropertyName("count")]
        public double Count { get; set; }
    }

    public class FactoryPreset
    {
        public string PresetName { get; set; } = "My Alchemy Line";
        public string TargetItemId { get; set; } = string.Empty;
        public double TargetRatePerMin { get; set; } = 30.0;
        public string SelectedBeltId { get; set; } = "beltT1";
        public string SelectedPipeId { get; set; } = "pipeT1";
        public double ReputationBonusPercent { get; set; } = 0.0;
    }
}
