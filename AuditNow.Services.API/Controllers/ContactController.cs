using AuditNow.Core;
using AuditNow.Core.Common;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Models;
using AuditNow.Core.Models.InputDtos;
using AuditNow.Core.Models.ViewModels.Contacts;
using AuditNow.Services.API.Helpers;

using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace AuditNow.Services.API.Controllers
{
    [Route("api/contact")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IEntityService<Contact> mContactService;
        private readonly ILogger<ContactController> mLogger;
        private readonly IValidator<CreateContactRequest> mCreateContactValidator;
        private readonly IValidator<UpdateContactRequest> mUpdateContactValidator;

        #region Ctr
        public ContactController(
            IEntityService<Contact> contactService,
            ILogger<ContactController> logger,
            IValidator<CreateContactRequest> createContactValidator,
            IValidator<UpdateContactRequest> updateContactValidator)
        {
            mContactService = contactService;
            mLogger = logger;
            mCreateContactValidator = createContactValidator;
            mUpdateContactValidator = updateContactValidator;
        }
        #endregion

        #region Methods
        [HttpGet("GetAllContacts")]
        public IActionResult GetAllContacts()
        {
            var tContacts = mContactService.GetAll();
            return Ok(tContacts);
        }

        [HttpGet("GetAllContactsAsync")]
        public async Task<IActionResult> GetAllContactsAsync()
        {
            var tContacts = await mContactService.GetAllAsync();
            return Ok(tContacts);
        }

        [HttpGet("GetContactById")]
        public IActionResult GetContactById(int id)
        {
            var tContact = mContactService.GetById(id);
            return Ok(tContact);
        }

        [HttpGet("GetContactByIdAsync")]
        public async Task<IActionResult> GetContactByIdAsync(int id)
        {
            var tContact = await mContactService.GetByIdAsync(id);
            return Ok(tContact);
        }

        // GET api/contact/GetContactsPaged?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetContactsPaged/{skip:int?}/{take:int?}")]
        public IActionResult GetContactsPaged(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Contact> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = mContactService.GetPaged(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = mContactService.GetPaged(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = mContactService.GetPaged(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Contact>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        // GET api/contact/GetContactsPagedAsync?skip=0&take=5
        [Authorize(Roles = "Admin, Manager")]
        [HttpGet("GetContactsPagedAsync/{skip:int?}/{take:int?}")]
        public async Task<IActionResult> GetContactsPagedAsync(int skip = 0, int take = 10, bool? active = null)
        {
            var tPageSize = take > 0 ? take : int.MaxValue;
            var tPageIndex = (tPageSize > 0) ? (skip / tPageSize) : 0;

            IPagedList<Contact> tPaged;

            if (!active.HasValue)
                // All records requested - pass showHidden = true to get everything
                tPaged = await mContactService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
            else if (active.Value)
                // Active only - pass showHidden = false to exclude inactive
                tPaged = await mContactService.GetPagedAsync(tPageIndex, tPageSize, showHidden: false);
            else
            {
                // Inactive only - need to filter differently
                // This likely requires a different service method or filtering after retrieval
                var tAllRecords = await mContactService.GetPagedAsync(tPageIndex, tPageSize, showHidden: true);
                var tInactiveRecords = tAllRecords.Where(ag => !ag.Active).ToList();

                // Note: This approach loses server-side paging benefits
                tPaged = new PagedList<Contact>(tInactiveRecords, tPageIndex, tPageSize);
            }

            return Ok(new
            {
                result = tPaged.ToList(),
                count = tPaged.TotalCount
            });
        }

        [HttpPost("InsertContact")]
        public IActionResult InsertContact([FromBody] Contact contact)
        {
            var tContactId = mContactService.Insert(contact);
            return Ok(tContactId);
        }

        [Authorize]
        [HttpPost("InsertContactAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> InsertContactAsync([FromBody] CreateContactRequest request)
        {
            mLogger.LogInformation($"Creating new contact: {request?.Salutation} {request?.FirstName} {request?.Lastname}");
            if (request is null)
            {
                mLogger.LogWarning("CreateContactRequest received null request!");
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Create request payload was null."));
            }

            try
            {
                // Validate CreateContactRequest directly
                var tValidationResult = await mCreateContactValidator.ValidateAsync(request);

                if (!tValidationResult.IsValid)
                {
                    mLogger.LogWarning("InsertContactAsync validation failed for {Name}", request.FirstName);
                    return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
                }

                var tContact = new Contact
                {
                    Salutation = request.Salutation,
                    FirstName = request.FirstName,
                    Lastname = request.Lastname,
                    JobTitle = request.JobTitle,
                    ResponsiblePersonID = request.ResponsiblePersonID,
                    Email = request.Email,
                    AddressSameAsSite = request.AddressSameAsSite,
                    Address1 = request.Address1,
                    Address2 = request.Address2,
                    Address3 = request.Address3,
                    Address4 = request.Address4,
                    PostCode = request.PostCode,
                    Tel = request.Tel,
                    Fax = request.Fax,
                    Mobile = request.Mobile,
                    Password = request.Password,
                    AllowTakeAction = request.AllowTakeAction,
                    AllowNewIncident = request.AllowNewIncident,
                    SendEmail = request.SendEmail,
                    SendSMS = request.SendSMS,
                    Active = true, // New contacts are active by default
                    UpdatedBy = GetCurrentUsername(), // Use authenticated user
                    LastUpdated = DateTime.Now
                };

                // CQRS-lite: Execute command to create contact
                //var tCommand = CreateInsertCommand(tContact);
                //var tResult = await ExecuteCreateCommandAsync(tCommand);

                var tResult = await mContactService.InsertAsync(tContact);
                if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                    tResult = this.SuccessResult(tResult.Value, "Contact created successfully.");

                return this.ToActionResult(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, $"Creating new contact: {request?.Salutation} {request?.FirstName} {request?.Lastname}");
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while creating contact.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [Authorize]
        [HttpPatch("PatchContact/{id}")]
        [HttpPut("UpdateContact/{id}")] // Alternative route for PUT semantics
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchContact(int id, [FromBody] UpdateContactRequest request)
        {
            mLogger.LogInformation("Updating Contact ID: {Id} by user: {User}", id, GetCurrentUsername());

            if (request is null)
            {
                mLogger.LogWarning("PatchContact received null request");
                return this.ToActionResult(this.FailureResult<int>(
                    "Invalid data received.",
                    ErrorCodes.InvalidRequest,
                    "Update request payload was null."));
            }

            // Verify URL ID matches request ID
            if (id != request.ContactID)
            {
                mLogger.LogWarning("URL ID {UrlId} does not match request ID {RequestId}", id, request.ContactID);
                return this.ToActionResult(this.FailureResult<int>(
                    "ID in URL does not match ID in request body.",
                    ErrorCodes.IDMismatch,
                    $"URL id '{id}' does not match payload id '{request.ContactID}'."));
            }

            try
            {
                // Check if the contact exists
                var tExistingContact = await mContactService.GetByIdAsync(id);

                if (tExistingContact is null)
                {
                    mLogger.LogWarning("Contact with ID {Id} not found", id);
                    return this.ToActionResult(this.FailureResult<int>(
                        $"Contact with ID {id} not found.",
                        ErrorCodes.NotFound));
                }

                // Validate UpdateContactRequest directly
                var tValidationResult = await mUpdateContactValidator.ValidateAsync(request);

                if (!tValidationResult.IsValid)
                {
                    mLogger.LogWarning("PatchContact validation failed for ID {Id}", id);
                    return this.ToActionResult(this.ValidationFailureResult<int>(tValidationResult));
                }

                // Map to ViewModel with metadata for entity update
                var tUpdate = new Contact
                {
                    ContactID = id, // Ensure ID is set for update
                    Salutation = request.Salutation,
                    FirstName = request.FirstName,
                    Lastname = request.Lastname,
                    JobTitle = request.JobTitle,
                    ResponsiblePersonID = request.ResponsiblePersonID,
                    Email = request.Email,
                    AddressSameAsSite = request.AddressSameAsSite,
                    Address1 = request.Address1,
                    Address2 = request.Address2,
                    Address3 = request.Address3,
                    Address4 = request.Address4,
                    PostCode = request.PostCode,
                    Tel = request.Tel,
                    Fax = request.Fax,
                    Mobile = request.Mobile,
                    Password = request.Password,
                    AllowTakeAction = request.AllowTakeAction,
                    AllowNewIncident = request.AllowNewIncident,
                    SendEmail = request.SendEmail,
                    SendSMS = request.SendSMS,
                    LastUpdated = DateTime.Now,
                    Active = request.Active,
                    UpdatedBy = GetCurrentUsername(), // Use authenticated user
                };

                // CQRS-lite: Execute command to update contact
                //var tCommand = CreateUpdateCommand(tUpdate);
                //await ExecuteUpdateCommandAsync(id, tCommand);
                var tResult = await mContactService.UpdateAsync(id, tUpdate);
                if (tResult.IsSuccess && string.IsNullOrWhiteSpace(tResult.Message))
                    tResult = this.SuccessResult(tResult.Value, "Contact updated successfully.");

                if (!tResult.IsSuccess)
                    mLogger.LogWarning("Failed to update Contact with ID: {Id}", id);

                return this.ToActionResult(tResult);
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error updating contact with ID: {Id}", id);
                return this.ToActionResult(this.FailureResult<int>(
                    "An unexpected error occurred while updating contact.",
                    ErrorCodes.InternalError,
                    ex.Message));
            }
        }

        [HttpPut("UpdateContactAsync/{id}")]
        public async Task<IActionResult> UpdateContactAsync(int id, [FromBody] Contact contact)
        {
            var tResult = await mContactService.UpdateAsync(id, contact);
            return Ok(tResult);
        }

        [HttpDelete("DeleteContact")]
        public IActionResult DeleteContact([FromBody] Contact contact)
        {
            mContactService.Delete(contact);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteContactAsync/{id:int}")]
        public async Task<IActionResult> DeleteContactAsync(int id)
        {
            try
            {
                // Check if the contact exists
                var tContact = await mContactService.GetByIdAsync(id);

                if (tContact == null)
                {
                    mLogger.LogWarning("Contact with ID {Id} not found", id);
                    return NotFound(new { message = $"Contact with ID {id} not found." });
                }

                // Perform the delete operation
                var tResult = await mContactService.DeleteAsync(tContact);
                if (tResult.IsSuccess)
                {
                    mLogger.LogInformation("Successfully deleted contact with ID {Id}", id);
                    return Ok(new { message = "Contact deleted successfully.", deletedId = id });
                }
                else
                {
                    mLogger.LogWarning("Failed to delete contact with ID {Id}. No rows affected.", id);
                    return BadRequest(new { message = "Failed to delete contact. No rows affected." });
                }
            }
            catch (Exception ex)
            {
                mLogger.LogError(ex, "Error deleting contact with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the contact.", error = ex.Message });
            }
        }
        #endregion

        #region Helper Methods

        /// <summary>
        /// Gets the current authenticated username from the JWT token or identity.
        /// </summary>
        /// <returns>The username or "System" if not authenticated</returns>
        private string GetCurrentUsername()
        {
            return User?.Identity?.Name ?? "System";
        }

        /// <summary>
        /// CQRS-lite: Creates a command for insert.
        /// In a full CQRS implementation, this would be a separate command object.
        /// </summary>
        private Contact CreateInsertCommand(CreateContactDto insertDto)
        {
            Guard.Against.Null(insertDto, nameof(insertDto), "CreateContactDto cannot be null when creating insert command.");
            return new Contact
            {
                Salutation = insertDto.Salutation,
                FirstName = insertDto.FirstName,
                Lastname = insertDto.Lastname,
                JobTitle = insertDto.JobTitle,
                ResponsiblePersonID = insertDto.ResponsiblePersonID,
                Email = insertDto.Email,
                AddressSameAsSite = insertDto.AddressSameAsSite,
                Address1 = insertDto.Address1,
                Address2 = insertDto.Address2,
                Address3 = insertDto.Address3,
                Address4 = insertDto.Address4,
                PostCode = insertDto.PostCode,
                Tel = insertDto.Tel,
                Fax = insertDto.Fax,
                Mobile = insertDto.Mobile,
                Password = insertDto.Password,
                AllowTakeAction = insertDto.AllowTakeAction,
                AllowNewIncident = insertDto.AllowNewIncident,
                SendEmail = insertDto.SendEmail,
                SendSMS = insertDto.SendSMS,
                UpdatedBy = GetCurrentUsername(),
                Active = true, // New contacts are active by default
            };
        }

        /// <summary>
        /// CQRS-lite: Executes the create command.
        /// In a full CQRS implementation, this would delegate to a command handler or mediator.
        /// </summary>
        private async Task<int> ExecuteCreateCommandAsync(Contact command)
        {
            // Command handler logic - delegates to the service layer
            var tResult = await mContactService.InsertAsync(command);
            // tResult is Result<int>, so extract the value or handle failure
            if (tResult.IsSuccess)
                return tResult.Value;
            else
                throw new InvalidOperationException($"Failed to create Contact: {tResult.ErrorMessage ?? "Unknown error"}");
        }

        /// <summary>
        /// CQRS-lite: Creates a command for update.
        /// In a full CQRS implementation, this would be a separate command object.
        /// </summary>
        private Contact CreateUpdateCommand(UpdateContactRequest updateDto)
        {
            Guard.Against.Null(updateDto, nameof(updateDto), "Contact cannot be null when creating update command.");
            return new Contact
            {
                Salutation = updateDto.Salutation,
                FirstName = updateDto.FirstName,
                Lastname = updateDto.Lastname,
                JobTitle = updateDto.JobTitle,
                ResponsiblePersonID = updateDto.ResponsiblePersonID,
                Email = updateDto.Email,
                AddressSameAsSite = updateDto.AddressSameAsSite,
                Address1 = updateDto.Address1,
                Address2 = updateDto.Address2,
                Address3 = updateDto.Address3,
                Address4 = updateDto.Address4,
                PostCode = updateDto.PostCode,
                Tel = updateDto.Tel,
                Fax = updateDto.Fax,
                Mobile = updateDto.Mobile,
                Password = updateDto.Password,
                AllowTakeAction = updateDto.AllowTakeAction,
                AllowNewIncident = updateDto.AllowNewIncident,
                SendEmail = updateDto.SendEmail,
                SendSMS = updateDto.SendSMS,
                LastUpdated = DateTime.Now,
                Active = updateDto.Active,
            };
        }

        /// <summary>
        /// CQRS-lite: Executes the update command.
        /// In a full CQRS implementation, this would delegate to a command handler or mediator.
        /// </summary>
        private async Task ExecuteUpdateCommandAsync(int id, Contact command)
        {
            // Command handler logic - delegates to the service layer
            await mContactService.UpdateAsync(id, command);
        }
        #endregion
    }
}