
using Syncfusion.Maui.Toolkit.Charts;
using Syncfusion.Maui.Toolkit.Graphics.Internals;
using System.Collections.ObjectModel;
using Font = Microsoft.Maui.Graphics.Font;

namespace DualBarChartDemo
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

    }

    public class RangeColumnSeriesExt : RangeColumnSeries
    {
        protected override ChartSegment CreateSegment()
        {
            return new RangeColumnSegmentExt();
        }
    }

    public class RangeColumnSegmentExt : RangeColumnSegment
    {
        protected override void Draw(ICanvas canvas)
        {
            base.OnLayout();

            // Skip drawing if segment isn't properly laid out or data is missing
            if (float.IsNaN(Left) || float.IsNaN(Top) || float.IsNaN(Right) || float.IsNaN(Bottom) ||
                Series is not RangeColumnSeriesExt || Item is not ChartDataModel dataPoint)
                return;

            // Skip last segment or if there's no change
            if (Index == (Series.ItemsSource as ObservableCollection<ChartDataModel>)?.Count - 1 ||
                dataPoint.high == 0 || dataPoint.low == dataPoint.high)
                return;

            // Calculate change direction and percentage
            bool isIncreasing = dataPoint.low < dataPoint.high;
            double changePercent = dataPoint.low != 0 ?
                ((dataPoint.high - dataPoint.low) / Math.Abs(dataPoint.low)) * 100 : 0;

            // Set color based on direction
            Color arrowColor = isIncreasing ? Color.FromArgb("#1CD01C") : Colors.Red;

            // Save canvas state
            canvas.CanvasSaveState();

            // Draw line with arrow
            float centerX = (Left + Right) / 2;
            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 1f;
            canvas.DrawLine(centerX, Top, centerX, Bottom);

            // Draw arrow
            float arrowSize = 6;
            PathF arrowPath = new PathF();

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

            string percentText = isIncreasing ?
                $"{Math.Abs(changePercent):0}%" :
                $"- {Math.Abs(changePercent):0}%";

            float textY = isIncreasing ? Top - 20 : Bottom + 20;

            canvas.FontColor = arrowColor;
            canvas.FontSize = 14;
            var fontFamily = "Bold";
            canvas.Font = new Font(fontFamily);

            canvas.DrawString(percentText, centerX, textY, HorizontalAlignment.Center);

            // Restore canvas state
            canvas.CanvasRestoreState();
        }
    }
}
