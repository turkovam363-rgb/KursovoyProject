using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Курсовой_проект.Helpers;
using Курсовой_проект.ViewModels;

namespace Курсовой_проект
{
    public partial class NovelControl : UserControl
    {
        private NovelViewModel? _boundViewModel;

        public NovelControl()
        {
            InitializeComponent();
            Loaded += NovelControl_Loaded;
            DataContextChanged += OnDataContextChanged;
        }

        private void NovelControl_Loaded(object sender, RoutedEventArgs e)
        {
            Focus();
            Keyboard.Focus(this);
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (_boundViewModel != null)
            {
                _boundViewModel.ScreenShakeRequested -= OnScreenShakeRequested;
                _boundViewModel = null;
            }

            if (e.NewValue is NovelViewModel vm)
            {
                _boundViewModel = vm;
                _boundViewModel.ScreenShakeRequested += OnScreenShakeRequested;
            }
        }

        private async void OnScreenShakeRequested(int durationMs, double amplitude)
        {
            await Act2EffectsHelper.ShakeElementAsync(RootGameGrid, durationMs, amplitude);
        }
    }
}