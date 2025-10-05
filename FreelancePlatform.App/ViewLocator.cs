using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using FreelancePlatform.App.ViewModels;
using FreelancePlatform.App.Views;

namespace FreelancePlatform.App;

public class ViewLocator : IDataTemplate
{
    public Control Build(object? data)
    {
        return data switch
        {
            LoginViewModel => new LoginView(),
            RegisterViewModel => new RegisterView(),
            FreelancerHomeViewModel => new FreelancerHomeView(),
            ClientHomeViewModel => new ClientHomeView(),
            _ => new TextBlock { Text = "Not Found: " + data?.GetType().FullName }
        };
    }

    public bool Match(object? data) => data is ViewModelBase;
}
