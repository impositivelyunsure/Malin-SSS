using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Malin_SSS
{
    
    public partial class MainWindow : Window
    {
        SatelliteProcessor processorObj = new SatelliteProcessor();
        public MainWindow()
        {
            InitializeComponent();

        }

        private void btnLoadSensorData_Click(object sender, RoutedEventArgs e)
        {
            processorObj.LoadData((double)nBSigma.Value, (double)nBMu.Value);
            DisplaySensorListView();
            DisplaySensorA();
            DisplaySensorB();
        }

        private void btnSearchSensorAIterative_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSearchSensorARecursive_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSortSensorASelection_Click(object sender, RoutedEventArgs e)
        {
            processorObj.SelectionSort(processorObj.sensorAdataLL);
            DisplaySensorA();
        }

        private void btnSortSensorAInsertion_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSearchSensorBIterative_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSearchSensorBRecursive_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSortSensorBSelection_Click(object sender, RoutedEventArgs e)
        {
            processorObj.SelectionSort(processorObj.sensorBdataLL);
            DisplaySensorB();
        }

        private void btnSortSensorBInsertion_Click(object sender, RoutedEventArgs e)
        {

        }

        public void DisplaySensorA()
        {
            lstBoxSensorA.Items.Clear();

            foreach (var value in processorObj.sensorAdataLL)
            {
                lstBoxSensorA.Items.Add(value);
            }
        }
        public void DisplaySensorB()
        {
            lstBoxSensorB.Items.Clear();

            foreach (var value in processorObj.sensorBdataLL)
            {
                lstBoxSensorB.Items.Add(value);
            }

        }

        public void DisplaySensorListView()
        {
            lstViewSensors.ItemsSource = null;

            var sensorAnode = processorObj.sensorAdataLL.First;
            var sensorBnode = processorObj.sensorBdataLL.First;

            var rows = new List<SatelliteRow>();

            while (sensorAnode != null && sensorBnode != null)
            {
                rows.Add(new SatelliteRow
                {
                    SensorAColumn = sensorAnode.Value,
                    SensorBColumn = sensorBnode.Value
                });
                sensorAnode = sensorAnode.Next;
                sensorBnode = sensorBnode.Next;
            }

            lstViewSensors.ItemsSource = rows;
        }
    }
}