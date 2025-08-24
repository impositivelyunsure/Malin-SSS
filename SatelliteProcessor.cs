using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galileo6;

namespace Malin_SSS
{
    public class SatelliteProcessor
    {
        public LinkedList<double> sensorAdataLL = new LinkedList<double>();
        public LinkedList<double> sensorBdataLL = new LinkedList<double>();

        public void InsertionSort(LinkedList<double> list)
        {
            var current = list.First.Next;

            while (current != null)
            {
                var keyNode = current;
                var compare = current.Previous;

                while (compare != null && compare.Value > keyNode.Value)
                {
                    compare = compare.Previous;
                }

                var next = current.Next;

                if (compare != current.Previous)
                {
                    list.Remove(keyNode);
                }
                if (compare == null)
                {
                    list.AddFirst(keyNode);
                }
                else
                {
                    list.AddAfter(compare, keyNode);
                }
                current = next;
            }
        }

        public void SelectionSort(LinkedList<double> list)
        {
            //neat workaround without requiring you to pass the head node through
            for (var current = list.First; current != null; current = current.Next)
            {
                var min = current;

                for (var comparer = current.Next; comparer != null; comparer = comparer.Next)
                {
                    if (comparer.Value < min.Value)
                    {
                        min = comparer;
                    }
                }

                if (min != current)
                {
                    double temp = current.Value;
                    current.Value = min.Value;
                    min.Value = temp;
                }
            }
        }

        public int RecursiveSearch(LinkedList<double> list, int value)
        {
            return 0;
        }

        public int IterativeSearch(LinkedList<double> list, int value)
        {

            return 0;
        }

        public void LoadData(double mu, double sigma)
        {
            if (sensorAdataLL.First != null && sensorAdataLL.First != null)
            {
                this.sensorAdataLL.Clear();
                this.sensorBdataLL.Clear();
            }

            ReadData temp = new ReadData();

            for (int i = 0; i < 400; i++)
            {
                double node = temp.SensorA(mu, sigma);
                double node2 = temp.SensorB(mu, sigma);
                this.sensorAdataLL.AddLast(node);
                this.sensorBdataLL.AddLast(node2);
            }
        }


    }
}
