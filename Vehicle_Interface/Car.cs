using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_Interface
{
    public class Car : Vehicle, IDriveable
    {
        public new void Start()
        {
            Console.WriteLine($"Car: The {Brand} is starting.");
        }
        
        public new void Stop()
        {
            Console.WriteLine($"Car: The {Brand} is stopping.");
        }
    }
}
