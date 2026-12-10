namespace Demo.MVVM.ViewModels;

public class WelcomeStepViewModel : ViewModelBase, IWizardStep
{
    public string Title => "Welcome";

    private string _projectName = "My Wizard Project";
    public string ProjectName
    {
        get => _projectName;
        set => SetProperty(ref _projectName, value);
    }
}