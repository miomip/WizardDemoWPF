namespace Demo.MVVM.ViewModels;

public class PathSelectionStepViewModel : ViewModelBase, IWizardStep
{
    public PathSelectionStepViewModel(IEnumerable<WizardPath> paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        Paths = paths.ToList().AsReadOnly();
        if (Paths.Count == 0)
        {
            throw new ArgumentException("At least one wizard path is required.", nameof(paths));
        }

        SelectedPath = Paths[0];
    }

    public string Title => "Choose a setup path";
    public IReadOnlyList<WizardPath> Paths { get; }

    public WizardPath? SelectedPath
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public event EventHandler? SelectionChanged;
}