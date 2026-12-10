using System.Windows;
using System.Windows.Input;

namespace Demo.MVVM;

public class MainViewmodel : ViewModelBase
{
    public MainViewmodel()
    {
        Wizard = new WizardFlowViewModel(ApplicationName);
        ExitCommand = new RelayCommand(_ => Application.Current.Shutdown());
        TopLeftHelpCommand = new RelayCommand(_ => ShowHelp("Header Help"));
        TopRightHelpCommand = new RelayCommand(_ => ShowHelp("Secondary Header Help"));
    }

    public string ApplicationName => "Wizard Setup";
    public WizardFlowViewModel Wizard { get; }

    public ICommand ExitCommand { get; }
    public ICommand TopLeftHelpCommand { get; }
    public ICommand TopRightHelpCommand { get; }

    private void ShowHelp(string topic)
    {
        MessageBox.Show(topic, "Help", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}