using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using AlchemyFactoryPlanner.Models;
using AlchemyFactoryPlanner.Services;
using Microsoft.Win32;

namespace AlchemyFactoryPlanner.ViewModels
{
    public class TransportOption
    {
        public string Id { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }

    public class MainViewModel : ViewModelBase
    {
        private readonly RecipeService _recipeService = new();
        private readonly ProductionCalculator _calculator;
        private readonly ProLicenseService _licenseService = new();
        private readonly GameDatabase _db;

        public ObservableCollection<RecipeItem> FilteredRecipes { get; } = new();
        public ObservableCollection<TransportOption> BeltOptions { get; } = new();
        public ObservableCollection<TransportOption> PipeOptions { get; } = new();
        public ObservableCollection<ProductionNode> ProductionTree { get; } = new();
        public ObservableCollection<SummaryLineItem> RawResourcesSummary { get; } = new();
        public ObservableCollection<SummaryLineItem> MachinesSummary { get; } = new();
        private string _searchQuery = string.Empty;
        public string SearchQuery { get => _searchQuery; set { if (SetProperty(ref _searchQuery, value)) ApplyRecipeFilter(); } }

        private RecipeItem? _selectedRecipe;
        public RecipeItem? SelectedRecipe { get => _selectedRecipe; set { if (SetProperty(ref _selectedRecipe, value)) Recalculate(); } }

        private double _targetRatePerMin = 30.0;
        public double TargetRatePerMin { get => _targetRatePerMin; set { if (SetProperty(ref _targetRatePerMin, Math.Max(0.1, value))) Recalculate(); } }

        private TransportOption? _selectedBelt;
        public TransportOption? SelectedBelt { get => _selectedBelt; set { if (SetProperty(ref _selectedBelt, value)) Recalculate(); } }

        private TransportOption? _selectedPipe;
        public TransportOption? SelectedPipe { get => _selectedPipe; set { if (SetProperty(ref _selectedPipe, value)) Recalculate(); } }

        private double _reputationBonus = 15.0;
        public double ReputationBonus { get => _reputationBonus; set { if (SetProperty(ref _reputationBonus, value)) Recalculate(); } }

        private bool _isMiniOverlay;
        public bool IsMiniOverlay { get => _isMiniOverlay; set { if (SetProperty(ref _isMiniOverlay, value)) OnPropertyChanged(nameof(OverlayButtonText)); } }
        public string OverlayButtonText => IsMiniOverlay
            ? "Exit Overlay (F8)"
            : (IsSupporterPro ? "Mini-Overlay (F8)" : "[PRO] Mini-Overlay (F8)");
        public string SaveButtonText => IsSupporterPro ? "Save JSON" : "[PRO] Save JSON";
        public string LoadButtonText => IsSupporterPro ? "Load JSON" : "[PRO] Load JSON";
        public double ProFeatureOpacity => IsSupporterPro ? 1.0 : 0.65;

        public bool IsSupporterPro { get => _licenseService.IsSupporterPro; set { _licenseService.IsSupporterPro = value; OnPropertyChanged(); OnPropertyChanged(nameof(EditionBadge));
                OnPropertyChanged(nameof(OverlayButtonText));
                OnPropertyChanged(nameof(SaveButtonText));
                OnPropertyChanged(nameof(LoadButtonText));
                OnPropertyChanged(nameof(ProFeatureOpacity)); } }
        public string EditionBadge => _licenseService.EditionLabel;
        public string GameVersionText => $"DB v{_db.GameVersion}";
        private int _totalBuildings;
        public int TotalBuildings { get => _totalBuildings; set => SetProperty(ref _totalBuildings, value); }

        private double _totalManaPower;
        public double TotalManaPower { get => _totalManaPower; set => SetProperty(ref _totalManaPower, value); }

        private double _grossRevenuePerMin;
        public double GrossRevenuePerMin { get => _grossRevenuePerMin; set => SetProperty(ref _grossRevenuePerMin, value); }

