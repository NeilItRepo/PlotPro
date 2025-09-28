using Prism.Events;
using Plot.Domain.Models;

namespace Plot.Domain.Events
{
    /// <summary>
    /// Represents the input parameters used to evaluate and plot a function.
    /// </summary>
    public readonly record struct InputState(
        double Amplitude, double PhaseDeg, double Frequency, double XMin, double XMax, string PluginId);

    /// <summary>
    /// Represents a request to plot a function with specific parameters.
    /// </summary>
    public readonly record struct PlotRequest(
        string PluginId, double Amplitude, double PhaseDeg, double Frequency, double XMin, double XMax);

    /// <summary>
    /// Event used to publish a plot request.
    /// </summary>
    public sealed class PlotRequestEvent : PubSubEvent<PlotRequest> { }

    /// <summary>
    /// Event used to apply an input state to the application.
    /// </summary>
    public sealed class ApplyInputStateEvent : PubSubEvent<InputState> { }

    /// <summary>
    /// Event used to request the current input state from subscribers.
    /// </summar
    public sealed class InputStateRequestEvent : PubSubEvent<System.Action<InputState?>> { }

    /// <summary>
    /// Event used to apply or update the graph viewport.
    /// </summary>
    public sealed class ApplyViewportEvent : PubSubEvent<GraphViewport?> { }
}
