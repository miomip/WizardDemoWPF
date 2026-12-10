using System.Windows;
using System.Windows.Input;
using Demo.MVVM.ViewModels;

namespace Demo.MVVM;

public class WizardFlowViewModel : ViewModelBase
{
    private readonly string _applicationName;
    private readonly List<IWizardStep> _steps;
    private readonly PathSelectionStepViewModel _pathSelection;
    private int _currentIndex = 0;

    public WizardFlowViewModel(string applicationName) : this(CreateDefaultPaths(), applicationName)
    {
    }

    private WizardFlowViewModel(IEnumerable<WizardPath> paths, string applicationName)
    {
        _applicationName = applicationName ?? throw new ArgumentNullException(nameof(applicationName));
        _pathSelection = new PathSelectionStepViewModel(paths);
        _pathSelection.SelectionChanged += (_, _) => UpdateStepsForSelectedPath();
        _steps = new List<IWizardStep>
        {
            _pathSelection
        };

        BackCommand = new RelayCommand(_ => GoBack(), _ => CanGoBack);
        NextCommand = new RelayCommand(_ => GoNext(), _ => CanGoNext);
        FinishCommand = new RelayCommand(_ => Finish(), _ => IsLastStep);
        GoToStartCommand = new RelayCommand(_ => GoToStart(), _ => _currentIndex > 0);

        UpdateStepsForSelectedPath();
    }

    private static IEnumerable<WizardPath> CreateDefaultPaths()
    {
        return
        [
            new WizardPath(
                "Full setup",
                "Choose a project name and configure the optional features.",
                () =>
                {
                    var welcome = new WelcomeStepViewModel();
                    var options = new OptionsStepViewModel();
                    return new IWizardStep[]
                    {
                        welcome,
                        options,
                        new SummaryStepViewModel(welcome, options)
                    };
                }),
            new WizardPath(
                "Quick setup",
                "Choose a project name and continue with the default options.",
                () =>
                {
                    var welcome = new WelcomeStepViewModel();
                    var options = new OptionsStepViewModel();
                    return new IWizardStep[]
                    {
                        welcome,
                        new SummaryStepViewModel(welcome, options)
                    };
                }),
            new WizardPath(
                "Third",
                "Choose a project name and continue with the default options.",
                () =>
                {
                    var welcome = new WelcomeStepViewModel();
                    var options = new OptionsStepViewModel();
                    return new IWizardStep[]
                    {
                        welcome,
                        options,
                        new SummaryStepViewModel(welcome, options)
                    };
                })
        ];
    }

    public int TotalSteps => _steps.Count;

    public int CurrentStep
    {
        get;
        private set => SetProperty(ref field, value);
    } = 1;

    public IWizardStep CurrentView
    {
        get;
        private set => SetProperty(ref field, value);
    } = null!;

    public bool CanGoBack
    {
        get;
        private set => SetProperty(ref field, value);
    }

    public bool CanGoNext
    {
        get;
        private set => SetProperty(ref field, value);
    }

    public bool IsLastStep
    {
        get;
        private set => SetProperty(ref field, value);
    }

    public ICommand BackCommand { get; }
    public ICommand NextCommand { get; }
    public ICommand FinishCommand { get; }
    public ICommand GoToStartCommand { get; }

    private void GoBack()
    {
        if (!CanGoBack) return;
        _currentIndex--;
        UpdateStepState();
    }

    private void UpdateStepsForSelectedPath()
    {
        if (_currentIndex != 0)
        {
            return;
        }

        _steps.Clear();
        _steps.Add(_pathSelection);
        if (_pathSelection.SelectedPath is { } selectedPath)
        {
            _steps.AddRange(selectedPath.CreateSteps());
        }

        OnPropertyChanged(nameof(TotalSteps));
        UpdateStepState();
    }

    private void GoNext()
    {
        if (!CanGoNext) return;

        if (_currentIndex == 0)
        {
            _steps.RemoveRange(1, _steps.Count - 1);
            _steps.AddRange(_pathSelection.SelectedPath!.CreateSteps());
            OnPropertyChanged(nameof(TotalSteps));
        }

        _currentIndex++;
        UpdateStepState();
    }

    private void GoToStart()
    {
        _currentIndex = 0;
        UpdateStepState();
    }

    private void Finish()
    {
        MessageBox.Show("Wizard completed!", _applicationName, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void UpdateStepState()
    {
        CurrentView = _steps[_currentIndex];
        CurrentStep = _currentIndex + 1;
        CanGoBack = _currentIndex > 0;
        IsLastStep = CanGoBack && _currentIndex == _steps.Count - 1;
        CanGoNext = !IsLastStep && (CanGoBack || _pathSelection.SelectedPath is not null);
        CommandManager.InvalidateRequerySuggested();
    }
}