        private double _netProfitPerMin;
        public double NetProfitPerMin { get => _netProfitPerMin; set => SetProperty(ref _netProfitPerMin, value); }

        private int _bottleneckCount;
        public int BottleneckCount
        {
            get => _bottleneckCount;
            set { if (SetProperty(ref _bottleneckCount, value)) { OnPropertyChanged(nameof(HasBottlenecks)); OnPropertyChanged(nameof(BottleneckAlertText)); } }
        }
        public bool HasBottlenecks => BottleneckCount > 0;
        public string BottleneckAlertText => BottleneckCount > 0
            ? $"[!] {BottleneckCount} BOTTLENECK(S) DETECTED — UPGRADE BELTS/CANNONS!"
            : "[OK] ALL BELTS & CANNONS BALANCED";

        private string _statusMessage = "Ready";
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public ICommand SetPresetRateCommand { get; }
        public ICommand MatchFinalMachinesCommand { get; }
        public ICommand CopyBuildPlanCommand { get; }
        public ICommand ToggleOverlayCommand { get; }
        public ICommand SavePresetCommand { get; }
        public ICommand LoadPresetCommand { get; }
        private bool _showUpgradeLink;
        public bool ShowUpgradeLink { get => _showUpgradeLink; set => SetProperty(ref _showUpgradeLink, value); }
        public ICommand OpenBoostyCommand { get; }

