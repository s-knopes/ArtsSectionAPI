public class ProfileService : IProfileService
{
    private IProfileRepo _profileRepo;
    public ProfileService(IProfileRepo profileRepo)
    {
        _profileRepo = profileRepo;
    }
    public ProfileDto CreateUser()
    {
        return _profileRepo.CreateUser();
    }

    public ProfileDto GetSamProfile()
    {
        return _profileRepo.GetSamProfile();
    }
}