using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FreelancePlatform.App.Services;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.App.ViewModels;

public partial class ClientHomeViewModel : ViewModelBase
{
    private readonly AppServices _services;
    private readonly ShellViewModel _shell;
    private readonly Guid _userId;

    [ObservableProperty] private string header = "Client Dashboard";

    public ObservableCollection<Project> MyProjects { get; } = new();
    public ObservableCollection<Bid> SelectedProjectBids { get; } = new();

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private decimal budget;
    [ObservableProperty] private DateTime? deadline;
    [ObservableProperty] private string requiredSkillsCsv = string.Empty;
    [ObservableProperty] private string? message;
    [ObservableProperty] private Project? selectedProject;
    [ObservableProperty] private Bid? selectedBid;

    public ClientHomeViewModel(AppServices services, ShellViewModel shell, Guid userId)
    {
        _services = services;
        _shell = shell;
        _userId = userId;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var mine = await _services.ProjectService.GetClientProjectsAsync(_userId);
        MyProjects.Clear();
        foreach (var p in mine) MyProjects.Add(p);
        await LoadBidsAsync();
    }

    [RelayCommand]
    private async Task PostProjectAsync()
    {
        var skills = string.IsNullOrWhiteSpace(RequiredSkillsCsv) ? Array.Empty<string>() : RequiredSkillsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        await _services.ProjectService.PostProjectAsync(_userId, Title, Description, Budget, Deadline, skills);
        Title = Description = RequiredSkillsCsv = string.Empty; Budget = 0; Deadline = null; 
        await LoadAsync();
        Message = "Project posted.";
    }

    partial void OnSelectedProjectChanged(Project? value)
    {
        _ = LoadBidsAsync();
    }

    private async Task LoadBidsAsync()
    {
        SelectedProjectBids.Clear();
        if (SelectedProject == null) return;
        var bids = await _services.BidService.GetProjectBidsAsync(SelectedProject.Id);
        foreach (var b in bids.OrderByDescending(b => b.CreatedAt)) SelectedProjectBids.Add(b);
    }

    [RelayCommand]
    private async Task AcceptBidAsync()
    {
        if (SelectedProject == null || SelectedBid == null)
        {
            Message = "Select a project and a bid.";
            return;
        }
        await _services.BidService.AcceptBidAsync(SelectedProject, SelectedBid);
        await _services.ProjectService.MarkProjectInProgressAsync(SelectedProject, SelectedBid.FreelancerUserId, SelectedBid.Id);
        await LoadAsync();
        Message = "Bid accepted. Project in progress.";
    }
}
