using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FreelancePlatform.App.Services;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.App.ViewModels;

public partial class FreelancerHomeViewModel : ViewModelBase
{
    private readonly AppServices _services;
    private readonly ShellViewModel _shell;
    private readonly Guid _userId;

    [ObservableProperty] private string header = "Freelancer Dashboard";

    public ObservableCollection<Project> AvailableProjects { get; } = new();
    public ObservableCollection<Project> MyProjects { get; } = new();
    public ObservableCollection<Review> MyCompletedReviews { get; } = new();

    [ObservableProperty] private string displayName = string.Empty;
    [ObservableProperty] private string skillsCsv = string.Empty;
    [ObservableProperty] private string expertiseSummary = string.Empty;

    [ObservableProperty] private string bidProposal = string.Empty;
    [ObservableProperty] private decimal bidAmount;
    [ObservableProperty] private Project? selectedProject;
    [ObservableProperty] private string? message;
    [ObservableProperty] private string? reviewComment;
    [ObservableProperty] private int reviewRating = 5;

    public FreelancerHomeViewModel(AppServices services, ShellViewModel shell, Guid userId)
    {
        _services = services;
        _shell = shell;
        _userId = userId;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var profile = await _services.FreelancerProfiles.GetByUserIdAsync(_userId);
        var skills = profile != null ? (IEnumerable<string>)profile.Skills : Array.Empty<string>();
        var projects = await _services.ProjectService.BrowseOpenProjectsAsync(skills);
        AvailableProjects.Clear();
        foreach (var p in projects) AvailableProjects.Add(p);
        var mine = (await _services.Projects.GetAllAsync()).Where(p => p.AwardedFreelancerUserId == _userId);
        MyProjects.Clear();
        foreach (var p in mine) MyProjects.Add(p);
        MyCompletedReviews.Clear();
        var reviews = await _services.ReviewService.GetFreelancerReviewsAsync(_userId);
        foreach (var r in reviews) MyCompletedReviews.Add(r);
    }

    [RelayCommand]
    private async Task PlaceBidAsync()
    {
        if (SelectedProject == null) { Message = "Select a project first."; return; }
        await _services.BidService.SubmitBidAsync(SelectedProject.Id, _userId, BidAmount, BidProposal);
        Message = "Bid submitted.";
    }

    [RelayCommand]
    private async Task SaveProfileAsync()
    {
        var skills = string.IsNullOrWhiteSpace(SkillsCsv)
            ? Array.Empty<string>()
            : SkillsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        await _services.ProfileService.UpsertFreelancerProfileAsync(_userId, DisplayName, skills, ExpertiseSummary);
        Message = "Profile saved.";
    }
}
