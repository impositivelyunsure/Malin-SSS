using System;
using System.Text;
using System.Text.RegularExpressions;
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
            ClearTextBoxes();
        }

        private void btnSearchSensorAIterative_Click(object sender, RoutedEventArgs e)
        {
            int index = processorObj.IterativeSearch(processorObj.sensorAdataLL, double.Parse(txtBoxSearchSensorA.Text));
            lstBoxSensorA.SelectedItems.Clear();
            SelectListBox(index, lstBoxSensorA);
            txtBlockTicksSensorAIterative.Text = processorObj.InsertionSort(processorObj.sensorAdataLL).Ticks.ToString() + "ticks";
        }
           

        private void btnSearchSensorARecursive_Click(object sender, RoutedEventArgs e)
        {
            int index = processorObj.RecursiveSearch(processorObj.sensorAdataLL, double.Parse(txtBoxSearchSensorA.Text));
            lstBoxSensorA.SelectedItems.Clear();
            SelectListBox(index, lstBoxSensorA);
            txtBlockTicksSensorARecursive.Text = processorObj.InsertionSort(processorObj.sensorAdataLL).Ticks.ToString() + "ticks";
        }

        private void btnSortSensorASelection_Click(object sender, RoutedEventArgs e)
        {
            txtBlockSensorASelection.Text = processorObj.SelectionSort(processorObj.sensorAdataLL).TotalMilliseconds.ToString() + "ms";
            DisplaySensorA();
        }

        private void btnSortSensorAInsertion_Click(object sender, RoutedEventArgs e)
        {
            txtBlockSensorAInsertion.Text = processorObj.InsertionSort(processorObj.sensorAdataLL).TotalMilliseconds.ToString() + "ms";
            DisplaySensorA();
        }

        private void btnSearchSensorBIterative_Click(object sender, RoutedEventArgs e)
        {
            int index = processorObj.IterativeSearch(processorObj.sensorBdataLL, double.Parse(txtBoxSearchSensorB.Text));
            lstBoxSensorB.SelectedItems.Clear();
            SelectListBox(index, lstBoxSensorB);
            txtBlockTicksSensorBIterative.Text = processorObj.InsertionSort(processorObj.sensorBdataLL).Ticks.ToString() + "ticks";
        }

        private void btnSearchSensorBRecursive_Click(object sender, RoutedEventArgs e)
        {
            int index = processorObj.RecursiveSearch(processorObj.sensorBdataLL, double.Parse(txtBoxSearchSensorB.Text));
            lstBoxSensorB.SelectedItems.Clear();
            SelectListBox(index, lstBoxSensorB);
            txtBlockTicksSensorBRecursive.Text = processorObj.InsertionSort(processorObj.sensorBdataLL).Ticks.ToString() + "ticks";
        }

        private void btnSortSensorBSelection_Click(object sender, RoutedEventArgs e)
        {
            txtBlockSensorBSelection.Text = processorObj.SelectionSort(processorObj.sensorBdataLL).TotalMilliseconds.ToString() + "ms";
            DisplaySensorB();
        }

        private void btnSortSensorBInsertion_Click(object sender, RoutedEventArgs e)
        {
            txtBlockSensorBInsertion.Text = processorObj.InsertionSort(processorObj.sensorBdataLL).TotalMilliseconds.ToString() + "ms";
            DisplaySensorB();
        }

        public void DisplaySensorA()
        {
            if (lstBoxSensorA.Items.Count > 0)
            {
                lstBoxSensorA.Items.Clear();
            }

            foreach (var value in processorObj.sensorAdataLL)
            {
                lstBoxSensorA.Items.Add(value);
            }
        }
        public void DisplaySensorB()
        {
            if (lstBoxSensorB.Items.Count > 0)
            {
                lstBoxSensorB.Items.Clear();
            }

            foreach (var value in processorObj.sensorBdataLL)
            {
                lstBoxSensorB.Items.Add(value);
            }
        }

        public void DisplaySensorListView()
        {
            // Items.Clear gives me an error for some reason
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

        public void ClearTextBoxes()
        {
            txtBlockSensorASelection.Text = "";
            txtBlockSensorAInsertion.Text = "";
            txtBlockSensorBSelection.Text = "";
            txtBlockSensorBInsertion.Text = "";
            txtBlockTicksSensorAIterative.Text = "";
            txtBlockTicksSensorBIterative.Text = "";
            txtBoxSearchSensorA.Text = "";
            txtBoxSearchSensorB.Text = "";
        }

        // Method to select the index on the list box, and the 2 indexes above and below.
        public void SelectListBox(int index, ListBox listBox)
        {
            if (index >= 0 && index < listBox.Items.Count)
            {
                listBox.SelectedItems.Add(listBox.Items[index + 1]);
                listBox.SelectedItems.Add(listBox.Items[index + 2]);
                listBox.SelectedItems.Add(listBox.Items[index]);
                listBox.SelectedItems.Add(listBox.Items[index - 1]);
                listBox.SelectedItems.Add(listBox.Items[index - 2]);
            }
        }

        // Basic regex checker for sensor A text box input
        private void txtBoxSearchSensorA_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex allowedChars = new Regex(@"^[0-9+\-\.]+$"); // allows digits, +, -, .
            e.Handled = !allowedChars.IsMatch(e.Text);
        }

        // Basic regex checker for sensor B text box input
        private void txtBoxSearchSensorB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex allowedChars = new Regex(@"^[0-9+\-\.]+$"); // allows digits, +, -, .
            e.Handled = !allowedChars.IsMatch(e.Text);
        }
    }
}