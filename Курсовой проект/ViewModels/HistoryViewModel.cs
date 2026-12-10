using System.Collections.Generic;
using System.Windows.Input;
using Курсовой_проект.Commands;
using Курсовой_проект.Models;

namespace Курсовой_проект.ViewModels
{
    public class HistoryViewModel : ViewModelBase
    {
        private readonly MainViewModel _mainViewModel;
        private readonly ViewModelBase _previousView;

        public List<HistoryItem> DialogueHistory { get; }

        public ICommand CloseCommand { get; }

        public HistoryViewModel(MainViewModel mainViewModel, ViewModelBase previousView, List<HistoryItem>? history)
        {
            _mainViewModel = mainViewModel;
            _previousView = previousView;
            DialogueHistory = history ?? new List<HistoryItem>();
            CloseCommand = new RelayCommand(CloseHistory);
        }

        private void CloseHistory(object? parameter)
        {
            _mainViewModel.CurrentView = _previousView;
        }
    }
}