using Syncfusion.Maui.Toolkit.Charts;
using Syncfusion.Maui.Toolkit.Graphics.Internals;
using System.Collections.ObjectModel;
using Font = Microsoft.Maui.Graphics.Font;

namespace VarianceIndicators
{
    public partial class RangeColumnSeriesExt : RangeColumnSeries
    {
        protected override ChartSegment CreateSegment()
        {
            return new RangeColumnSegmentExt();
        }
    }

    public partial class RangeColumnSegmentExt : RangeColumnSegment
    {
        float offsetPercentage = 0.2f;
        float topArrowTextGap = 1.0f;
        float bottomArrowTextGap = 1.0f;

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

            float arrowSize = 6;

#if IOS
            offsetPercentage = 0.1f;
            topArrowTextGap = 2.0f; 
#elif MACCATALYST
            topArrowTextGap = 2.0f;
#elif WINDOWS
            topArrowTextGap = 3.0f;
#elif ANDROID
            bottomArrowTextGap = 1.5f;
#endif

            float columnWidth = Right - Left;
            float offsetX = columnWidth * offsetPercentage;
            float centerX = (Left + Right) / 2 + offsetX;

            // Draw line first
            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 1f;
            canvas.DrawLine(centerX, Top, centerX, Bottom);

            // Draw arrow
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
                $"{changePercent:0}%" :
                $"- {changePercent:0}%";

            var labelStyle = new ChartAxisLabelStyle() { FontSize = 12, TextColor = arrowColor };
            var font = Font.Default;

            // Measure text size using canvas directly

            SizeF textSize = canvas.GetStringSize(percentText, font, (float)labelStyle.FontSize);

            float textY = (float)(isIncreasing ? Top - (textSize.Height * topArrowTextGap) : Bottom + (textSize.Height * bottomArrowTextGap));
            canvas.DrawText(percentText, centerX - (textSize.Width / 2), textY, labelStyle);
            canvas.RestoreState();
        }
    }
}
