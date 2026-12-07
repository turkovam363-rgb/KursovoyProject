using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Media;
using Курсовой_проект.Models.Курсовой_проект.Models;

namespace Курсовой_проект.Services
{
    public static class AudioService
    {
        private static readonly MediaPlayer _bgmPlayer = new MediaPlayer();
        private static double _musicVolume = 0.5;
        private static string _currentSceneMusicPath = string.Empty;
        private static string _pendingMusicFullPath = string.Empty;
        private static bool _isMuted = false;

        static AudioService()
        {
            _bgmPlayer.MediaOpened += OnBgmMediaOpened;
            _bgmPlayer.MediaEnded += OnBgmMediaEnded;
            _bgmPlayer.MediaFailed += OnBgmMediaFailed;
        }

        public static double MusicVolume
        {
            get => _musicVolume;
            set
            {
                _musicVolume = Math.Clamp(value, 0.0, 1.0);
                _bgmPlayer.Volume = _isMuted ? 0.0 : _musicVolume;
            }
        }

        public static void ApplySettings(GameSettings settings)
        {
            if (settings == null) return;
            _musicVolume = settings.Volume <= 0.0 ? 0.5 : Math.Clamp(settings.Volume, 0.0, 1.0);
            _isMuted = settings.IsMusicMuted;
            _bgmPlayer.Volume = _isMuted ? 0.0 : _musicVolume;
        }

        public static void SetCurrentSceneMusic(string path)
        {
            _currentSceneMusicPath = path ?? string.Empty;
        }

        public static void PlayBackgroundMusic(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return;

            _currentSceneMusicPath = fileName;

            if (_isMuted) return;

            try
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "аудио", fileName);
                if (!File.Exists(fullPath))
                {
                    Debug.WriteLine($"Аудиофайл не найден: {fullPath}");
                    return;
                }

                _pendingMusicFullPath = fullPath;
                _bgmPlayer.Stop();
                _bgmPlayer.Open(new Uri(fullPath, UriKind.Absolute));
                _bgmPlayer.Volume = _musicVolume > 0 ? _musicVolume : 0.5;
                _bgmPlayer.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка музыки: {ex.Message}");
            }
        }

        public static void StopBackgroundMusic()
        {
            try
            {
                _bgmPlayer.Stop();
                _pendingMusicFullPath = string.Empty;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка остановки музыки: {ex.Message}");
            }
        }

        public static void SetMuted(bool muted)
        {
            _isMuted = muted;
            try
            {
                if (muted)
                {
                    _bgmPlayer.Pause();
                }
                else if (!string.IsNullOrEmpty(_currentSceneMusicPath))
                {
                    PlayBackgroundMusic(_currentSceneMusicPath);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка переключения звука: {ex.Message}");
            }
        }

        private static void OnBgmMediaOpened(object? sender, EventArgs e)
        {
            if (_isMuted) return;
            try
            {
                _bgmPlayer.Volume = _musicVolume > 0 ? _musicVolume : 0.5;
                _bgmPlayer.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка старта музыки: {ex.Message}");
            }
        }

        private static void OnBgmMediaEnded(object? sender, EventArgs e)
        {
            if (_isMuted) return;
            try
            {
                _bgmPlayer.Position = TimeSpan.Zero;
                _bgmPlayer.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка зацикливания музыки: {ex.Message}");
            }
        }

        private static void OnBgmMediaFailed(object? sender, ExceptionEventArgs e)
        {
            Debug.WriteLine($"Ошибка декодирования музыки ({_pendingMusicFullPath}): {e.ErrorException?.Message}");
        }
    }
}