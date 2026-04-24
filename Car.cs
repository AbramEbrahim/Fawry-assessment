using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Fawry_assessment.Engine;


namespace Fawry_assessment
{
    public class Car
    {
        private Engine engine;
        private int speed;

        public Car(Engine engine)
        {
            this.engine = engine;
            speed = 0;
        }

        public void Start()
        {
            speed = 0;
            engine.UpdateSpeed(speed);
            Console.WriteLine("Car started");
        }
        public void Stop()
        {
            speed = 0;
            engine.UpdateSpeed(speed);
            Console.WriteLine("Car stopped");

        }
        public void Accelerate()
        {
            if (speed < 200)
            {
                speed += 20;
                engine.UpdateSpeed(speed);
                Console.WriteLine($"Speed: {speed}");
            }
        }

        public void Brake()
        {
            if (speed > 0)
            {
                speed -= 20;
                if (speed < 0) { speed = 0; }
                engine.UpdateSpeed(speed);
                Console.WriteLine($"Speed: {speed}");
            }
        }

        public void SetEngine(Engine newEngine)
        {
            engine = newEngine;
            engine.UpdateSpeed(speed);
            Console.WriteLine($"Engine replaced to be{ newEngine} ");
        }

    }
}
