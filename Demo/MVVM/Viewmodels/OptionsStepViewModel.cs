namespace Demo.MVVM.ViewModels;

public class OptionsStepViewModel : ViewModelBase, IWizardStep
{
    public string Title => "Options";

    private bool _enableLogging = true;
    public bool EnableLogging
    {
        get => _enableLogging;
        set => SetProperty(ref _enableLogging, value);
    }
}