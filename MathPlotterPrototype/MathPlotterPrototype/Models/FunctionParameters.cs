
namespace MathPlotterPrototype.Models
{

    public class FunctionParameters
    {
        public string FunctionType { get; set; } = "Sin";
        public double Amplitude { get; set; } = 1.0;
        public double Frequency { get; set; } = 1.0;
        public double Phase { get; set; } = 0.0;
        public double RangeStart { get; set; } = -10.0;
        public double RangeEnd { get; set; } = 10.0;
    }

}
