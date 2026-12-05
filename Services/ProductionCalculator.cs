using System;
using System.Collections.Generic;
using System.Linq;
using AlchemyFactoryPlanner.Models;

namespace AlchemyFactoryPlanner.Services
{
    public class ProductionCalculator
    {
        private readonly GameDatabase _db;
        private readonly Dictionary<string, RecipeItem> _itemLookup;

        public ProductionCalculator(GameDatabase db)
        {
            _db = db;
            _itemLookup = db.Items.ToDictionary(i => i.Id, i => i);
        }

        public CalculationSummary Calculate(
            string targetItemId,
            double targetRatePerMin,
            string selectedBeltId,
            string selectedPipeId,
            double reputationBonusPercent,
            int logisticsLevel = 0,
            int throwingLevel = 0,
            int factoryLevel = 0,
            int alchemyLevel = 0)
        {
            var summary = new CalculationSummary();

            if (!_itemLookup.TryGetValue(targetItemId, out var targetItem) || targetRatePerMin <= 0)
                return summary;

            var baseBelt = _db.Transport.TryGetValue(selectedBeltId, out var b)
                ? b
                : new TransportTier { Name = "Belt T1", CapacityPerMin = 60, Type = "Solid" };

            bool isThrower = selectedBeltId.Contains("catapult", StringComparison.OrdinalIgnoreCase)
                          || selectedBeltId.Contains("cannon", StringComparison.OrdinalIgnoreCase);
            double transportMult = isThrower
                ? (1.0 + 0.25 * throwingLevel)
                : (1.0 + 0.25 * logisticsLevel);

            var belt = new TransportTier
            {
                Name = baseBelt.Name,
                Type = baseBelt.Type,
                CapacityPerMin = baseBelt.CapacityPerMin * transportMult
            };

            var pipe = new TransportTier { Name = "Pipe (Unlimited)", CapacityPerMin = 100000000.0, Type = "Fluid" };

            var rawTotals = new Dictionary<string, double>();
            var machineExactTotals = new Dictionary<string, double>();
            int bottlenecks = 0;

            double factoryMult = 1.0 + 0.25 * factoryLevel;
            double alchemyMult = 1.0 + 0.06 * alchemyLevel;

            ProductionNode BuildNode(RecipeItem item, double requiredPerMin, HashSet<string> visited)
            {
                var transport = item.IsFluid ? pipe : belt;
                var machine = _db.Machines.TryGetValue(item.MachineId, out var m)
                    ? m
                    : new MachineInfo { Name = item.MachineId, PowerMana = 10 };

                double skillMult = item.IsRaw ? 1.0 : factoryMult;
                double yieldMult = (!item.IsRaw && item.MachineId == "extractor") ? alchemyMult : 1.0;

                double ratePerMachine = item.ItemsPerMinPerMachine * skillMult * yieldMult;
                double exactMachines = ratePerMachine > 0 ? requiredPerMin / ratePerMachine : 0;

                var node = new ProductionNode
                {
                    ItemId = item.Id,
                    ItemName = item.Name,
                    IsRaw = item.IsRaw,
                    IsFluid = item.IsFluid,
                    MachineName = machine.Name,
                    ExactMachines = exactMachines,
                    RequiredRatePerMin = requiredPerMin,
                    TransportName = transport.Name,
                    TransportCapacity = transport.CapacityPerMin
                };

                if (node.LoadStatus == BottleneckSeverity.Bottleneck)
                    bottlenecks++;

                if (!machineExactTotals.ContainsKey(item.MachineId))
                    machineExactTotals[item.MachineId] = 0;
                machineExactTotals[item.MachineId] += exactMachines;

                if (item.IsRaw)
                {
                    if (!rawTotals.ContainsKey(item.Id))
                        rawTotals[item.Id] = 0;
                    rawTotals[item.Id] += requiredPerMin;
                    return node;
                }

                if (visited.Contains(item.Id)) return node;
                var branchVisited = new HashSet<string>(visited) { item.Id };

                double effectiveOutput = item.OutputCount * yieldMult;
                double cyclesPerMin = effectiveOutput > 0 ? requiredPerMin / effectiveOutput : 0;

                foreach (var input in item.Inputs)
                {
                    if (_itemLookup.TryGetValue(input.ItemId, out var childItem))
                    {
                        double childReqPerMin = cyclesPerMin * input.Count;
                        node.Children.Add(BuildNode(childItem, childReqPerMin, branchVisited));
                    }
                }

                return node;
            }

            summary.RootNode = BuildNode(targetItem, targetRatePerMin, new HashSet<string>());
            summary.BottleneckCount = bottlenecks;

            double rawOpportunityCost = 0;
            foreach (var kvp in rawTotals.OrderByDescending(x => x.Value))
            {
                var item = _itemLookup[kvp.Key];
                rawOpportunityCost += kvp.Value * item.SellPrice;

                summary.RawResources.Add(new SummaryLineItem
                {
                    Name = item.Name,
                    SubInfo = item.IsFluid ? "Liquid Source" : "Solid Raw",
                    ValueText = $"{kvp.Value:F1} / min"
                });
            }

            int totalBuildings = 0;
            double totalMana = 0;

            foreach (var kvp in machineExactTotals.OrderByDescending(x => x.Value))
            {
                var mInfo = _db.Machines.TryGetValue(kvp.Key, out var m)
                    ? m
                    : new MachineInfo { Name = kvp.Key, PowerMana = 10 };

                int ceilCount = (int)Math.Ceiling(kvp.Value - 1e-6);
                totalBuildings += ceilCount;
                totalMana += ceilCount * mInfo.PowerMana;

                summary.TotalMachines.Add(new SummaryLineItem
                {
                    Name = mInfo.Name,
                    SubInfo = $"Exact: {kvp.Value:F2} | ({ceilCount} * {mInfo.PowerMana:F0} Mana/s)",
                    ValueText = $"x{ceilCount}",
                    IsHighlight = true
                });
            }

            summary.TotalBuildingsCount = totalBuildings;
            summary.TotalManaPower = totalMana;

            double repMultiplier = 1.0 + (reputationBonusPercent / 100.0);
            summary.GrossRevenuePerMin = targetRatePerMin * targetItem.SellPrice * repMultiplier;
            summary.NetProfitPerMin = summary.GrossRevenuePerMin - rawOpportunityCost;

            return summary;
        }
    }
}

