using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Domain.Contracts
{

    // <summary>
    /// Represents the visual styling for plotting a function, including color, line thickness, and dash pattern.
    /// </summary>
    public readonly record struct FunctionStyle(string ColorHex, double Thickness = 2.0, string? Dash = null);
}
