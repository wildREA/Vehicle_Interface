namespace Vehicle_Interface
{
    public interface IDriveable
    {
        void Start();
        void Stop();
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            IDriveable car = new Car() { Brand = "Supra" };
            car.Start();
            car.Stop();
            IDriveable motorcycle = new Motorcycle() { Brand = "Honda" };
            motorcycle.Start();
            motorcycle.Stop();
        }
    }
    public class Vehicle
    {
        required public string Brand { get; set; }

        public void Start()
        {
            Console.WriteLine($"Something happened.");
        }
        public void Stop()
        {
            Console.WriteLine($"Something happened.");
        }
    }
}
