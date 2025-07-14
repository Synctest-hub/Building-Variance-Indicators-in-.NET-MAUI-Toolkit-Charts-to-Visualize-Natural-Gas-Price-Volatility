using Syncfusion.Maui.Toolkit.Charts;
using System.Collections.ObjectModel;
using Microsoft.Maui.Graphics;
using Font = Microsoft.Maui.Graphics.Font;
using Microsoft.Maui.Graphics.Text;

namespace DualBarChartDemo
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

    }

    public partial class RangeColumnSeriesExt : RangeColumnSeries
    {
        protected override ChartSegment CreateSegment()
        {
            return new RangeColumnSegmentExt();
        }
    }

    public partial class RangeColumnSegmentExt : RangeColumnSegment
    {
        protected override void Draw(ICanvas canvas)
        {
            // Call base layout first
            base.OnLayout();

            // Skip drawing if segment isn't properly laid out or data is missing
            if (float.IsNaN(Left) || float.IsNaN(Top) || float.IsNaN(Right) || float.IsNaN(Bottom) ||
                Series is not RangeColumnSeriesExt || Item is not ChartDataModel dataPoint)
                return;

            // Skip last segment or if there's no change
            var itemsSource = Series.ItemsSource as ObservableCollection<ChartDataModel>;
            if (Index == itemsSource?.Count - 1 || dataPoint.Low == dataPoint.High)
                return;

            // Calculate change direction and percentage
            bool isIncreasing = dataPoint.Low < dataPoint.High;
            double changePercent = Math.Abs((dataPoint.High - dataPoint.Low) / dataPoint.Low) * 100;

            // Set color based on direction
            Color arrowColor = isIncreasing ? Colors.Green : Colors.Red;

            // Ensure we have a valid drawing canvas
            if (canvas == null) return;

            // Save canvas state before drawing
            canvas.SaveState();

            // Calculate center of column
            float centerX = (Left + Right) / 2;

            // Draw line first
            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 1f;
            canvas.DrawLine(centerX, Top, centerX, Bottom);

            // Draw arrow
            float arrowSize = 6;
            var arrowPath = new PathF();

            // Draw arrow based on direction
            if (isIncreasing)
            {
                arrowPath.MoveTo(centerX, Top);
                arrowPath.LineTo(centerX - arrowSize, Top + arrowSize);
                arrowPath.LineTo(centerX + arrowSize, Top + arrowSize);
            }
            else
            {
                arrowPath.MoveTo(centerX, Bottom);
                arrowPath.LineTo(centerX - arrowSize, Bottom - arrowSize);
                arrowPath.LineTo(centerX + arrowSize, Bottom - arrowSize);
            }

            arrowPath.Close();
            canvas.FillColor = Colors.Black;
            canvas.FillPath(arrowPath);

            // Draw percentage text with clear formatting
            string percentText = isIncreasing ?
                $"+{changePercent:0}%" :
                $"-{changePercent:0}%";

            // Position text safely within visible area
            float textY = isIncreasing ?
                Math.Max(Top - 20, 15) :
                Math.Min(Bottom + 20, Bottom + 40);

            canvas.FontColor = arrowColor;
            canvas.FontSize = 12;
            canvas.Font = new Font("Arial", (int)FontWeight.Bold);
#if MACCATALYST
            String boldPercentText = $"**{percentText}**";

            // Use MarkdownAttributedTextReader to create styled text
            IAttributedText attributedText = MarkdownAttributedTextReader.Read(boldPercentText);

            // Draw text with proper positioning - works on all platforms
            float textWidth = percentText.Length * 8;  // approximate width
            float textHeight = 16;  // approximate height

            // Setup color before drawing text
            canvas.FontColor = arrowColor;

            // Draw the text using common API that works on all platforms
            canvas.DrawText(attributedText,
                centerX - (textWidth / 2),  
                textY - (textHeight / 2),   
                textWidth, textHeight);
#else 
            canvas.DrawString(percentText,centerX,textY,HorizontalAlignment.Center);
#endif 
            canvas.RestoreState();

        }
    }
}
