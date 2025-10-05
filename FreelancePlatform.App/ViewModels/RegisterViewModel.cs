using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FreelancePlatform.App.Services;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.App.ViewModels;

public partial class RegisterViewModel : ViewModelBase
{
    private readonly AppServices _services;
    private readonly ShellViewModel _shell;

    [ObservableProperty] private string username = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private string confirmPassword = string.Empty;
    [ObservableProperty] private Role selectedRole = Role.Freelancer;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? successMessage;
    public Role[] Roles { get; } = new[] { Role.Freelancer, Role.Client };

    public IRelayCommand NavigateToLoginCommand { get; }

    public RegisterViewModel(AppServices services, ShellViewModel shell)
    {
        _services = services;
        _shell = shell;
        NavigateToLoginCommand = new RelayCommand(() => _shell.NavigateToLoginCommand.Execute(null));
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        ErrorMessage = null; SuccessMessage = null;
        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Passwords do not match.";
            return;
        }
        var result = await _services.Auth.RegisterAsync(Username, Password, SelectedRole);
        if (!result.Success)
        {
            ErrorMessage = result.Error;
            return;
        }
        SuccessMessage = "Account created. You can log in now.";
    }
}
