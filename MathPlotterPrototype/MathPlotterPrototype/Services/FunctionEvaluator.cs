using System;

namespace MathPlotterPrototype.Services
{

    public static class FunctionEvaluator
    {
        public static double Evaluate(string functionType, double x)
        {
            if (functionType == "Sin")
                return Math.Sin(x);
            else if (functionType == "Cos")
                return Math.Cos(x);
            else if (functionType == "Sinc")
                return x == 0 ? 1 : Math.Sin(x) / x;
            else
                return 0;

        }
    }
}


