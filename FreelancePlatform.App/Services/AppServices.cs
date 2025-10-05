using System.IO;
using FreelancePlatform.Core.Persistence;
using FreelancePlatform.Core.Persistence.Json;
using FreelancePlatform.Core.Services;

namespace FreelancePlatform.App.Services;

public class AppServices
{
    public string DataDir { get; }

    public IUserRepository Users { get; }
    public IProjectRepository Projects { get; }
    public IBidRepository Bids { get; }
    public IReviewRepository Reviews { get; }
    public IFreelancerProfileRepository FreelancerProfiles { get; }
    public IClientProfileRepository ClientProfiles { get; }

    public AuthService Auth { get; }
    public ProjectService ProjectService { get; }
    public BidService BidService { get; }
    public ReviewService ReviewService { get; }
    public ProfileService ProfileService { get; }

    public AppServices()
    {
        DataDir = Path.Combine(".data");
        Directory.CreateDirectory(DataDir);
        Users = new UserRepository(Path.Combine(DataDir, "users.json"));
        Projects = new ProjectRepository(Path.Combine(DataDir, "projects.json"));
        Bids = new BidRepository(Path.Combine(DataDir, "bids.json"));
        Reviews = new ReviewRepository(Path.Combine(DataDir, "reviews.json"));
        FreelancerProfiles = new FreelancerProfileRepository(Path.Combine(DataDir, "freelancers.json"));
        ClientProfiles = new ClientProfileRepository(Path.Combine(DataDir, "clients.json"));

        Auth = new AuthService(Users);
        ProjectService = new ProjectService(Projects);
        BidService = new BidService(Bids, Projects);
        ReviewService = new ReviewService(Reviews);
        ProfileService = new ProfileService(FreelancerProfiles, ClientProfiles);
    }
}
