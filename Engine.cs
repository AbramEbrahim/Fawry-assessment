using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fawry_assessment
{
    public abstract class Engine
    {
        protected int speed;
        public abstract void Increase();
        public abstract void Decrease();
        public abstract void UpdateSpeed(int carSpeed);

    }

    public class Gas_Engine : Engine
    {
        public override void Increase()
        {
            speed++;
        }

        public override void Decrease()
        {
            if (speed > 0) speed--;
        }

        public override void UpdateSpeed(int carSpeed)
        {
            speed = carSpeed;
        }
    }


    public class Electric_Engine : Engine
    {
        public override void Increase()
        {
            speed++;
        }

        public override void Decrease()
        {
            if (speed > 0) speed--;
        }

        public override void UpdateSpeed(int carSpeed)
        {
            speed = carSpeed;
        }
    }


    public class Hybrid_Engine : Engine
    {
        private Gas_Engine gas = new Gas_Engine();
        private Electric_Engine electric = new Electric_Engine();
        private Engine activeEngine;

        public override void UpdateSpeed(int carSpeed)
        {
            speed = carSpeed;

            if (carSpeed < 50)
            {
                activeEngine = electric;
            }
            else
            {
                activeEngine = gas;
            }

            activeEngine.UpdateSpeed(carSpeed);
        }

        public override void Increase()
        {
            activeEngine?.Increase();
        }

        public override void Decrease()
        {
            activeEngine?.Decrease();
        }
    }
}
