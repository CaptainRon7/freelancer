using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FreelancePlatform.App.Services;

namespace FreelancePlatform.App.ViewModels;

public partial class ShellViewModel : ViewModelBase
{
    private readonly AppServices _services;

    [ObservableProperty]
    private ViewModelBase? currentView;

    public ShellViewModel(AppServices services)
    {
        _services = services;
        CurrentView = new LoginViewModel(_services, this);
    }

    [RelayCommand]
    private void NavigateToLogin() => CurrentView = new LoginViewModel(_services, this);

    [RelayCommand]
    private void NavigateToRegister() => CurrentView = new RegisterViewModel(_services, this);

    public void NavigateToRoleHome(Guid userId, Core.Models.Role role)
    {
        CurrentView = role == Core.Models.Role.Freelancer
            ? new FreelancerHomeViewModel(_services, this, userId)
            : new ClientHomeViewModel(_services, this, userId);
    }
}