        public MainViewModel()
        {
            _db = _recipeService.LoadDatabase();
            _calculator = new ProductionCalculator(_db);

            foreach (var kvp in _db.Transport)
            {
                var opt = new TransportOption { Id = kvp.Key, DisplayName = $"{kvp.Value.Name} ({kvp.Value.CapacityPerMin:F0}/m)" };
                if (kvp.Value.Type.Equals("Fluid", StringComparison.OrdinalIgnoreCase)) PipeOptions.Add(opt);
                else BeltOptions.Add(opt);
            }

            _selectedBelt = BeltOptions.FirstOrDefault();
            _selectedPipe = PipeOptions.FirstOrDefault();

            ApplyRecipeFilter();
            _selectedRecipe = FilteredRecipes.FirstOrDefault(r => r.Id == "potion_mana") ?? FilteredRecipes.FirstOrDefault();

            SetPresetRateCommand = new RelayCommand(p => { if (p != null && double.TryParse(p.ToString(), out double r)) TargetRatePerMin = r; });
            MatchFinalMachinesCommand = new RelayCommand(p => { if (SelectedRecipe != null && p != null && int.TryParse(p.ToString(), out int m)) TargetRatePerMin = Math.Round(SelectedRecipe.ItemsPerMinPerMachine * m, 2); });
            CopyBuildPlanCommand = new RelayCommand(_ => CopyBuildPlanToClipboard());
            ToggleOverlayCommand = new RelayCommand(_ => ToggleOverlayMode());
            SavePresetCommand = new RelayCommand(_ => SaveFactoryPreset());
            LoadPresetCommand = new RelayCommand(_ => LoadFactoryPreset());
            OpenBoostyCommand = new RelayCommand(_ => System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://boosty.to/rjohn_dev") { UseShellExecute = true }));
            OpenBoostyCommand = new RelayCommand(_ => System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://boosty.to/rjohn_dev") { UseShellExecute = true }));

            Recalculate();
        }
        private void ApplyRecipeFilter()
        {
            var prevId = SelectedRecipe?.Id;
            FilteredRecipes.Clear();
            var craftable = _db.Items.Where(i => !i.IsRaw);
            if (!string.IsNullOrWhiteSpace(SearchQuery))
                craftable = craftable.Where(i => i.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
            foreach (var item in craftable) FilteredRecipes.Add(item);
            if (prevId != null)
                SelectedRecipe = FilteredRecipes.FirstOrDefault(i => i.Id == prevId) ?? FilteredRecipes.FirstOrDefault();
        }

        public void Recalculate()
        {
            if (SelectedRecipe == null || SelectedBelt == null || SelectedPipe == null) return;
            var summary = _calculator.Calculate(SelectedRecipe.Id, TargetRatePerMin, SelectedBelt.Id, SelectedPipe.Id, ReputationBonus);

            ProductionTree.Clear();
            if (summary.RootNode != null) ProductionTree.Add(summary.RootNode);

            RawResourcesSummary.Clear();
            foreach (var r in summary.RawResources) RawResourcesSummary.Add(r);

            MachinesSummary.Clear();
            foreach (var m in summary.TotalMachines) MachinesSummary.Add(m);

            TotalBuildings = summary.TotalBuildingsCount;
            TotalManaPower = summary.TotalManaPower;
            GrossRevenuePerMin = summary.GrossRevenuePerMin;
            NetProfitPerMin = summary.NetProfitPerMin;
            BottleneckCount = summary.BottleneckCount;
        }
        public void ToggleOverlayMode()
        {
            if (!IsSupporterPro && !IsMiniOverlay) { StatusMessage = "Mini-Overlay is a Supporter Pro feature!"; ShowUpgradeLink = true; return; }
            IsMiniOverlay = !IsMiniOverlay;
            StatusMessage = IsMiniOverlay ? "Overlay Active (F8 to return)" : "Full Planner Mode";
        }

        private void CopyBuildPlanToClipboard()
        {
            if (SelectedRecipe == null || ProductionTree.Count == 0) return;
            var sb = new StringBuilder();
            sb.AppendLine($"=== ALCHEMY FACTORY: {SelectedRecipe.Name.ToUpper()} ({TargetRatePerMin:F1}/m) ===");
            sb.AppendLine($"Buildings: {TotalBuildings} | Mana: {TotalManaPower:F0}/s");
            foreach (var m in MachinesSummary) sb.AppendLine($" * {m.Name}: {m.ValueText} ({m.SubInfo})");
            foreach (var r in RawResourcesSummary) sb.AppendLine($" * Raw {r.Name}: {r.ValueText}");
            Clipboard.SetText(sb.ToString());
            StatusMessage = "Build Plan copied to clipboard!";
        }

        private void SaveFactoryPreset()
        {
            if (!IsSupporterPro) { StatusMessage = "JSON Presets require Supporter Pro!"; ShowUpgradeLink = true; return; } if (SelectedRecipe == null) return;
            var d = new SaveFileDialog { Filter = "Preset (*.json)|*.json", FileName = $"{SelectedRecipe.Id}.json" };
            if (d.ShowDialog() == true)
            {
                _recipeService.SavePreset(d.FileName, new FactoryPreset { PresetName = SelectedRecipe.Name, TargetItemId = SelectedRecipe.Id, TargetRatePerMin = TargetRatePerMin, SelectedBeltId = SelectedBelt?.Id ?? "beltT1", SelectedPipeId = SelectedPipe?.Id ?? "pipeT1", ReputationBonusPercent = ReputationBonus });
                StatusMessage = "Preset saved!";
            }
        }

        private void LoadFactoryPreset()
        {
            if (!IsSupporterPro) { StatusMessage = "JSON Presets require Supporter Pro!"; ShowUpgradeLink = true; return; }
            var d = new OpenFileDialog { Filter = "Preset (*.json)|*.json" };
            if (d.ShowDialog() == true)
            {
                var p = _recipeService.LoadPreset(d.FileName);
                if (p != null) { SearchQuery = string.Empty; SelectedBelt = BeltOptions.FirstOrDefault(b => b.Id == p.SelectedBeltId) ?? SelectedBelt; SelectedPipe = PipeOptions.FirstOrDefault(x => x.Id == p.SelectedPipeId) ?? SelectedPipe; ReputationBonus = p.ReputationBonusPercent; TargetRatePerMin = p.TargetRatePerMin; SelectedRecipe = FilteredRecipes.FirstOrDefault(r => r.Id == p.TargetItemId) ?? SelectedRecipe; StatusMessage = "Preset loaded!"; }
            }
        }
    }
}






