using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FreelancePlatform.App.Services;
using FreelancePlatform.Core.Services;

namespace FreelancePlatform.App.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly AppServices _services;
    private readonly ShellViewModel _shell;

    [ObservableProperty] private string username = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private string? errorMessage;

    public IRelayCommand NavigateToRegisterCommand { get; }

    public LoginViewModel(AppServices services, ShellViewModel shell)
    {
        _services = services;
        _shell = shell;
        NavigateToRegisterCommand = new RelayCommand(() => _shell.NavigateToRegisterCommand.Execute(null));
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = null;
        var result = await _services.Auth.LoginAsync(Username, Password);
        if (!result.Success)
        {
            ErrorMessage = result.Error;
            return;
        }
        _shell.NavigateToRoleHome(result.Value!.Id, result.Value.Role);
    }
}
