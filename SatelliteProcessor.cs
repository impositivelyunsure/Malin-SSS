using Galileo6;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malin_SSS
{
    public class SatelliteProcessor
    {
        public LinkedList<double> sensorAdataLL = new LinkedList<double>();
        public LinkedList<double> sensorBdataLL = new LinkedList<double>();




        // Method for performing insertion sort
        // Returns the time it took to perform the sort
        public TimeSpan InsertionSort(LinkedList<double> list)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            if (list == null || list.First == null || list.First.Next == null)
                return stopwatch.Elapsed;

            var current = list.First.Next;

            while (current != null)
            {
                var compare = current.Previous;
                var key = current.Value;

                while (compare != null && compare.Value > key)
                {
                    compare.Next.Value = compare.Value; // Shift value forward
                    compare = compare.Previous;
                }

                if (compare == null)
                {
                    list.First.Value = key;
                }
                else
                {
                    compare.Next.Value = key;
                }

                current = current.Next;
            }

            stopwatch.Stop();
            return stopwatch.Elapsed;
        }

        // Method for performing selection sort
        // Returns the time it took to perform the sort
        public TimeSpan SelectionSort(LinkedList<double> list)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            //neat workaround without requiring you to pass through the head node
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
            stopwatch.Stop();
            return stopwatch.Elapsed;
        }

         //return the 2 above, and below
        public int RecursiveSearch(LinkedList<double> list, double value)
        {
            int low = 0, high = list.Count - 1;

            // while we havent searched the entire list
            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                var midNode = GetNodeAt(list, mid); // get mid node

                // if the mid node is null, return -1
                if (midNode == null)
                {
                    return -1;
                }

                // if the mid node contains the specified value, return mid index
                if (midNode.Value == value)
                {
                    return mid;
                }

                // if the mid nodes value is less than the value being searched for, that means it is being stored in the side of the list that has smaller values,
                // so ignore the bigger half, split the smallers side and begin searching from there.
                if (midNode.Value < value)
                {
                    low = mid + 1;
                }
                // else if the mid nodes value is higher than the value being searched for, that means it is being stored in the side of the list that has bigger values,
                // so ignore the smaller half, split the biggers side and begin searching from there.
                else
                {
                    high = mid - 1;
                }
            }
            return -1;
        }




        public int IterativeSearch(LinkedList<double> list, double  value)
        {
            int index = 0;
            var current = list.First;

            while (current != null)
            {
                if (current.Value == value)
                {
                    return index; 
                }

                current = current.Next;
                index++;
            }

            return -1; 
        }

        public void LoadData(double mu, double sigma)
        {
            // if the sensors are not empty, empty them.
            if (sensorAdataLL.First != null && sensorBdataLL.First != null)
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

        // Method to find the node at the index
        // This exists because you cannot directly index linked lists like arr[mid].
        public LinkedListNode<double> GetNodeAt(LinkedList<double> list, int index)
        {
            var node = list.First;
            for (int i = 0; i < index; i++)
            {
                if (node == null)
                {
                    return null;
                }
                node = node.Next;
            }
            return node;
        }


        // This is here just to meet assessment requirements. This is redundant and is not used.
        public int NumberOfNodes(LinkedList<double> list)
        {
            int num = list.Count;
            return num;
        }
    }
}
