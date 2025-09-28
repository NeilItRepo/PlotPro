using Plot.Application.Services;   // IAppState
using Plot.Domain.Events;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Threading;

namespace Plot.Modules.Input.ViewModels
{
    // Keep this enum in one place in your solution. If you’ve moved it to Domain, remove this copy.
   
    public sealed class InputViewModel : BindableBase, INotifyDataErrorInfo
    {
        private readonly IEventAggregator _ea;
        private readonly IAppState _appState;
        private readonly IPluginCatalog _catalog;
        private readonly DispatcherTimer _debounce = new() { Interval = TimeSpan.FromMilliseconds(250) };
        private readonly Dictionary<string, List<string>> _errors = new();
        private readonly IAppLogger _log;

        //public ObservableCollection<PluginDescriptor> AvailableFunctions { get; } = new();
        public InputViewModel(IAppLoggerFactory logFactory, IEventAggregator ea, IAppState appState, IPluginCatalog catalog)
        {
            _ea = ea; _appState = appState; _catalog = catalog;
            _log = logFactory.Create<InputViewModel>();
            _log.Info("InputViewModel constructed");

            RefreshPlugins();

            SelectedFunctionId ??= AvailableFunctions.Select(p => p.Id).FirstOrDefault();

            _debounce.Tick += (_, __) =>
            {
                _debounce.Stop();
                if (LiveUpdateEnabled && !HasErrors) PublishPlot();
            };

            SubmitCommand = new DelegateCommand(PublishPlot, () => !HasErrors && !string.IsNullOrWhiteSpace(SelectedFunctionId))
                            .ObservesProperty(() => HasErrors)
                            .ObservesProperty(() => SelectedFunctionId);

            RefreshPluginsCommand = new DelegateCommand(RefreshPlugins);

            // seed state
            PushState();

            // load saved config → apply + push
            _ea.GetEvent<ApplyInputStateEvent>().Subscribe(s =>
            {
                Amplitude = s.Amplitude; PhaseDeg = s.PhaseDeg; Frequency = s.Frequency;
                XMin = s.XMin; XMax = s.XMax; SelectedFunctionId = s.PluginId;
                ValidateAll();
                PushState();
                ScheduleLivePlot();
            }, ThreadOption.PublisherThread, true);

            // provide state on request (exit save)
            _ea.GetEvent<InputStateRequestEvent>()
               .Subscribe(cb => cb?.Invoke(CurrentState()), ThreadOption.PublisherThread, true);

            ValidateAll();
            _log.Info($"InputViewModel completed.");
        }

        public InputViewModel(IPluginCatalog catalog, EventAggregator ea)
        {
            _catalog = catalog;
            _ea = ea;
        }

        private void PublishPlot()
        {
            if (HasErrors || string.IsNullOrWhiteSpace(SelectedFunctionId)) return;
            _ea.GetEvent<PlotRequestEvent>().Publish(
                new PlotRequest(SelectedFunctionId!, Amplitude, PhaseDeg, Frequency, XMin, XMax));
            PushState();
        }

        private void RefreshPlugins()
        {
            _catalog.Refresh();
            AvailableFunctions.Clear();
            foreach (var d in _catalog.List().OrderBy(d => d.DisplayName))
                AvailableFunctions.Add(d);
            if (string.IsNullOrWhiteSpace(SelectedFunctionId))
                SelectedFunctionId ??= AvailableFunctions.Select(p => p.Id).FirstOrDefault();
        }

        private void ScheduleLivePlot()
        {
            if (!LiveUpdateEnabled) return;
            _debounce.Stop();
            _debounce.Start();
        }

        // ---------------- INotifyDataErrorInfo ----------------
        public bool HasErrors => _errors.Values.Any(list => list.Count > 0);
        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;
        public IEnumerable GetErrors(string? propertyName)
            => string.IsNullOrEmpty(propertyName) ? _errors.SelectMany(kv => kv.Value) :
               (_errors.TryGetValue(propertyName, out var list) ? list : Enumerable.Empty<string>());

        private void ValidateAll()
        {
            Validate(nameof(Amplitude));
            Validate(nameof(PhaseDeg));
            Validate(nameof(Frequency));
            Validate(nameof(XMin));
            Validate(nameof(XMax));
        }

