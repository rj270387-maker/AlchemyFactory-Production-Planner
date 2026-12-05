using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AlchemyFactoryPlanner.Models
{
    public enum BottleneckSeverity
    {
        Optimal,
        Warning,
        Bottleneck
    }

    public class ProductionNode
    {
        public string ItemId { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public bool IsRaw { get; set; }
        public bool IsFluid { get; set; }

        public string MachineName { get; set; } = string.Empty;
        public double ExactMachines { get; set; }
        public int CeilingMachines => (int)Math.Ceiling(ExactMachines - 1e-6);

        public double RequiredRatePerMin { get; set; }
        public string TransportName { get; set; } = string.Empty;
        public double TransportCapacity { get; set; }
        public double TransportLoadPercent => TransportCapacity > 0
            ? (RequiredRatePerMin / TransportCapacity) * 100.0
            : 0;

        public BottleneckSeverity LoadStatus
        {
            get
            {
                if (TransportLoadPercent > 100.001) return BottleneckSeverity.Bottleneck;
                if (TransportLoadPercent >= 85.0) return BottleneckSeverity.Warning;
                return BottleneckSeverity.Optimal;
            }
        }

        public string LoadStatusText => LoadStatus switch
        {
            BottleneckSeverity.Bottleneck => $"{TransportLoadPercent:F0}% BOTTLENECK!",
            BottleneckSeverity.Warning => $"{TransportLoadPercent:F0}% NEAR CAP",
            _ => $"{TransportLoadPercent:F0}% OK"
        };

        public string TypeBadge => IsFluid ? "FLUID" : "SOLID";

        public ObservableCollection<ProductionNode> Children { get; set; } = new();
    }

    public class SummaryLineItem
    {
        public string Name { get; set; } = string.Empty;
        public string SubInfo { get; set; } = string.Empty;
        public string ValueText { get; set; } = string.Empty;
        public bool IsHighlight { get; set; }
    }

    public class CalculationSummary
    {
        public ProductionNode? RootNode { get; set; }
        public List<SummaryLineItem> RawResources { get; set; } = new();
        public List<SummaryLineItem> TotalMachines { get; set; } = new();
        public int TotalBuildingsCount { get; set; }
        public double TotalManaPower { get; set; }
        public double GrossRevenuePerMin { get; set; }
        public double NetProfitPerMin { get; set; }
        public int BottleneckCount { get; set; }
    }
}
