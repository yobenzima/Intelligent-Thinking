using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.UserProfiles;
using AuditNow.Services.Security;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/userprofile")]
    [ApiController]
    public class UserProfileController : ApiController
    {
        #region Fields
        private readonly IEntityService<UserProfile> mUserProfileService;
        private readonly ILogger<UserProfileController> mLogger;
        #endregion

        #region Ctr
        public UserProfileController(IEntityService<UserProfile> userProfileService, ILogger<UserProfileController> logger)
        {
            mUserProfileService = userProfileService;
            mLogger = logger;
        }
        #endregion

        #region Methods

        [HttpGet("GetAllUserProfiles")]
        public IActionResult GetAllUserProfiles()
        {
            var tUserProfile = mUserProfileService.GetAll();
            return Ok(tUserProfile);
        }
        // GET api/user/GetUsersPaged?skip=0&take=5
        [HttpGet("GetUserProfilesPaged/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetUserProfilesPaged(int skip = 0, int take = 10)
        {
            // guard and compute tPageIndex/tPageSize
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            // call your existing paging method
            var tPaged = await mUserProfileService.GetPagedAsync(tPageIndex, tPageSize);

            // Assuming your IPagedList has TotalCount and the items are serializable
            return Ok(new
            {
                result = tPaged.ToList(),          // page of items
                count = tPaged.TotalCount          // total number of rows (all pages)
            });
        }

        [HttpGet("GetAllUserProfilesAsync")]
        public async Task<IActionResult> GetAllUserProfilesAsync()
        {
            var tUserProfiles = await mUserProfileService.GetAllAsync();
            return Ok(tUserProfiles);
        }

        [HttpGet("GetUserProfileById")]
        public IActionResult GetUserProfileById(int id)
        {
            var tUserProfile = mUserProfileService.GetById(id);
            return Ok(tUserProfile);
        }

        [HttpGet("GetUserProfileByIdAsync")]
        public async Task<IActionResult> GetUserProfileByIdAsync(int id)
        {
            var tUserProfile = await mUserProfileService.GetByIdAsync(id);
            return Ok(tUserProfile);
        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("InsertUserProfile")]
        public IActionResult InsertUserProfile([FromBody] UserProfileViewModel userInsertDto)
        {
            var tUserProfile = GenerateInsertUser(userInsertDto);

            var tResult = mUserProfileService.Insert(tUserProfile);

            return Ok(tResult);
        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("InsertUserProfileAsync")]
        public async Task<IActionResult> InsertUserAsync([FromBody] UserProfileViewModel userProfileInsertDto)
        {
            var tUserProfile = GenerateInsertUser(userProfileInsertDto);

            var tResult = await mUserProfileService.InsertAsync(tUserProfile);

            return Ok(tResult);
        }

        [HttpPatch("PatchUserProfile/{id}")]
        public async Task<IActionResult> PatchUserProfile(int id, [FromBody] JsonPatchDocument<UserProfile> userProfile)
        {
            // UI validation
            UserProfile? tUserProfile = await mUserProfileService.GetByIdAsync(id);

            if (tUserProfile == null)
                return NotFound();

            // Apply the patch operations to the retrieved object
            userProfile.ApplyTo(tUserProfile);

            // Save the changes to the database
            await mUserProfileService.UpdateAsync(id, tUserProfile);

            return NoContent();
        }

        #region Helper Methods
        private UserProfile GenerateInsertUser(UserProfileViewModel userInsertDto)
        {
            if (userInsertDto == null)
                throw new ArgumentNullException(nameof(userInsertDto));

            var tUserProfile = new UserProfile()
            {
                UserProfileName = userInsertDto.UserProfile,
                Description = userInsertDto.Description,
                LastUpdated = userInsertDto.LastUpdated,
                UpdatedBy = userInsertDto.UpdatedBy,
                Active = userInsertDto.Active
                // Map other properties as needed
            };

            return tUserProfile;
        }
        #endregion

        #endregion
    }
}
