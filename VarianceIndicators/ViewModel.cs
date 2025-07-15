
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace VarianceIndicators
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
            AddDataPoint(new DateTime(2020, 1, 1), 2.02);
            AddDataPoint(new DateTime(2022, 1, 1), 4.38);
            AddDataPoint(new DateTime(2024, 1, 1), 3.18);

            // Process data to calculate variance between points
            ProcessData();
        }

        private void AddDataPoint(DateTime year, double value)
        {
            Data.Add(new ChartDataModel
            {
                Year = year,
                YValue = value,
                // Initialize to same value - will be updated later
                Low = value,
                High = value
            });
        }

        private void ProcessData()
        {
            // Skip processing if we have 0 or 1 data points
            if (Data.Count <= 1) return;

            // For each point (except last), set high value to next point's value
            for (int i = 0; i < Data.Count - 1; i++)
            {
                Data[i].Low = Data[i].YValue;    
                Data[i].High = Data[i + 1].YValue;  
            }
        }
    }

}


