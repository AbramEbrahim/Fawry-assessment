namespace Fawry_assessment
{
    internal class Program
    {
        static void Main(string[] args)
        {

           


            Car gasCar = Factory.CreateCar("gas");
            gasCar.Start();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Brake();     
            gasCar.Stop();


            Console.WriteLine("----------***----------");

            Engine electricEngine = new Electric_Engine();
            Car electricCar = new Car(electricEngine);
            electricCar.Start();
            electricCar.Accelerate();
            electricCar.Accelerate();
            electricCar.Brake();     
            electricCar.Stop();

            Console.WriteLine("----------***----------");

            Car car = Factory.CreateCar("hybrid");

            car.Start();

            car.Accelerate();
            car.Accelerate();
            car.Accelerate();

            car.Brake();
            car.Stop();

            car.SetEngine(new Gas_Engine());

            car.Accelerate();
        }
    }
}
