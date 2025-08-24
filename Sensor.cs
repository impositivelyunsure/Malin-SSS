using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malin_SSS
{
    public class Sensor
    {
        double rawData { get; set; }
        public Sensor(double rawData)
        {
            this.rawData = rawData;
        }
    }
}
