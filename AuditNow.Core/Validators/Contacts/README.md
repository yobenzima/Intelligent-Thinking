# Contact Validation Models - Usage Guide

## Overview

I've created three validation approaches for Contact entities:

1. **ContactFormModel** - Unified validation model for both Create and Update operations
2. **CreateContactRequestValidator** - Validator for CreateContactRequest (direct validation)
3. **UpdateContactRequestValidator** - Validator for UpdateContactRequest (direct validation)

## Files Created

```
AuditNow.Core/
├── Models/ViewModels/Contacts/
│   └── ContactFormModel.cs
└── Validators/Contacts/
    ├── ContactFormModelValidator.cs
    ├── CreateContactRequestValidator.cs
    └── UpdateContactRequestValidator.cs
```

---

## Option 1: Using ContactFormModel (Recommended for Forms)

### When to Use
- When you have a single form that handles both Create and Update
- When you want a unified validation model
- When working with Razor Pages forms

### Example Usage

```csharp
// In your controller
[HttpPost]
public async Task<IActionResult> SaveContact(ContactFormModel model)
{
    // Validate using FluentValidation
    var validator = new ContactFormModelValidator();
    var validationResult = await validator.ValidateAsync(model);
    
    if (!validationResult.IsValid)
    {
        // Add errors to ModelState
        foreach (var error in validationResult.Errors)
        {
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }
        return View(model);
    }
    
    // Convert to appropriate request type
    if (model.ContactID.HasValue)
    {
        // Update operation
        var updateRequest = model.ToUpdateRequest();
        var result = await _contactService.UpdateAsync(model.ContactID.Value, updateRequest);
    }
    else
    {
        // Create operation
        var createRequest = model.ToCreateRequest();
        var result = await _contactService.InsertAsync(createRequest);
    }
    
    return RedirectToAction("Index");
}
```

---

## Option 2: Direct Validation (Recommended for API/CQRS)

### When to Use
- When following CQRS-lite pattern strictly
- For API endpoints
- When Create and Update have different validation rules

### Example Usage - Create

```csharp
// In your API controller
[HttpPost]
public async Task<IActionResult> CreateContact([FromBody] CreateContactRequest request)
{
    // FluentValidation automatic validation (if registered in DI)
    // Or manual validation:
    var validator = new CreateContactRequestValidator();
    var validationResult = await validator.ValidateAsync(request);
    
    if (!validationResult.IsValid)
    {
        return BadRequest(new 
        { 
            errors = validationResult.Errors.Select(e => new 
            { 
                field = e.PropertyName, 
                message = e.ErrorMessage 
            })
        });
    }
    
    var result = await _contactService.InsertAsync(request);
    
    if (result.IsSuccess)
        return Ok(new { contactId = result.Value });
    else
        return BadRequest(new { message = result.ErrorMessage });
}
```

### Example Usage - Update

```csharp
[HttpPut("{id}")]
public async Task<IActionResult> UpdateContact(int id, [FromBody] UpdateContactRequest request)
{
    if (id != request.ContactID)
        return BadRequest(new { message = "ID mismatch" });
    
    var validator = new UpdateContactRequestValidator();
    var validationResult = await validator.ValidateAsync(request);
    
    if (!validationResult.IsValid)
    {
        return BadRequest(new 
        { 
            errors = validationResult.Errors.Select(e => new 
            { 
                field = e.PropertyName, 
                message = e.ErrorMessage 
            })
        });
    }
    
    var result = await _contactService.UpdateAsync(id, request);
    
    if (result.IsSuccess)
        return Ok(new { rowsAffected = result.Value });
    else
        return BadRequest(new { message = result.ErrorMessage });
}
```

---

## Registering Validators in Program.cs

```csharp
// In AuditNow.Web/Program.cs or AuditNow.Services.API/Program.cs

// Already have this:
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<AuditGroupValidator>();

// The validators will be automatically registered from the assembly
// No additional registration needed for Contact validators
```

