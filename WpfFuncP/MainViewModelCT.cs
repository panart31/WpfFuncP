using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfFuncP
{
    public partial class MainViewModelCT : ObservableObject
    {
        [ObservableProperty]
        private string _defaultText = "Панов Артем - CT версия";

        [ObservableProperty]
        private string _twoWayText = "Двусторонний текст";

        [ObservableProperty]
        private double _sliderValue = 50;

        [ObservableProperty]
        private bool _isActive = true;

        [ObservableProperty]
        private string _sourceText = "Исходные данные";

        private readonly string _oneTimeText = DateTime.Now.ToString("HH:mm:ss");
        public string OneTimeText => _oneTimeText;

        public ObservableCollection<string> Items { get; } = new ObservableCollection<string>();

        public DateTime CurrentTime => DateTime.Now;

        [RelayCommand]
        private void UpdateData()
        {
            DefaultText = $"Обновлено: {DateTime.Now:HH:mm:ss}";
        }

        [RelayCommand]
        private void ToggleActivity()
        {
            IsActive = !IsActive;
        }

        [RelayCommand]
        private void ClearAll()
        {
            TwoWayText = "";
            SourceText = "";
        }

        [RelayCommand]
        private void AddNewItem()
        {
            Items.Add($"Элемент CT {Items.Count + 1}");
        }

        public MainViewModelCT()
        {
            Items.Add("Пример CT 1");
            Items.Add("Пример CT 2");
        }
    }
}