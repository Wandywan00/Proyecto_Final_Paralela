namespace Proyecto_Final
{
    public struct SimStats
    {
        public long Count;
        public double SumSeconds;
        public double MinSeconds;
        public double MaxSeconds;
        public long UnderOrEqual30Min; // Entregas <= 1800 segundos (30 min)
        public long Over45Min;         // Entregas > 2700 segundos (45 min)

        public double AverageSeconds => Count > 0 ? SumSeconds / Count : 0.0;
        public double PctUnderOrEqual30Min => Count > 0 ? (UnderOrEqual30Min * 100.0) / Count : 0.0;
        public double PctOver45Min => Count > 0 ? (Over45Min * 100.0) / Count : 0.0;

        public static SimStats CreateInitial() => new SimStats
        {
            Count = 0,
            SumSeconds = 0.0,
            MinSeconds = double.MaxValue,
            MaxSeconds = double.MinValue,
            UnderOrEqual30Min = 0,
            Over45Min = 0
        };

        public void RegistrarEntrega(double segundos)
        {
            Count++;
            SumSeconds += segundos;

            if (segundos < MinSeconds) MinSeconds = segundos;
            if (segundos > MaxSeconds) MaxSeconds = segundos;

            if (segundos <= 1800.0) UnderOrEqual30Min++;
            if (segundos > 2700.0) Over45Min++;
        }
    }
}