using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Курсовой_проект.Commands;
using Курсовой_проект.Models;
using Курсовой_проект.Services;

namespace Курсовой_проект.ViewModels
{
    public class GalleryViewModel : ViewModelBase
    {
        private readonly MainViewModel _mainViewModel;
        private readonly ViewModelBase _previousView;
        private string _selectedImagePath = string.Empty;
        private string _progressText = string.Empty;
        private bool _isPreviewOpen;

        public ObservableCollection<GalleryItem> Items { get; } = new ObservableCollection<GalleryItem>();

        public string ProgressText
        {
            get => _progressText;
            private set { if (_progressText != value) { _progressText = value; OnPropertyChanged(); } }
        }

        public string SelectedImagePath
        {
            get => _selectedImagePath;
            set { _selectedImagePath = value; OnPropertyChanged(); }
        }

        public bool IsPreviewOpen
        {
            get => _isPreviewOpen;
            set { _isPreviewOpen = value; OnPropertyChanged(); }
        }

        public ICommand OpenImageCommand { get; }
        public ICommand ClosePreviewCommand { get; }
        public ICommand BackCommand { get; }

        public GalleryViewModel(MainViewModel mainViewModel, ViewModelBase previousView)
        {
            _mainViewModel = mainViewModel;
            _previousView = previousView;

            OpenImageCommand = new RelayCommand(ExecuteOpenImage);
            ClosePreviewCommand = new RelayCommand(ExecuteClosePreview);
            BackCommand = new RelayCommand(ExecuteBack);

            LoadGallery();
        }

        private void LoadGallery()
        {
            Items.Clear();
            var steps = _mainViewModel.DialogueRepository.GetStoryContent() ?? new List<DialogueStep>();
            var uniqueItems = new Dictionary<string, GalleryItem>(StringComparer.OrdinalIgnoreCase);
            var orderedItems = new List<GalleryItem>();

            foreach (var step in steps)
            {
                bool isRead = ReadHistoryService.IsRead(step.Id);
                RegisterImage(step.BackgroundPath, isRead, uniqueItems, orderedItems);
                RegisterImage(step.SpritePath, isRead, uniqueItems, orderedItems);
                RegisterImage(step.PortraitPath, isRead, uniqueItems, orderedItems);
            }

            foreach (var item in orderedItems)
            {
                Items.Add(item);
            }

            int unlockedCount = orderedItems.Count(i => i.IsUnlocked);
            ProgressText = $"Открыто: {unlockedCount} / {orderedItems.Count}";
        }

        private void RegisterImage(string path, bool isRead, Dictionary<string, GalleryItem> map, List<GalleryItem> list)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            string normalized = path.Trim();
            if (!map.TryGetValue(normalized, out var existing))
            {
                var item = new GalleryItem
                {
                    ImagePath = normalized,
                    IsUnlocked = isRead
                };
                map[normalized] = item;
                list.Add(item);
            }
            else if (isRead)
            {
                existing.IsUnlocked = true;
            }
        }

        private void ExecuteOpenImage(object? parameter)
        {
            if (parameter is GalleryItem item && item.IsUnlocked)
            {
                SelectedImagePath = item.ImagePath;
                IsPreviewOpen = true;
            }
        }

        private void ExecuteClosePreview(object? parameter)
        {
            IsPreviewOpen = false;
            SelectedImagePath = string.Empty;
        }

        private void ExecuteBack(object? parameter)
        {
            _mainViewModel.CurrentView = _previousView;
        }
    }
}