using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace Курсовой_проект.Helpers
{
    public static class Act2EffectsHelper
    {
        public static async Task PlayEffectAsync(
            string? effectName,
            Image backgroundImage,
            Image spriteImage,
            FrameworkElement shakeTarget,
            string? normalBackgroundPath,
            string? screamerBackgroundPath,
            string? flashBackgroundPath)
        {
            if (string.IsNullOrWhiteSpace(effectName)) return;

            switch (effectName.Trim().ToLowerInvariant())
            {
                case "screamer":
                    await RunScreamerAsync(backgroundImage, spriteImage, shakeTarget, normalBackgroundPath, screamerBackgroundPath);
                    break;

                case "cameraflash":
                case "flash":
                    await RunCameraFlashAsync(backgroundImage, normalBackgroundPath, flashBackgroundPath);
                    break;

                case "shake":
                    await ShakeElementAsync(shakeTarget);
                    break;
            }
        }

        private static async Task RunScreamerAsync(
            Image backgroundImage,
            Image spriteImage,
            FrameworkElement shakeTarget,
            string? normalBackgroundPath,
            string? screamerBackgroundPath)
        {
            string targetScreamer = string.IsNullOrWhiteSpace(screamerBackgroundPath)
                ? @"изображения и спрайты\фон_зеркало_скример.jpg"
                : screamerBackgroundPath;

            SetImageSafe(backgroundImage, targetScreamer);

            Visibility previousVisibility = spriteImage.Visibility;
            spriteImage.Visibility = Visibility.Collapsed;

            await ShakeElementAsync(shakeTarget, 500, 18);

            spriteImage.Visibility = previousVisibility;

            if (!string.IsNullOrWhiteSpace(normalBackgroundPath))
            {
                SetImageSafe(backgroundImage, normalBackgroundPath);
            }
        }

        private static async Task RunCameraFlashAsync(
            Image backgroundImage,
            string? normalBackgroundPath,
            string? flashBackgroundPath)
        {
            string targetFlash = string.IsNullOrWhiteSpace(flashBackgroundPath)
                ? @"изображения и спрайты\фон_вспышка_камеры.jpg"
                : flashBackgroundPath;

            SetImageSafe(backgroundImage, targetFlash);
            await Task.Delay(180);

            if (!string.IsNullOrWhiteSpace(normalBackgroundPath))
            {
                SetImageSafe(backgroundImage, normalBackgroundPath);
            }
        }

        public static Task ShakeElementAsync(FrameworkElement target, int durationMs = 300, double amplitude = 12)
        {
            var tcs = new TaskCompletionSource<bool>();

            if (target.RenderTransform is not TranslateTransform transform)
            {
                transform = new TranslateTransform();
                target.RenderTransform = transform;
            }

            var animation = new DoubleAnimation
            {
                From = -amplitude,
                To = amplitude,
                Duration = TimeSpan.FromMilliseconds(50),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(TimeSpan.FromMilliseconds(durationMs))
            };

            animation.Completed += (_, _) =>
            {
                transform.X = 0;
                transform.Y = 0;
                tcs.TrySetResult(true);
            };

            transform.BeginAnimation(TranslateTransform.XProperty, animation);
            return tcs.Task;
        }

        public static void SetImageSafe(Image target, string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                target.Source = null;
                return;
            }

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            if (!File.Exists(fullPath)) return;

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();
            target.Source = bitmap;
        }
    }
}