namespace Demo.MVVM.ViewModels;

public class SummaryStepViewModel(WelcomeStepViewModel welcome, OptionsStepViewModel options) : ViewModelBase, IWizardStep
{
    public string Title => "Summary";
    public string ProjectName => welcome.ProjectName;
    public bool EnableLogging => options.EnableLogging;
}