using System.Windows.Media;

namespace Курсовой_проект
{
    public class HatePhraseItem
    {
        public string Text { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }
        public double FontSize { get; set; }
        public double Opacity { get; set; }
        public Brush Foreground { get; set; } = Brushes.White;
    }
}