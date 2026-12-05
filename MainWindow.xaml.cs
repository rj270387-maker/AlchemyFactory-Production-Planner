using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using AlchemyFactoryPlanner.Services;
using AlchemyFactoryPlanner.ViewModels;

namespace AlchemyFactoryPlanner
{
    public partial class MainWindow : Window
    {
        private readonly HotkeyService _hotkeyService = new();
        private Rect _normalBounds;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
            if (DataContext is MainViewModel vm) vm.PropertyChanged += Vm_PropertyChanged;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _normalBounds = new Rect(Left, Top, Width, Height);
            if (DataContext is MainViewModel vm && !_hotkeyService.Register(this, HotkeyService.VK_F8, () => vm.ToggleOverlayMode()))
                vm.StatusMessage = "Hotkey F8 busy (use button to toggle Overlay)";
        }

        private void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.IsMiniOverlay) && sender is MainViewModel vm)
            {
                if (vm.IsMiniOverlay)
                {
                    _normalBounds = new Rect(Left, Top, Width, Height);
                    Topmost = true; Width = 610; Height = 480;
                    Left = SystemParameters.WorkArea.Right - Width - 20;
                    Top = SystemParameters.WorkArea.Top + 20;
                }
                else
                {
                    Topmost = false; Left = _normalBounds.Left; Top = _normalBounds.Top;
                    Width = _normalBounds.Width; Height = _normalBounds.Height;
                }
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { if (e.ChangedButton == MouseButton.Left) DragMove(); }
        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
        private void MainWindow_Closed(object? sender, EventArgs e) => _hotkeyService.Dispose();
    }
}
