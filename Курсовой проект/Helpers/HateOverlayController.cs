using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Threading;

namespace Курсовой_проект
{
    public class HateOverlayController : INotifyPropertyChanged
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private readonly Random _rng = new Random();
        private readonly string[] _phrases =
        {
            "ВСЕ ТЕБЯ НЕНАВИДЯТ",
            "СРОК ГОДНОСТИ ВЫШЕЛ",
            "УХОДИ ИЗ ГРУППЫ",
            "ПОЗОР",
            "ИСЧЕЗНИ",
            "НИКОМУ НЕ НУЖНА",
            "ТЕБЯ НЕ СУЩЕСТВУЕТ"
        };

        private bool _isActive;
        private double _shakeX;
        private double _shakeY;

        public ObservableCollection<HatePhraseItem> Phrases { get; } = new ObservableCollection<HatePhraseItem>();

        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive == value)
                {
                    return;
                }

                _isActive = value;
                OnPropertyChanged();

                if (_isActive)
                {
                    Regenerate();
                    _timer.Start();
                }
                else
                {
                    _timer.Stop();
                    Phrases.Clear();
                    ShakeX = 0;
                    ShakeY = 0;
                }
            }
        }

        public double ShakeX
        {
            get => _shakeX;
            set
            {
                if (Math.Abs(_shakeX - value) < 0.001)
                {
                    return;
                }

                _shakeX = value;
                OnPropertyChanged();
            }
        }

        public double ShakeY
        {
            get => _shakeY;
            set
            {
                if (Math.Abs(_shakeY - value) < 0.001)
                {
                    return;
                }

                _shakeY = value;
                OnPropertyChanged();
            }
        }

        public HateOverlayController()
        {
            _timer.Interval = TimeSpan.FromMilliseconds(140);
            _timer.Tick += OnTimerTick;
        }

        public void UpdateForDialogueId(int dialogueId)
        {
            IsActive = dialogueId >= 2051 && dialogueId <= 2058;
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            Regenerate();
        }

        private void Regenerate()
        {
            Phrases.Clear();
            int count = _rng.Next(6, 13);

            for (int i = 0; i < count; i++)
            {
                Brush brush = _rng.Next(3) switch
                {
                    0 => Brushes.Crimson,
                    1 => Brushes.White,
                    _ => Brushes.LightGray
                };

                Phrases.Add(new HatePhraseItem
                {
                    Text = _phrases[_rng.Next(_phrases.Length)],
                    X = _rng.Next(20, 1020),
                    Y = _rng.Next(20, 500),
                    FontSize = _rng.Next(18, 44),
                    Opacity = 0.35 + _rng.NextDouble() * 0.65,
                    Foreground = brush
                });
            }

            ShakeX = _rng.Next(-6, 7);
            ShakeY = _rng.Next(-5, 6);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}