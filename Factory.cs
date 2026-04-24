using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fawry_assessment
{
    public class Factory
    {
        public static Car CreateCar(string typeCar)
        {
            if (typeCar == "gas")
            {
                return new Car(new Gas_Engine());
            }
            else if (typeCar == "electric")
            {
                return new Car(new Electric_Engine());
            }
            else if (typeCar == "hybrid")
            {
                return new Car(new Hybrid_Engine());
            }
            else
            {
                throw new Exception("Invalid engine type");

            }
        }
    }
}