---

## Validation Rules Implemented

### Required Fields
- ✅ FirstName (max 25 chars)
- ✅ Lastname (max 25 chars)
- ✅ At least one contact method (Email, Tel, or Mobile)

### Conditional Validation
- ✅ Email required when SendEmail is enabled
- ✅ Mobile required when SendSMS is enabled
- ✅ ContactID required for Update operations

### Format Validation
- ✅ Email must be valid email format
- ✅ Phone numbers (Tel, Fax, Mobile) must contain only digits, spaces, -, +, ()

### Length Validation
- ✅ Salutation: max 12 chars
- ✅ FirstName: max 25 chars
- ✅ Lastname: max 25 chars
- ✅ JobTitle: max 50 chars
- ✅ Email: max 125 chars
- ✅ Address fields: max 75 chars each
- ✅ PostCode: max 15 chars
- ✅ Phone fields: max 25 chars
- ✅ Password: min 8, max 50 chars

---

## Integration with Your ContactEditorViewModel

```csharp
// In ContactEditorViewModel.cs - Add validation method
public ContactFormModel ToFormModel()
{
    return new ContactFormModel
    {
        ContactID = Mode == EditorMode.Edit ? ContactID : null,
        Salutation = Salutation,
        FirstName = FirstName,
        Lastname = Lastname,
        JobTitle = JobTitle,
        ResponsiblePersonID = ResponsiblePersonID,
        Email = Email,
        AddressSameAsSite = AddressSameAsSite,
        Address1 = Address1,
        Address2 = Address2,
        Address3 = Address3,
        Address4 = Address4,
        PostCode = PostCode,
        Tel = Tel,
        Fax = Fax,
        Mobile = Mobile,
        Password = Password,
        AllowTakeAction = AllowTakeAction,
        AllowNewIncident = AllowNewIncident,
        SendEmail = SendEmail,
        SendSMS = SendSMS,
        ReportPermissionID = ReportPermissionID,
        Active = Active
    };
}
```

---

## Testing the Validators

```csharp
// Unit test example
[Fact]
public async Task CreateContactRequest_WithoutFirstName_ShouldFailValidation()
{
    // Arrange
    var validator = new CreateContactRequestValidator();
    var request = new CreateContactRequest
    {
        FirstName = "", // Invalid - required
        Lastname = "Doe",
        Email = "test@example.com"
    };
    
    // Act
    var result = await validator.ValidateAsync(request);
    
    // Assert
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == "FirstName");
}

[Fact]
public async Task CreateContactRequest_WithoutContactMethod_ShouldFailValidation()
{
    // Arrange
    var validator = new CreateContactRequestValidator();
    var request = new CreateContactRequest
    {
        FirstName = "John",
        Lastname = "Doe"
        // No Email, Tel, or Mobile
    };
    
    // Act
    var result = await validator.ValidateAsync(request);
    
    // Assert
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("at least one contact method"));
}
```

---

## Recommended Approach

For your CQRS-lite pattern, I recommend:

### For Web Application (Razor Pages/MVC)
✅ Use **ContactFormModel** with **ContactFormModelValidator**
- Easier for form binding
- Single model for both Create and Update forms
- Good for shared validation logic

### For API (Services.API)
✅ Use **CreateContactRequestValidator** and **UpdateContactRequestValidator** directly
- Validates command objects directly
- Clear separation between Create and Update validation
- True to CQRS-lite principles
- Better for API documentation (OpenAPI/Swagger)

---

## Next Steps

1. ✅ Validators are already registered via `AddValidatorsFromAssemblyContaining<AuditGroupValidator>()`
2. Update your controllers to use the validators
3. Add client-side validation attributes if needed
4. Create unit tests for validators
5. Consider adding custom validators for:
   - Email uniqueness check
   - Password complexity rules
   - Business-specific validation rules

The validators are ready to use! 🎉
