
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace DualBarChartDemo
{
    public class ChartViewModel
    {
        public ObservableCollection<ChartDataModel> Data { get; set; }

        public ChartViewModel()
        {
            // Create the data collection
            Data = new ObservableCollection<ChartDataModel>();

            AddDataPoint(new DateTime(2014, 1, 1), 4.71);
            AddDataPoint(new DateTime(2016, 1, 1), 2.28);
            AddDataPoint(new DateTime(2018, 1, 1), 3.87);
            AddDataPoint(new DateTime(2020, 1, 1), 2.09);
            AddDataPoint(new DateTime(2022, 1, 1), 4.38);
            AddDataPoint(new DateTime(2024, 1, 1), 2.11);

           

            // Process data to calculate variance between points
            ProcessData();
        }

        private void AddDataPoint(DateTime year, double value)
        {
            Data.Add(new ChartDataModel
            {
                year = year,
                yValue = value,
                // Initialize to same value - will be updated later
                low = value,
                high = value
            });
        }

        private void ProcessData()
        {
            // Skip processing if we have 0 or 1 data points
            if (Data.Count <= 1) return;

            // For each point (except last), set high value to next point's value
            for (int i = 0; i < Data.Count - 1; i++)
            {
                Data[i].low = Data[i].yValue;    
                Data[i].high = Data[i + 1].yValue;  
            }
        }
    }

}


