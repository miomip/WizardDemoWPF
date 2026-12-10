namespace Demo.MVVM.ViewModels;

public sealed class WizardPath(string title, string description, Func<IReadOnlyList<IWizardStep>> createSteps)
{
    private readonly Func<IReadOnlyList<IWizardStep>> _createSteps = createSteps ?? throw new ArgumentNullException(nameof(createSteps));

    public string Title { get; } = title;
    public string Description { get; } = description;

    public IReadOnlyList<IWizardStep> CreateSteps()
    {
        var steps = _createSteps() ?? throw new InvalidOperationException("A wizard path must provide steps.");
        return steps.Count == 0 ? throw new InvalidOperationException("A wizard path must contain at least one step.") : steps;
    }
}