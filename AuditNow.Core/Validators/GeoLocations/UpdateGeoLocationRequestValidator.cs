using AuditNow.Core.Models.ViewModels.GeoLocations;
using FluentValidation;

namespace AuditNow.Core.Validators.GeoLocations;

public class UpdateGeoLocationRequestValidator : AbstractValidator<UpdateGeoLocationRequest>
{
    public UpdateGeoLocationRequestValidator()
    {
    }
}
