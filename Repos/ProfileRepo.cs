public class ProfileRepo : IProfileRepo
{
    private ArtsSectionDbContext _context;

    public ProfileRepo(ArtsSectionDbContext context)
    {
        _context = context;
    }

    public ProfileDto CreateUser()
    {
        AppUser user = new AppUser
        {
            id = 1,
            firstname = "samuel",
            lastname = "knopes"
        };

        _context.AppUsers.Add(user);
        _context.SaveChanges();

        return new ProfileDto{FirstName = "sam", LastName = "knopes"};
    }

    public ProfileDto GetSamProfile()
    {
        var samProfile = _context.AppUsers.First(x => x.id == 1);
        return new ProfileDto{FirstName = samProfile.firstname, LastName = samProfile.lastname};
    }
}