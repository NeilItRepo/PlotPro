using Plot.Domain.Events;
using Plot.Domain.Models;

namespace Plot.Application.Services
{

    /// <summary>
    /// Defines the structure for storing application state, including the last input and viewport.
    /// </summary>
    public interface IAppState
    {
        /// <summary>
        /// Gets or sets the last input parameters used in the application.
        /// </summary>
        InputState? LastInput { get; set; }

        /// <summary>
        /// Gets or sets the last viewport settings used for graph rendering.
        /// </summary>
        GraphViewport? LastViewport { get; set; }
    }

    /// <summary>
    /// Represents the current state of the application, including user input and graph viewport.
    /// </summary>
    public sealed class AppState : IAppState
    {
        /// <summary>
        /// Stores the last input parameters used in the application.
        /// </summary>
        public InputState? LastInput { get; set; }

        /// <summary>
        /// Stores the last viewport settings used for graph rendering.
        /// </summary>
        public GraphViewport? LastViewport { get; set; }
    }

}