        private void Validate(string propertyName)
        {
            List<string> errs = new();
            switch (propertyName)
            {
                case nameof(Amplitude):
                    if (double.IsNaN(Amplitude) || double.IsInfinity(Amplitude)) errs.Add("Amplitude must be a number.");
                    if (Amplitude < AMP_MIN || Amplitude > AMP_MAX) errs.Add($"Amplitude must be in [{AMP_MIN}, {AMP_MAX}].");
                    break;
                case nameof(PhaseDeg):
                    if (double.IsNaN(PhaseDeg) || double.IsInfinity(PhaseDeg)) errs.Add("Phase must be a number.");
                    if (PhaseDeg < PHASE_MIN || PhaseDeg > PHASE_MAX) errs.Add($"Phase must be in [{PHASE_MIN}, {PHASE_MAX}] degrees.");
                    break;
                case nameof(Frequency):
                    if (double.IsNaN(Frequency) || double.IsInfinity(Frequency)) errs.Add("Frequency must be a number.");
                    if (Frequency < FREQ_MIN || Frequency > FREQ_MAX) errs.Add($"Frequency must be in [{FREQ_MIN}, {FREQ_MAX}].");
                    break;
                case nameof(XMin):
                case nameof(XMax):
                    if (double.IsNaN(XMin) || double.IsInfinity(XMin)) errs.Add("XMin must be a number.");
                    if (double.IsNaN(XMax) || double.IsInfinity(XMax)) errs.Add("XMax must be a number.");
                    if (XMin < RANGE_MIN || XMin > RANGE_MAX) errs.Add($"XMin must be in [{RANGE_MIN}, {RANGE_MAX}].");
                    if (XMax < RANGE_MIN || XMax > RANGE_MAX) errs.Add($"XMax must be in [{RANGE_MIN}, {RANGE_MAX}].");
                    if (XMax <= XMin) errs.Add("XMax must be greater than XMin.");
                    break;
            }
            SetErrors(propertyName, errs);
        }

        private void SetErrors(string propertyName, List<string> messages)
        {
            bool changed = false;
            if (!_errors.TryGetValue(propertyName, out var existing))
            {
                if (messages.Count > 0) { _errors[propertyName] = messages; changed = true; }
            }
            else
            {
                if (!existing.SequenceEqual(messages)) { _errors[propertyName] = messages; changed = true; }
            }

            if (changed) ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }  

        // Validation limits (tune as needed)
        private const double AMP_MIN = -1_000, AMP_MAX = 1_000;
        private const double PHASE_MIN = -360, PHASE_MAX = 360;
        private const double FREQ_MIN = 0, FREQ_MAX = 10_000;
        private const double RANGE_MIN = -1_000_000, RANGE_MAX = 1_000_000;

        public ObservableCollection<PluginDescriptor> AvailableFunctions { get; } = new();

        private string? _selectedFunctionId;
        public string? SelectedFunctionId
        {
            get => _selectedFunctionId;
            set { if (SetProperty(ref _selectedFunctionId, value)) { PushState(); ScheduleLivePlot(); } }
        }

        private double _amplitude = 1;
        public double Amplitude
        {
            get => _amplitude;
            set { if (SetProperty(ref _amplitude, value)) { Validate(nameof(Amplitude)); PushState(); ScheduleLivePlot(); } }
        }

        private double _phaseDeg = 0;
        public double PhaseDeg
        {
            get => _phaseDeg;
            set { if (SetProperty(ref _phaseDeg, value)) { Validate(nameof(PhaseDeg)); PushState(); ScheduleLivePlot(); } }
        }

        private double _frequency = 1;
        public double Frequency
        {
            get => _frequency;
            set { if (SetProperty(ref _frequency, value)) { Validate(nameof(Frequency)); PushState(); ScheduleLivePlot(); } }
        }

        private double _xMin = -10;
        public double XMin
        {
            get => _xMin;
            set { if (SetProperty(ref _xMin, value)) { Validate(nameof(XMin)); Validate(nameof(XMax)); PushState(); ScheduleLivePlot(); } }
        }

        private double _xMax = 10;
        public double XMax
        {
            get => _xMax;
            set { if (SetProperty(ref _xMax, value)) { Validate(nameof(XMax)); Validate(nameof(XMin)); PushState(); ScheduleLivePlot(); } }
        }

        private bool _liveUpdateEnabled = true;
        public bool LiveUpdateEnabled
        {
            get => _liveUpdateEnabled;
            set { if (SetProperty(ref _liveUpdateEnabled, value)) ScheduleLivePlot(); }
        }

        public DelegateCommand SubmitCommand { get; }
        public DelegateCommand RefreshPluginsCommand { get; }        

        // ---------------- Helpers ----------------
        private void PushState() => _appState.LastInput = CurrentState();

        private InputState CurrentState() =>
            new InputState(Amplitude, PhaseDeg, Frequency, XMin, XMax, SelectedFunctionId ?? "sin");

    }
}
