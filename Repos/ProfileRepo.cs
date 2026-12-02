public class ProfileRepo : IProfileRepo
{
    private ArtsSectionDbContext _context;

    public ProfileRepo(ArtsSectionDbContext context)
    {
        _context = context;
    }

    public ProfileDto CreateUser()
    {
        User user = new User
        {
            Id = 1,
            FirstName = "samuel",
            LastName = "knopes"
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return new ProfileDto{FirstName = "sam", LastName = "knopes"};
    }
}