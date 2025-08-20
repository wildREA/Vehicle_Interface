using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_Interface
{
    internal class Motorcycle : Vehicle, IDriveable
    {
        public new void Start()
        {
            Console.WriteLine($"Motorcycle: The {Brand} is starting.");
        }
        public new void Stop()
        {
            Console.WriteLine($"Motorcycle: The {Brand} is stopping.");
        }
    }
}
