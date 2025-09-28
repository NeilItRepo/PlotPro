using Prism.Events;
using Plot.Domain.Events;
using Plot.Domain.Models;

namespace Plot.Application.Services
{

    /// <summary>
    /// Defines methods for saving the application's last-used state.
    /// </summary>
    public interface IStatePersistence
    {

        /// <summary>
        /// Saves the last-used application state Asynchronously.
        /// </summary>
        Task SaveLastAsync();

        /// <summary>
        /// Saves the last-used application state Synchronously.
        /// </summary>
        void SaveLastSync();
    }


    /// <summary>
    /// Handles saving the application's last-used input and viewport state.
    /// </summary>
    public sealed class StatePersistence : IStatePersistence
    {
        private readonly IEventAggregator _ea;
        private readonly IConfigService _config;
        private readonly IAppState _appState;


        /// <summary>
        /// Initializes a new instance of the StatePersistence class.
        /// Subscribes to relevant application events to track input and viewport changes.
        /// </summary>
        /// <param name="ea">The event aggregator used for subscribing to application events.</param>
        /// <param name="config">The configuration service used to save state.</param>
        /// <param name="appState">The application state object to store last-used values.</param>
        public StatePersistence(IEventAggregator ea, IConfigService config, IAppState appState)
        {

            _ea = ea;
            _config = config;
            _appState = appState;

            // Subscribe to plot request events to update input state
            _ea.GetEvent<PlotRequestEvent>()
              .Subscribe(OnPlotRequested, ThreadOption.PublisherThread, keepSubscriberReferenceAlive: true);

            // Subscribe to input state application events
            _ea.GetEvent<ApplyInputStateEvent>()
              .Subscribe(s => _appState.LastInput = s, ThreadOption.PublisherThread, keepSubscriberReferenceAlive: true);

            // Subscribe to viewport application events
            _ea.GetEvent<ApplyViewportEvent>()
              .Subscribe(vp => _appState.LastViewport = vp, ThreadOption.PublisherThread, keepSubscriberReferenceAlive: true);
        }


        /// <summary>
        /// Handles plot request events by updating the last input state.
        /// </summary>
        /// <param name="r">The plot request containing input parameters.</param>
        private void OnPlotRequested(PlotRequest r)
        {
            _appState.LastInput = new InputState(r.Amplitude, r.PhaseDeg, r.Frequency, r.XMin, r.XMax, r.PluginId);
        }

        /// <summary>
        /// Saves the last-used application state asynchronously.
        /// </summary>
        public Task SaveLastAsync()
        {
            SaveInternal(false);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Saves the last-used application state synchronously.
        /// </summary>
        public void SaveLastSync()
        {
            SaveInternal(true);
        }


        /// <summary>
        /// Internal method to save the last-used input and viewport state.
        /// </summary>
        /// <param name="sync">Indicates whether to save synchronously or asynchronously.</param>
        private void SaveInternal(bool sync)
        {            
            InputState? s = _appState.LastInput;
            if (s is null)
            {
                try
                {
                    _ea.GetEvent<InputStateRequestEvent>().Publish(v => s = v);
                }
                catch { }
            }
            if (s is null) return; // nothing to save, exit quietly

            var cfg = new PlotConfig
            {
                Amplitude = s.Value.Amplitude,
                Phase = s.Value.PhaseDeg,
                Frequency = s.Value.Frequency,
                XMin = s.Value.XMin,
                XMax = s.Value.XMax,
                PluginId = s.Value.PluginId,
                Viewport = _appState.LastViewport // may be null, that’s OK
            };

            if (sync) 
                _config.SaveSync(cfg);
            else 
                _ = _config.SaveAsync(cfg);
        }
        
    }
}
