using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Domain.Contracts
{

    /// <summary>
    /// Represents the parameters used to evaluate a mathematical function.
    /// </summary>
    public readonly record struct FunctionParams(double Amplitude, double PhaseDeg, double Frequency);
}
