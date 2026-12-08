using System;

namespace Proyecto_Final
{
    public static class MotorSecuencial
    {
        public static SimStats Ejecutar(int cantidadSimulaciones, int seed)
        {
            Random rnd = new Random(seed);

            SimStats estadisticas = SimStats.CreateInitial();

            for (int i = 0; i < cantidadSimulaciones; i++)
            {
                double tiempoEntrega = SimuladorModelo.SimularEntrega(rnd);
                estadisticas.RegistrarEntrega(tiempoEntrega);
            }

            return estadisticas;
        }
    }
}