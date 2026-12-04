public interface IProfileRepo
{
    public ProfileDto CreateUser();

    // just going to work with my profile for now
    public ProfileDto GetSamProfile();
}