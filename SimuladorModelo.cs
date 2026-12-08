using System;

namespace Proyecto_Final
{
    public static class SimuladorModelo
    {
       
        public static double SimularEntrega(Random rnd)
        {
            double tramo1 = 300.0 + rnd.NextDouble() * 420.0;

            double tramo2 = 600.0 + rnd.NextDouble() * 900.0;

            double tramo3 = 240.0 + rnd.NextDouble() * 660.0;

            double eventoTrafico = rnd.NextDouble();

            if (eventoTrafico < 0.25)
            {
                tramo2 *= 1.35;
                tramo3 *= 1.35;
            }
            else if (eventoTrafico < 0.30)
            {
                tramo2 += 600.0;
            }

            return tramo1 + tramo2 + tramo3;
        }
    }
}