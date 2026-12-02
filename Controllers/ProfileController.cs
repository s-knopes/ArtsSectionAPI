using Microsoft.AspNetCore.Mvc;

[ApiController]
public class ProfileController : ControllerBase
{
    IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    [Route("api/profile")]
    public ProfileDto GetProfile()
    {

        _profileService.CreateUser();
        ProfileDto dto = new ProfileDto
        {
            FirstName = "Samuel",
            LastName = "Knopes"
        };

        return dto;
    }
}