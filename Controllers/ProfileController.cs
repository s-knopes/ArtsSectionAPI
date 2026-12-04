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

        return _profileService.GetSamProfile();
    }
}